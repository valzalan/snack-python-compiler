using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

using PythonCompiler.PythonAst;

//TODO: Make word usages clear between Build, Gen, Emit
// Build and gen are kinda the same, emit is misleading i think, it just sounded cool
public class IrBuilder
{
    public List<IrInstruction> IrInstructions = [];

    public IrContext Context = new();

    public List<IrBuilder> FunctionBuilders = [];

    public string Name;

    public IrBuilder(string name)
    {
        Name = name;
    }

    public void Build(List<Node> nodes)
    {
        foreach (var node in nodes)
        {
            Build(node);
        }
    }
    
    public void Build(Node node)
    {
        var target = node;
        if (node is Expr expr) target = expr.Value;
        
        switch (target)
        {
            case Assign assign:
                GenAssignment(assign);
                break;
            case AugAssign augAssign:
                GenAugAssignment(augAssign);
                break;
            case If ifNode:
                GenIf(ifNode);
                break;
            case For forNode:
                GenForLoop(forNode);
                break;
            case While whileNode:
                GenWhileLoop(whileNode);
                break;
            case Break _:
                Emit(Operation.Jump, Context.CurrentLoopEndLabel);
                break;
            case Continue _:
                Emit(Operation.Jump, Context.CurrentNextLoopLabel);
                break;
            case Call call:
                GenCall(call);
                break;
            case FunctionDef functionDef:
                GenFunctionDef(functionDef);
                break;
            case Return ret:
                var type = ret.Value.GetNodeType(Context);
                LoadNode(ret.Value, new VirtualRegister(RegisterType.Return, type == PyType.Float));
                break;
            default:
                throw new NotImplementedException();
        }
        
        // Context.PrintStatus();
    }

    //TODO: Arg types!
    private void GenFunctionDef(FunctionDef functionDef)
    {
        var functionBuilder = new IrBuilder(functionDef.Name);
        var argCount = functionDef.Args.Args.Count;
        
        // Register arguments
        for (var i = 0; i < Math.Min(argCount, 6); i++)
        {
            var arg = functionDef.Args.Args[i];
            var variable = functionBuilder.Context.AddVariable(arg.Name, PyType.Int);
            var reg = new VirtualRegister(RegisterType.Argument, i, false);
            functionBuilder.Emit(Operation.Store, [variable, reg, variable.Type]);
        }
        
        // Spilled arguments
        // for (var i = argCount - 1; i >= 6; i--)
        // {
        //     var arg = functionDef.Args.Args[i];
        //     var size = Context.OffsetSize.Bytes;
        //     // Take RBP being pushed to stack also into account
        //     var offset = size + size * (argCount - i);
        //     var srcAddr = new MemoryLocation(Registers.FramePointer_RBP, offset);
        //     functionBuilder.Context.AddVariable(arg.Name, ValueType.Int, srcAddr);
        // }
        
        functionBuilder.Build(functionDef.Body);
        functionBuilder.PrependPrologue();
        functionBuilder.EndStackFrame();
        
        FunctionBuilders.Add(functionBuilder);
    }

    public void GenWhileLoop(While whileNode)
    {
        var loopTestLabel = Context.GetNewLocalLabel();
        var loopBodyLabel = Context.GetNewLocalLabel();
        var loopEndLabel = Context.GetNewLocalLabel();
        
        Context.CurrentLoopEndLabel = loopEndLabel;
        Context.CurrentNextLoopLabel = loopTestLabel;
        
        Emit(Operation.Jump, loopTestLabel);
        
        Emit(Operation.Label, loopBodyLabel);
        Build(whileNode.Body);
        
        Emit(Operation.Label, loopTestLabel);

        if (whileNode.Test is Compare compare)
        {
            GenCompare(compare);
        
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Emit(Operation.JumpIfEqual, loopBodyLabel);
                    break;
                case ComparisonOperators.NotEq:
                    Emit(Operation.JumpIfNotEqual, loopBodyLabel);
                    break;
                case ComparisonOperators.Lt:
                    Emit(Operation.JumpIfLess, loopBodyLabel);
                    break;
                case ComparisonOperators.LtE:
                    Emit(Operation.JumpIfLessOrEqual, loopBodyLabel);
                    break;
                case ComparisonOperators.Gt:
                    Emit(Operation.JumpIfGreater, loopBodyLabel);
                    break;
                case ComparisonOperators.GtE:
                    Emit(Operation.JumpIfGreaterOrEqual, loopBodyLabel);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        else
        {
            var type = whileNode.Test.GetNodeType(Context);
            var reg = Context.GetNewVirtualRegister(type == PyType.Float);
            LoadNode(whileNode.Test, reg);
            //TODO: Compare to 0 and invert switch cases?
            Emit(Operation.Compare, [reg, 1]);
            Emit(Operation.JumpIfEqual, loopBodyLabel);
        }
        
        Emit(Operation.Label, loopEndLabel);
    }

    public void GenAssignment(Assign node)
    {
        switch (node.Targets[0])
        {
            case Name name:
                Store(node.Value, name.Id);
                break;
            case Tuple tuple:
                if (node.Value is Tuple valueTuple)
                {
                    for (var i = 0; i < tuple.Elements.Count; i++)
                    {
                        var targetName = tuple.Elements[i] as Name;
                        Store(valueTuple.Elements[i], targetName.Id);
                    }
                }
                else
                {
                    foreach (var item in tuple.Elements)
                    {
                        var targetItem = item as Name;
                        Store(node.Value, targetItem.Id);
                    }
                }
                break;
            case Subscript subscript:
                var listName = subscript.Value.GetName();
                Emit(Operation.Load, [VirtualRegister.Arg1, new ImmediateOperand<string>(listName), PyType.String]);
                LoadNode(node.Value, VirtualRegister.Arg2);
                LoadNode(subscript.Slice, VirtualRegister.Arg3);
                //TODO: SetListItem_float where?
                Emit(Operation.Call, [Generator.SetListItem_int_Label]);

                //TODO: KNOWN NEGATIVE INDEX!!! Goddam
                if (subscript.Slice.TryGetIntValue(out var index))
                {
                    var variable = Context.GetVariable(listName);
                    var itemType = node.Value.GetNodeType(Context);
                    variable.ItemTypes[index] = itemType;
                }
                else
                {
                    //TODO: Store type list in runtime too, if index is statically unknown, then set through c call? idk
                    // DUDE, we could also store the actual value of a variable in context when known, update it while we can, could be useful. (eg.: to statically get index value for cases like this)
                }
                
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void GenAugAssignment(AugAssign node)
    {
        var type = node.GetNodeType(Context);
        var name = node.Target.GetName();
        var reg = Context.GetNewVirtualRegister(type == PyType.Float);
        
        LoadBinOp(node.Operation, node.Target, node.Value, type, reg);
        
        var variable = Context.AddVariable(name, type);
        Emit(Operation.Store, [variable, reg, type]);
    }
    
    //TODO: Float types
    public void GenLoop(List<Node> body, string loopVarName, RangeValues range)
    {
        var loopTestLabel = Context.GetNewLocalLabel();
        var loopBodyLabel = Context.GetNewLocalLabel();
        var loopEndLabel = Context.GetNewLocalLabel();
        var nextLoopLabel = Context.GetNewLocalLabel();
        
        Context.CurrentLoopEndLabel = loopEndLabel;
        Context.CurrentNextLoopLabel = nextLoopLabel;
        
        var loopVar = Store(range.Start, loopVarName);
        var loopReg = Load(loopVarName);
        
        var endVar = Store(range.End, "~loopEndVar");
        var endReg = Load(endVar.Name);
       
        var incVar = Store(range.Increment, "~loopIncVar");
        var incReg = Load(incVar.Name);

        Emit(Operation.Jump, loopTestLabel);
        
        Emit(Operation.Label, loopBodyLabel);
        
        Build(body);
        
        Emit(Operation.Label, nextLoopLabel);
        
        // update loop counter
        Emit(Operation.Add, [loopReg, incReg, loopReg]);
        Emit(Operation.Store, [loopVar, loopReg, loopVar.Type]);
        
        Emit(Operation.Label, loopTestLabel);
        
        var decreasingLabel = Context.GetNewLocalLabel();

        Emit(Operation.Compare, [incReg, 0]);
        Emit(Operation.JumpIfLess, decreasingLabel);
        
        Emit(Operation.Compare, [loopReg, endReg]);
        Emit(Operation.JumpIfLess, loopBodyLabel);
        
        Emit(Operation.Jump, loopEndLabel);
        
        Emit(Operation.Label, decreasingLabel);
        Emit(Operation.Compare, [loopReg, endReg]);
        Emit(Operation.JumpIfGreater, loopBodyLabel);
        
        Emit(Operation.Label, loopEndLabel);
    }
    
    //TODO: List arguments
    public void GenForLoop(For forNode)
    {
        //TODO: Load iter node instead?
        if (forNode.Iter is Call call)
        {
            if (call.Func is Name funcName)
            {
                if (funcName.Id == "range")
                {
                    var range = call.GetRangeValues();
                    if (forNode.Target is Name name)
                    {
                        GenLoop(forNode.Body, name.Id, range);
                    }
                }
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    public void GenIf(If node)
    {
        var hasOrElse = node.OrElse.Any();

        LabelOperand label, endLabel, elseLabel = null;
            
        if (hasOrElse)
        {
            elseLabel = Context.GetNewLocalLabel();
            endLabel = Context.GetNewLocalLabel();
            label = elseLabel;
        }
        else
        {
            endLabel = Context.GetNewLocalLabel();
            label = endLabel;
        }
        
        if (node.Test is Compare compare)
        {
            GenCompare(compare);
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Emit(Operation.JumpIfNotEqual, label);
                    break;
                case ComparisonOperators.NotEq:
                    Emit(Operation.JumpIfEqual, label);
                    break;
                case ComparisonOperators.Lt:
                    Emit(Operation.JumpIfGreaterOrEqual, label);
                    break;
                case ComparisonOperators.LtE:
                    Emit(Operation.JumpIfGreater, label);
                    break;
                case ComparisonOperators.Gt:
                    Emit(Operation.JumpIfLessOrEqual, label);
                    break;
                case ComparisonOperators.GtE:
                    Emit(Operation.JumpIfLess, label);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        else
        {
            var type = node.Test.GetNodeType(Context);
            var reg = Context.GetNewVirtualRegister(type == PyType.Float);
            LoadNode(node.Test, reg);
            Emit(Operation.Compare, [reg, 0]);
            Emit(Operation.JumpIfEqual, label);
        }
        
        if (hasOrElse)
        {
            Build(node.Body);
            Emit(Operation.Jump, endLabel);
            Emit(Operation.Label, elseLabel);
            Build(node.OrElse);
            Emit(Operation.Label, endLabel);
        }
        else
        {
            Build(node.Body);
            Emit(Operation.Label, endLabel);
        }
    }

    //TODO: Handle multiple comparisons
    public void GenCompare(Compare compare)
    {
        var leftType = compare.Left.GetNodeType(Context);
        var leftReg = Context.GetNewVirtualRegister(leftType == PyType.Float);
        LoadNode(compare.Left, leftReg);
            
        var rightType = compare.Comparators[0].GetNodeType(Context);
        var rightReg = Context.GetNewVirtualRegister(rightType == PyType.Float);
        LoadNode(compare.Comparators[0], rightReg);
            
        if (rightType == PyType.Float && leftType == PyType.Int)
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(Operation.Convert, [freg, leftReg, PyType.Float, PyType.Int]);
            leftReg = freg;
            leftType = PyType.Float;
        }
            
        if (leftType == PyType.Float && rightType == PyType.Int)
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(Operation.Convert, [freg, rightReg, PyType.Float, PyType.Int]);
            rightReg = freg;
            rightType = PyType.Float;
        }
        
        Emit(Operation.Compare, [leftReg, rightReg]);
    }
    
    public void GenCall(Call callNode)
    {
        if (callNode.Func is Name name)
        {
            switch (name.Id)
            {
                case "print":
                {
                    //TODO: Handle multiple args, but NOT with separate print calls. Should build an output string and print that once instead
                    foreach (var node in callNode.Args)
                    {
                        GenPrint(node);
                    }
                    break;
                }
                default:
                    for (var i = 0; i < callNode.Args.Count; i++)
                    {
                        //TODO: Pass type info to func def
                        if (i < 6)
                        {
                            var reg = new VirtualRegister(RegisterType.Argument, i, false);
                            LoadNode(callNode.Args[i], reg);
                        }
                        //TODO: SPILL ARGS ki kéne találni hogy hogy kezelem a címeket az ir-ban. nevekkel most, itt az mán nem lesz elég asszem
                        // else
                        // {
                        //     // var reg = Context.ReserveNextRegister();
                        //     var reg = Context.GetNewVirtualRegister(false);
                        //     LoadNode(callNode.Args[i], reg);
                        //     Emit(Operation.Push, reg);//new Instructions.Push(reg));
                        //     // Context.FreeRegister(reg);
                        // }
                    }

                    Emit(Operation.Call, new LabelOperand(name.Id));
                    break;
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    public void GenPrint(Node node)
    {
        var type = node.GetNodeType(Context);
        var vreg = new VirtualRegister(RegisterType.Argument, 0, type == PyType.Float);
        LoadNode(node, vreg);
        
        switch (type)
        {
            case PyType.Int:
                Emit(Operation.Call, Generator.PrintIntLabel);
                break;
            case PyType.Float:
                Emit(Operation.Call, Generator.PrintFloatLabel);
                break;
            case PyType.Boolean:
                Emit(Operation.Call, Generator.PrintBoolLabel);
                break;
            case PyType.String:
                Emit(Operation.Call, Generator.PrintLabel);
                break;
            // case PyType.Double:
            //     break;
            // case PyType.List:
            //     break;
            // case PyType.Unknown:
            //     break;
            default:
                throw new NotImplementedException();
        }
        
        // NOTE: Print newline
        Emit(Operation.Load, [VirtualRegister.Arg1, 10, PyType.Int]);
        Emit(Operation.Call, Generator.PrintCharLabel);
    }
    
    //TODO: Will have to think about if determining the destination ahead of time is a good idea. It for sure is needed sometimes.
    // Maybe a bool flag to set a desired destination, else get random one and return that?
    // WHAT HAPPENS WHEN THE NODE WE HAVE TO LOAD IS A FLOAT BUT DESTINATION IS AN INT REGISTER. LIKE NOW. DESTINATION MUST NOT BE STATIC INPUT HERE.
    // RegisterType could be an input. But is there a case where we WANT to specify an EXACT register? Could be optional.
    public void LoadNode(Node node, VirtualRegister destination)
    {
        var type = node.GetNodeType(Context);
        
        //TODO: Itt kéne csereberélni VAGY eldönteni hogy na akkor milyen destination. a type alapján
        
        //TODO NOW: Add exception to throw when this happens maybe not here but check current asm output. this shouldnt run
        // Either add check for asm instr. or ir instr. or both. Maybe both.
        // This might be solved after introducing separate XmmRegister class, revisit later.
        
        if (node.TryGetIntValue(out var intVal))
        {
            Emit(Operation.Load, [destination, intVal, PyType.Int]);
        }
        else if (node.TryGetFloatValue(out var floatVal))
        {
            // Temp register needed for float imm
            Emit(Operation.Load, [destination, floatVal, PyType.Float, Context.GetNewVirtualRegister(true)]);
        }
        else if (node.TryGetBoolValue(out var boolVal))
        {
            Emit(Operation.Load, [destination, boolVal, PyType.Boolean]);
        }
        else if(node.TryGetStringValue(out var str))
        {
            Emit(Operation.Load, [destination, new ImmediateOperand<string>(str), PyType.String]);
        }
        else
        {
            switch (node)
            {
                case Name name:
                    var variable = Context.GetVariable(name.Id);
                    Emit(Operation.Load, [destination, variable, variable.Type]);
                    break;
                case AugAssign augAssign:
                    LoadBinOp(augAssign.Operation, augAssign.Target, augAssign.Value, type, destination);
                    break;
                case BinOp binOp:
                    LoadBinOp(binOp.Operator, binOp.Left, binOp.Right, type, destination);
                    break;
                case UnaryOp unaryOp:
                    LoadUnaryOp(unaryOp, destination);
                    break;
                case BoolOp boolOp:
                    LoadBoolOp(boolOp, destination);
                    break;
                case Call call:
                    GenCall(call);
                    if (destination.Type != RegisterType.Return)
                    {
                        var retReg = new VirtualRegister(RegisterType.Return, type == PyType.Float);
                        Emit(Operation.Move, [destination, retReg]);
                    }
                    // if(!register.Equals(Registers.RAX)) Emit(new Instructions.Mov(register, Registers.RAX));
                    // type = ValueType.Int;
                    break;
                case List list:
                    throw new NotImplementedException();
                    //TODO: Load list pointer?? What
                    break;
                case Subscript subscript:
                    LoadSubscript(subscript, destination);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
    }

    private void LoadSubscript(Subscript subscript, VirtualRegister register)
    {
        var name = subscript.Value.GetName();
        var list = Context.GetVariable(name);
        Emit(Operation.Load, [VirtualRegister.Arg1, new ImmediateOperand<string>(name), PyType.String]);
        LoadNode(subscript.Slice, VirtualRegister.Arg2);
        if (subscript.Slice.TryGetIntValue(out var index))
        {
            var itemType = list.ItemTypes[index];
            if (itemType == PyType.Int)
            {
                Emit(Operation.Call, [Generator.GetListItem_int_Label]);
                Emit(Operation.Move, [register, VirtualRegister.Return]);
            }
            else if (itemType == PyType.Float)
            {
                Emit(Operation.Call, [Generator.GetListItem_float_Label]);
                Emit(Operation.Move, [register, VirtualRegister.FloatReturn]);
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else
        {
            throw new NotImplementedException();
        }
        // Emit(Operation.Call, [Generator.GetListItemLabel]);
        
    }
    
    private void LoadBoolOp(BoolOp boolOp, VirtualRegister register)
    {
        // In the context of Boolean operations, and also when expressions are used by control flow statements,
        // the following values are interpreted as false: False, None, numeric zero of all types, and empty strings
        // and containers (including strings, tuples, lists, dictionaries, sets and frozensets).
        // All other values are interpreted as true.
        var resultType = boolOp.GetNodeType(Context);
        
        LoadNode(boolOp.Values[0], register);
        for (var i = 1; i < boolOp.Values.Count; i++)
        {
            //TODO: Note that neither and nor or restrict the value and type they return to False and True, but rather return the last evaluated argument.
            // https://docs.python.org/3.13/reference/expressions.html#boolean-operations
            // return type
            var reg2 = Context.GetNewVirtualRegister(false);
            LoadNode(boolOp.Values[i], reg2);
            switch (boolOp.Operator)
            {
                case BooleanOperators.And:
                    Emit(Operation.And, [register, reg2, register]);
                    break;
                case BooleanOperators.Or:
                    Emit(Operation.Or, [register, reg2, register]);
                    break;
            }
        }
    }

    private void LoadUnaryOp(UnaryOp unaryOp, VirtualRegister destination)
    {
        LoadNode(unaryOp.Operand, destination);
        
        switch (unaryOp.Operator)
        {
            // -
            case UnaryOperators.USub:
            {
                //TODO: Temp only required for floats
                var tempReg = Context.GetNewVirtualRegister(true);
                Emit(Operation.Neg, [destination, tempReg]);
                break;
            }
            // +
            case UnaryOperators.UAdd:
                //TODO:?
                // The unary + (plus) operator yields its numeric argument unchanged
                break;
            // not
            case UnaryOperators.Not:
            {
                var tempReg = Context.GetNewVirtualRegister(false);
                Emit(Operation.Not, [destination, tempReg]);
                break;
            }
            // ~
            case UnaryOperators.Invert:
                Emit(Operation.Invert, destination);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public void LoadBinOp(BinaryOperator op, Node leftNode, Node rightNode, PyType resultType, VirtualRegister register)
    {
        var leftType = leftNode.GetNodeType(Context);
        var rightType = rightNode.GetNodeType(Context);
        var isDiv = op is BinaryOperators.Div;
        
        var leftReg = Context.GetNewVirtualRegister(leftType == PyType.Float);
        LoadNode(leftNode, leftReg);
        // For division, we convert any int values to floats
        if ((isDiv && leftType == PyType.Int) || (rightType == PyType.Float && leftType == PyType.Int))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(Operation.Convert, [freg, leftReg, PyType.Float, PyType.Int]);
            leftReg = freg;
            leftType = PyType.Float;
        }
        var rightReg = Context.GetNewVirtualRegister(rightType == PyType.Float);
        LoadNode(rightNode, rightReg);
        if ((isDiv && rightType == PyType.Int) || (leftType == PyType.Float && rightType == PyType.Int))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(Operation.Convert, [freg, rightReg, PyType.Float, PyType.Int]);
            rightReg = freg;
            rightType = PyType.Float;
        }

        // var resultType = binOp.GetNodeType(Context);

        switch (op)
        {
            case BinaryOperators.Add:
                Emit(Operation.Add, [leftReg, rightReg, register]);
                break;
            case BinaryOperators.Sub:
                Emit(Operation.Sub, [leftReg, rightReg, register]);
                break;
            case BinaryOperators.Mult:
                Emit(Operation.Mult, [leftReg, rightReg, register]);
                break;
            case BinaryOperators.Div:
                Emit(Operation.Div, [leftReg, rightReg, register]);
                break;
            case BinaryOperators.Mod:
                Emit(Operation.Mod, [leftReg, rightReg, register]);
                break;
            case BinaryOperators.Pow:
                Emit(Operation.Convert, [VirtualRegister.FloatArg1, leftReg, PyType.Double, leftType]);
                Emit(Operation.Convert, [VirtualRegister.FloatArg2, rightReg, PyType.Double, rightType]);
                Emit(Operation.Call, [Generator.PowLabel]);
                Emit(Operation.Convert, [register, VirtualRegister.FloatReturn, resultType, PyType.Double]);
                break;
            // //TODO: Check
            // case BinaryOperators.FloorDiv:
            //     Emit(new Instructions.Mov(Registers.RAX, leftReg));
            //     Emit(new Instructions.Cdq());
            //     Emit(new Instructions.Idiv(rightReg));
            //     return Registers.RAX;
            // case BinaryOperators.MatMult:
            //     throw new NotImplementedException();
            // &
            case BinaryOperators.BitAnd:
                Emit(Operation.BitAnd, [leftReg, rightReg, register]);
                break;
            // |
            case BinaryOperators.BitOr:
                Emit(Operation.BitOr, [leftReg, rightReg, register]);
                break;
            // ^
            case BinaryOperators.BitXor:
                Emit(Operation.BitXor, [leftReg, rightReg, register]);
                break;
            // <<
            case BinaryOperators.LShift:
                Emit(Operation.LShift, [leftReg, rightReg, register]);
                break;
            // >>
            case BinaryOperators.RShift:
                Emit(Operation.RShift, [leftReg, rightReg, register]);
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public VirtualRegister Load(string name)
    {
        var variable = Context.GetVariable(name);
        var register = Context.GetNewVirtualRegister(variable.Type == PyType.Float);
        Emit(Operation.Load, [register, variable, variable.Type]);
        return register;
    }
    
    public Variable Store(Node node, string name)
    {
        var type = node.GetNodeType(Context);
        var variable = Context.AddVariable(name, type);
        
        if (node.TryComputeValue(out var value, out _))
        {
            if (type == PyType.Float)
            {
                // Storing immediate float value requires a temp register.
                var tempReg = Context.GetNewVirtualRegister(true);
                Emit(Operation.Store, [variable, value, type, tempReg]);
            }
            else
            {
                Emit(Operation.Store, [variable, value, type]);
            }
        }
        else if(node.TryGetNameValue(out var sourceName))
        {
            var sourceVar = Context.GetVariable(sourceName);
            var destination = Context.GetNewVirtualRegister(type == PyType.Float);
            Emit(Operation.Load, [destination, sourceVar, sourceVar.Type]);
            Emit(Operation.Store, [variable, destination, sourceVar.Type]);
            //TODO: Handle if type changes
        }
        else if (node is List listNode)
        {
            Emit(Operation.Load, [VirtualRegister.Arg1, new ImmediateOperand<string>(name), PyType.String]);
            Emit(Operation.Call, [Generator.CreateListLabel]);

            foreach (var itemNode in listNode.Elements)
            {
                var itemType = itemNode.GetNodeType(Context);
                variable.ItemTypes.Add(itemType);
                
                if (itemType == PyType.Int)
                {
                    LoadNode(itemNode, VirtualRegister.Arg2);
                    Emit(Operation.Load, [VirtualRegister.Arg1, new ImmediateOperand<string>(name), PyType.String]);
                    Emit(Operation.Call, [Generator.AppendListItem_int_Label]);
                }
                else if (itemType == PyType.Float)
                {
                    LoadNode(itemNode, VirtualRegister.FloatArg1);
                    Emit(Operation.Load, [VirtualRegister.Arg1, new ImmediateOperand<string>(name), PyType.String]);
                    Emit(Operation.Call, [Generator.AppendListItem_float_Label]);
                }
            }
        }
        else
        {
            var destination = Context.GetNewVirtualRegister(type == PyType.Float);
            LoadNode(node, destination);
            Emit(Operation.Store, [variable, destination, type]);
        }

        return variable;
    }
    
    public void PrependPrologue()
    {
        // Save the old base pointer
        IrInstructions.Insert(0, new IrInstruction(Operation.Push, [VirtualRegister.FramePtr]));
        // Set the new base pointer
        IrInstructions.Insert(1, new IrInstruction(Operation.Move, [VirtualRegister.FramePtr, VirtualRegister.StackPtr]));
        var offset = Math.Abs(Context.CurrentOffset);
        // Allocate space on the stack
        IrInstructions.Insert(2, new IrInstruction(Operation.Sub, [VirtualRegister.StackPtr, offset, VirtualRegister.StackPtr]));
        
        // // Save the old base pointer
        // Lines.Insert(0, new Instructions.Push(Registers.FramePointer_RBP).ToString());
        // // Set the new base pointer
        // Lines.Insert(1, new Instructions.Mov(Registers.FramePointer_RBP, Registers.StackPointer_RSP).ToString());
        // Lines.Insert(2, new Instructions.Sub(Registers.StackPointer_RSP, Math.Abs(Context.CurrentOffset)).ToString());
    }
    
    public void EndStackFrame()
    {
        // Clean up local variables
        Emit(Operation.Move, [VirtualRegister.StackPtr, VirtualRegister.FramePtr]);
        // Restore the old base pointer
        Emit(Operation.Pop, [VirtualRegister.FramePtr]);
        // Return
        Emit(Operation.Return);
        
        // // Clean up local variables
        // Emit(new Instructions.Mov(Registers.StackPointer_RSP, Registers.FramePointer_RBP));
        // // Restore the old base pointer
        // Emit(new Instructions.Pop(Registers.FramePointer_RBP));
        // // Return
        // Emit(new Instructions.Ret());
    }

    public void Emit(IrInstruction instruction)
    {
        IrInstructions.Add(instruction);
    }

    public void Emit(Operation operation)
    {
        IrInstructions.Add(new IrInstruction(operation));
    }

    public void Emit(Operation operation, List<Operand> operands)
    {
        var ir = new IrInstruction(operation, operands);
        IrInstructions.Add(ir);
    }
    
    public void Emit(Operation operation, Operand operand)
    {
        var ir = new IrInstruction(operation, operand);
        IrInstructions.Add(ir);
    }

    public void Emit(Operation operation, object operand)
    {
        var ir = new IrInstruction(operation, [operand]);
        IrInstructions.Add(ir);
    }
    
    public void Emit(Operation operation, List<object> operands)
    {
        var ir = new IrInstruction(operation, operands);
        IrInstructions.Add(ir);
    }
    
    public void Print()
    {
        PrintInstructions(Name, IrInstructions);
        foreach (var function in FunctionBuilders)
        {
            PrintInstructions(function.Name, function.IrInstructions);
        }
    }

    public void PrintInstructions(string label, List<IrInstruction> irList)
    {
        Console.WriteLine($"{label}:");
        foreach (var ir in irList)
        {
            if (ir.Operation == Operation.Label)
            {
                Console.WriteLine($"{ir}");
            }
            else
            { 
                Console.WriteLine($"    {ir}");
            }
        }
        Console.WriteLine();
    }
}

public class RangeValues
{
    public Node Start = new Constant(0);
    public Node End;
    public Node Increment = new Constant(1);
}