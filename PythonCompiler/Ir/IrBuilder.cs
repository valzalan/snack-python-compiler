using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

using PythonCompiler.PythonAst;

/// <summary>
/// Generates a list of IR instructions from a list of AST nodes.
/// </summary>

//TODO: Make word usages clear between Build, Gen, Emit
// Build and gen are kinda the same, emit is misleading i think, it just sounded cool
public class IrBuilder
{
    private BasicBlock _currentBasicBlock;

    private HashSet<BasicBlock> _blocks = [];

    public List<BasicBlock> GetBlocks()
    {
        return _blocks.ToList();
    }

    public List<IrInstruction> IrInstructions = [];

    public IrContext Context = new();

    //TODO: Remove!
    public List<IrBuilder> FunctionBuilders = [];

    public string Name;

    public IrBuilder(string name)
    {
        Name = name;
        SetCurrentBlock(new BasicBlock());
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
                GenWhileLoop2(whileNode);
                break;
            case Break:
                Emit(IrOp.Jump, Context.CurrentLoopEndLabel);
                break;
            case Continue:
                Emit(IrOp.Jump, Context.CurrentNextLoopLabel);
                break;
            case Call call:
                GenCall(call);
                break;
            case FunctionDef functionDef:
                GenFunctionDef(functionDef);
                break;
            case Return ret:
                var type = ret.Value.GetNodeType(Context);
                LoadNode(ret.Value, Registers.GetRetRegister(type == PyType.Float));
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
            var reg = Registers.GetArgRegister(i);
            functionBuilder.Emit(IrOp.Store, [variable, reg, variable.Type]);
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
        // functionBuilder.Emit(IrOp.Return);
        
        FunctionBuilders.Add(functionBuilder);
    }

    public void GenWhileLoop2(While whileNode)
    {
        var prevBlock = _currentBasicBlock;

        var testBlock = new BasicBlock("test")
        {
            Label = Context.GetNewLocalLabel()
        };
        var bodyBlock = new BasicBlock("body")
        {
            Label = Context.GetNewLocalLabel()
        };
        var endBLock = new BasicBlock("end")
        {
            Label = Context.GetNewLocalLabel()
        };

        Context.CurrentLoopEndBlock = endBLock;
        Context.CurrentNextLoopBlock = testBlock;

        Emit(new Br(testBlock));
        _currentBasicBlock.Close();

        SetCurrentBlock(bodyBlock);
        Build(whileNode.Body);
        Emit(new Br(testBlock));
        _currentBasicBlock.Close();

        SetCurrentBlock(testBlock);
        var result = new VirtualRegister();
        if (whileNode.Test is Compare compare)
        {
            GenCompare2(compare, result);
        }
        else
        {
            LoadNode(whileNode.Test, result);
        }

        Emit(new Brif(result, bodyBlock, endBLock));
        _currentBasicBlock.Close();

        SetCurrentBlock(endBLock);
    }

    public void GenWhileLoop(While whileNode)
    {
        var loopTestLabel = Context.GetNewLocalLabel();
        var loopBodyLabel = Context.GetNewLocalLabel();
        var loopEndLabel = Context.GetNewLocalLabel();
        
        Context.CurrentLoopEndLabel = loopEndLabel;
        Context.CurrentNextLoopLabel = loopTestLabel;
        
        Emit(IrOp.Jump, loopTestLabel);
        
        Emit(IrOp.Label, loopBodyLabel);
        Build(whileNode.Body);
        
        Emit(IrOp.Label, loopTestLabel);

        if (whileNode.Test is Compare compare)
        {
            GenCompare(compare);
            var lefType = compare.Left.GetNodeType(Context);
            var rightType = compare.Comparators[0].GetNodeType(Context);
            var isFloat = lefType == PyType.Float || rightType == PyType.Float;
            //TODO: Multiple compare operators?
            var op = compare.Operators[0].ToJumpIrOp(false, isFloat);
            Emit(op, loopBodyLabel);
        }
        else
        {
            var reg = LoadNode(whileNode.Test);
            //TODO: Compare to 0 and invert switch cases?
            Emit(IrOp.Compare, [reg, 1]);
            Emit(IrOp.JmpEq, loopBodyLabel);
        }
        
        Emit(IrOp.Label, loopEndLabel);
    }

    //TODO: We could also store the actual value of a variable in context when known, update it while we can,
    // could be useful. (eg.: to statically get index value for simple cases)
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
                var type = node.GetNodeType(Context);
                
                if (type == PyType.Int)
                {
                    LoadNode(node.Value, Registers.GetArgRegister(1));
                    LoadNode(subscript.Slice, Registers.GetArgRegister(2));
                    Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String]);
                    Emit(IrOp.Call, [AssemblyEmitter.SetListItem_int_Label]);
                }
                else if (type == PyType.Float)
                {
                    LoadNode(node.Value, Registers.GetArgRegister(0, true));
                    LoadNode(subscript.Slice, Registers.GetArgRegister(1));
                    Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String]);
                    Emit(IrOp.Call, [AssemblyEmitter.SetListItem_float_Label]);
                }
                else if(type == PyType.Boolean)
                {
                    LoadNode(node.Value, Registers.GetArgRegister(1));
                    LoadNode(subscript.Slice, Registers.GetArgRegister(2));
                    Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String]);
                    Emit(IrOp.Call, [AssemblyEmitter.SetListItem_bool_Label]);
                }
                else if (type == PyType.Unknown)
                {
                    throw new NotImplementedException();
                }
                else
                {
                    throw new NotImplementedException();
                }
                
                //TODO: KNOWN NEGATIVE INDEX!!!
                if (subscript.Slice.TryGetIntValue(out var index))
                {
                    var variable = Context.GetVariable(listName);
                    var itemType = node.Value.GetNodeType(Context);
                    variable.ItemTypes[index] = itemType;
                }
                else
                { 
                    var variable = Context.GetVariable(listName);
                    // So sad :( one unknown index and the whole thing collapses, bye bye types.
                    for (var i = 0; i < variable.ItemTypes.Count; i++)
                    {
                        variable.ItemTypes[i] = PyType.Unknown;
                    }

                    LoadNode(subscript.Slice, Registers.GetArgRegister(1));
                    Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String]);
                    Emit(IrOp.Load, [Registers.GetArgRegister(2), new ImmOperand<int>((int) type), PyType.Int]);
                    Emit(IrOp.Call, [AssemblyEmitter.SetListItemTypeLabel]);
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
        var reg = new VirtualRegister(type == PyType.Float);
        
        LoadBinOp(node.Operation, node.Target, node.Value, type, reg);
        
        var variable = Context.AddVariable(name, type);
        Emit(IrOp.Store, [variable, reg, type]);
    }
    
    //TODO: Float types
    public void GenLoop(List<Node> body, string loopVarName, RangeValues range)
    {
        var loopTestLabel = Context.GetNewLocalLabel();
        var loopBodyLabel = Context.GetNewLocalLabel();
        var loopEndLabel = Context.GetNewLocalLabel();
        var nextLoopLabel = Context.GetNewLocalLabel();
        var decreasingLabel = Context.GetNewLocalLabel();

        Context.CurrentLoopEndLabel = loopEndLabel;
        Context.CurrentNextLoopLabel = nextLoopLabel;
        
        var loopVar = Store(range.Start, loopVarName);
        var loopReg = Load(loopVarName);
        
        var endVar = Store(range.End, "~loopEndVar");
        var endReg = Load(endVar.Name);
       
        var incVar = Store(range.Increment, "~loopIncVar");
        var incReg = Load(incVar.Name);

        Emit(IrOp.Jump, loopTestLabel);
        
        Emit(IrOp.Label, loopBodyLabel);
        
        Build(body);
        
        Emit(IrOp.Label, nextLoopLabel);

        // update loop counter
        Emit(IrOp.Add, [loopReg, incReg, loopReg]);
        Emit(IrOp.Store, [loopVar, loopReg, loopVar.Type]);
        
        Emit(IrOp.Label, loopTestLabel);
        Emit(IrOp.Compare, [incReg, 0]);
        Emit(IrOp.JmpLess, decreasingLabel);

        Emit(IrOp.Compare, [loopReg, endReg]);
        Emit(IrOp.JmpLess, loopBodyLabel);
        
        Emit(IrOp.Jump, loopEndLabel);
        
        Emit(IrOp.Label, decreasingLabel);
        Emit(IrOp.Compare, [loopReg, endReg]);
        Emit(IrOp.JmpGreater, loopBodyLabel);
        
        Emit(IrOp.Label, loopEndLabel);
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

    public void SetCurrentBlock(BasicBlock block)
    {
        _currentBasicBlock = block;
        _blocks.Add(block);
    }

    public void GenIf(If node)
    {
        var hasOrElse = node.OrElse.Count != 0;
        var prevBlock = _currentBasicBlock;
        var bodyBlock = new BasicBlock("body")
        {
            Label = Context.GetNewLocalLabel(),
        };
        var endBlock = new BasicBlock("end")
        {
            Label = Context.GetNewLocalLabel()
        };

        var result = new VirtualRegister();

        if (node.Test is Compare compare)
        {
            GenCompare2(compare, result);
        }
        else
        {
            var test = LoadNode(node.Test);
            Emit(new Cmp(Condition.Equal, false, result, test, new ImmOperand<int>(1)));
        }

        SetCurrentBlock(bodyBlock);
        Build(node.Body);
        Emit(new Br(endBlock));
        _currentBasicBlock.Close();
        // bodyBlock.Emit(new Br(endBlock));
        // bodyBlock.Close();

        if (hasOrElse)
        {
            var elseBlock = new BasicBlock("else")
            {
                Label = Context.GetNewLocalLabel()
            };
            SetCurrentBlock(elseBlock);
            Build(node.OrElse);
            if (!elseBlock.IsClosed)
            {
                elseBlock.Emit(new Br(endBlock));
                elseBlock.Close();
            }
            prevBlock.Emit(new Brif(result, bodyBlock, elseBlock));
        }
        else
        {
            prevBlock.Emit(new Brif(result, bodyBlock, endBlock));
        }
        prevBlock.Close();

        SetCurrentBlock(endBlock);
    }

    //TODO: Handle multiple comparisons
    public VirtualRegister GenCompare2(Compare compare, VirtualRegister? result = null)
    {
        result ??= new VirtualRegister();

        var leftReg = LoadNode(compare.Left);
        var rightReg = LoadNode(compare.Comparators[0]);

        var leftType = compare.Left.GetNodeType(Context);
        //TODO: Multiple compare operators?
        var rightType = compare.Comparators[0].GetNodeType(Context);

        if (rightType == PyType.Float && leftType == PyType.Int)
        {
            var freg = new VirtualRegister(true);
            Emit(IrOp.Convert, [freg, leftReg, PyType.Float, PyType.Int]);
            leftReg = freg;
            leftType = PyType.Float;
        }

        if (leftType == PyType.Float && rightType == PyType.Int)
        {
            var freg = new VirtualRegister(true);
            Emit(IrOp.Convert, [freg, rightReg, PyType.Float, PyType.Int]);
            rightReg = freg;
            rightType = PyType.Float;
        }

        var isFloat = leftType == PyType.Float || rightType == PyType.Float;
        var cond = compare.Operators[0].ToConditionCode(isFloat, false);

        Emit(new Cmp(cond, isFloat, result, leftReg, rightReg));

        return result;
    }

    //TODO: Handle multiple comparisons
    public void GenCompare(Compare compare)
    {
        var leftType = compare.Left.GetNodeType(Context);
        var leftReg = LoadNode(compare.Left);
            
        var rightType = compare.Comparators[0].GetNodeType(Context);
        //TODO: Multiple compare operators?
        var rightReg = LoadNode(compare.Comparators[0]);
            
        if (rightType == PyType.Float && leftType == PyType.Int)
        {
            var freg = new VirtualRegister(true);
            Emit(IrOp.Convert, [freg, leftReg, PyType.Float, PyType.Int]);
            leftReg = freg;
            leftType = PyType.Float;
        }
            
        if (leftType == PyType.Float && rightType == PyType.Int)
        {
            var freg = new VirtualRegister(true);
            Emit(IrOp.Convert, [freg, rightReg, PyType.Float, PyType.Int]);
            rightReg = freg;
            rightType = PyType.Float;
        }
        
        Emit(IrOp.Compare, [leftReg, rightReg]);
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
                            var reg = Registers.GetArgRegister(i);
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

                    Emit(IrOp.Call, new Label(name.Id));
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
        //TODO: This wont work either when type is unknown. Well unless we convert the float into a regular register. We do it right now.
        var vreg = Registers.GetArgRegister(0, type == PyType.Float);
        
        if (type != PyType.Unknown)
        {
            LoadNode(node, vreg);
            Emit(IrOp.Call, AssemblyEmitter.GetPrintLabelForType(type));
        }
        else if(node is Subscript subscript)
        {
            //TODO: Should store whole context in runtime too. Then have a print call, add variable name as argument, get type and print in runtime?
            
            var name = subscript.Value.GetName();
            
            //TODO: Valszeg kell majd egy LoadNodeType, ami ezt csinálja minden node-ra
            LoadNode(subscript.Slice, Registers.GetArgRegister(1));
            Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String]);
            Emit(IrOp.Call, AssemblyEmitter.GetListItemTypeLabel);
            Emit(IrOp.Push, Registers.RAX);
            
            LoadNode(node, vreg);
            
            Emit(IrOp.Pop, Registers.GetArgRegister(1));
            Emit(IrOp.Call, AssemblyEmitter.PrintUnknownLabel);
        }
        else
        {
            throw new NotImplementedException();
        }
        
        // NOTE: Print newline
        Emit(IrOp.Load, [Registers.GetArgRegister(0), 10, PyType.Int]);
        Emit(IrOp.Call, AssemblyEmitter.PrintCharLabel);
    }
    
    // WHAT HAPPENS WHEN THE NODE WE HAVE TO LOAD IS A FLOAT BUT DESTINATION IS AN INT REGISTER?
    // RegisterType could be an input. But is there a case where we WANT to specify an EXACT register? Could be optional.
    public IRegister LoadNode(Node node, IRegister? destination = null)
    {
        var type = node.GetNodeType(Context);

        if (destination == null) destination = new VirtualRegister(type == PyType.Float);

        //TODO: Itt kéne csereberélni VAGY eldönteni hogy na akkor milyen destination. a type alapján
        
        //TODO NOW: Add exception to throw when this happens maybe not here but check current asm output. this shouldnt run
        // Either add check for asm instr. or ir instr. or both. Maybe both.
        // This might be solved after introducing separate XmmRegister class, revisit later.
        
        if (node.TryGetIntValue(out var intVal))
        {
            Emit(IrOp.Load, [destination, intVal, PyType.Int]);
        }
        else if (node.TryGetFloatValue(out var floatVal))
        {
            // Temp register needed for float imm
            Emit(IrOp.Load, [destination, floatVal, PyType.Float]);
        }
        else if (node.TryGetBoolValue(out var boolVal))
        {
            Emit(IrOp.Load, [destination, boolVal, PyType.Boolean]);
        }
        else if(node.TryGetStringValue(out var str))
        {
            Emit(IrOp.Load, [destination, new ImmOperand<string>(str), PyType.String]);
        }
        else
        {
            switch (node)
            {
                case Name name:
                    var variable = Context.GetVariable(name.Id);
                    Emit(IrOp.Load, [destination, variable, variable.Type]);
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
                    //TODO: Remove this check, redundant instructions should be removed at a later step (peephole?)
                    // if (destination.Type != RegisterType.Return)
                    // {
                    //     var retReg = new VirtualRegister(RegisterType.Return, type == PyType.Float);
                    //     Emit(IrOp.Move, [destination, retReg]);
                    // }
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

        return destination;
    }

    private void LoadSubscript(Subscript subscript, IOperand register)
    {
        var name = subscript.Value.GetName();
        var list = Context.GetVariable(name);
        Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String]);
        LoadNode(subscript.Slice, Registers.GetArgRegister(1));
        if (subscript.Slice.TryGetIntValue(out var index))
        {
            var itemType = list.ItemTypes[index];
            if (itemType == PyType.Int)
            {
                Emit(IrOp.Call, [AssemblyEmitter.GetListItem_int_Label]);
                Emit(IrOp.Move, [register, Registers.RAX]);
            }
            else if (itemType == PyType.Float)
            {
                Emit(IrOp.Call, [AssemblyEmitter.GetListItem_float_Label]);
                Emit(IrOp.Move, [register, Registers.Xmm0]);
            }
            else if(itemType == PyType.Boolean)
            {
                Emit(IrOp.Call, [AssemblyEmitter.GetListItem_bool_Label]);
                Emit(IrOp.Move, [register, Registers.RAX]);
            }
            else if (itemType == PyType.Unknown)
            {
                //TODO: GetListItemType?
                // Void pointerezni kéne?
                // A void pointer legalább fix regular registerbe fér, nem kell aggódni itt
                // Ez a register itt nagyon nem az igazi. DE MER ABBA VAN A CÍM. UNKNOWN TYPE == POINTER.
                // CSAK VISSZAADJUK A POINTERT ÍGY SZÉPEN, DEREF RUNTIMEON BELÜL 
                Emit(IrOp.Call, [AssemblyEmitter.GetListItem_unknown_Label]);
                Emit(IrOp.Move, [register, Registers.RAX]);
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

    //TODO: Implement short-circuiting!!!!
    private void LoadBoolOp(BoolOp boolOp, IRegister register)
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
            var reg2 = new VirtualRegister();
            LoadNode(boolOp.Values[i], reg2);
            var op = boolOp.Operator.ToIrOp();
            Emit(op, [register, reg2, register]);
        }
    }

    private void LoadUnaryOp(UnaryOp unaryOp, IRegister destination)
    {
        LoadNode(unaryOp.Operand, destination);
        
        switch (unaryOp.Operator)
        {
            // -
            case UnaryOperators.USub:
            {
                //TODO: Temp only required for floats
                var tempReg = new VirtualRegister(true);
                Emit(IrOp.Neg, [destination, tempReg]);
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
                var tempReg = new VirtualRegister();
                Emit(IrOp.Not, [destination, tempReg]);
                break;
            }
            // ~
            case UnaryOperators.Invert:
                Emit(IrOp.Invert, destination);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public void LoadBinOp(BinaryOperator binOp, Node leftNode, Node rightNode, PyType resultType, IOperand register)
    {
        var leftType = leftNode.GetNodeType(Context);
        var rightType = rightNode.GetNodeType(Context);
        var isDiv = binOp is BinaryOperators.Div;

        var leftReg = LoadNode(leftNode);
        // For division, we convert any int values to floats
        if ((isDiv && leftType == PyType.Int) || (rightType == PyType.Float && leftType == PyType.Int))
        {
            var freg = new VirtualRegister(true);
            Emit(IrOp.Convert, [freg, leftReg, PyType.Float, PyType.Int]);
            leftReg = freg;
            leftType = PyType.Float;
        }

        var rightReg = LoadNode(rightNode);
        if ((isDiv && rightType == PyType.Int) || (leftType == PyType.Float && rightType == PyType.Int))
        {
            var freg = new VirtualRegister(true);
            Emit(IrOp.Convert, [freg, rightReg, PyType.Float, PyType.Int]);
            rightReg = freg;
            rightType = PyType.Float;
        }
        
        if (binOp is BinaryOperators.Pow)
        {
            Emit(IrOp.Convert, [Registers.GetArgRegister(0, true), leftReg, PyType.Double, leftType]);
            Emit(IrOp.Convert, [Registers.GetArgRegister(1, true), rightReg, PyType.Double, rightType]);
            Emit(IrOp.Call, [AssemblyEmitter.PowLabel]);
            Emit(IrOp.Convert, [register, Registers.Xmm0, resultType, PyType.Double]);
            return;
        }
        
        // //TODO: Check
        // case BinaryOperators.FloorDiv:
        //     Emit(new Instructions.Mov(Registers.RAX, leftReg));
        //     Emit(new Instructions.Cdq());
        //     Emit(new Instructions.Idiv(rightReg));
        //     return Registers.RAX;
        // case BinaryOperators.MatMult:
        //     throw new NotImplementedException();
        
        Emit(binOp.ToIrOp(), [leftReg, rightReg, register]);
    }
    
    public VirtualRegister Load(string name)
    {
        var variable = Context.GetVariable(name);
        var register = new VirtualRegister(variable.Type == PyType.Float);
        Emit(IrOp.Load, [register, variable, variable.Type]);
        return register;
    }
    
    public Variable Store(Node node, string name)
    {
        var type = node.GetNodeType(Context);
        var variable = Context.AddVariable(name, type);
        
        if (node.TryComputeValue(out var value, out _))
        {
            Emit(IrOp.Store, [variable, value, type]);
        }
        else if(node.TryGetNameValue(out var sourceName))
        {
            var sourceVar = Context.GetVariable(sourceName);
            var destination = new VirtualRegister(type == PyType.Float);
            Emit(IrOp.Load, [destination, sourceVar, sourceVar.Type]);
            Emit(IrOp.Store, [variable, destination, sourceVar.Type]);
            //TODO: Handle if type changes
        }
        else if (node is List listNode)
        {
            Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String]);
            Emit(IrOp.Call, [AssemblyEmitter.CreateListLabel]);

            foreach (var itemNode in listNode.Elements)
            {
                var itemType = itemNode.GetNodeType(Context);
                variable.ItemTypes.Add(itemType);
                
                if (itemType == PyType.Int)
                {
                    LoadNode(itemNode, Registers.GetArgRegister(1));
                    Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String]);
                    Emit(IrOp.Call, [AssemblyEmitter.AppendListItem_int_Label]);
                }
                else if (itemType == PyType.Float)
                {
                    LoadNode(itemNode, Registers.GetArgRegister(0, true));
                    Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String]);
                    Emit(IrOp.Call, [AssemblyEmitter.AppendListItem_float_Label]);
                }
                else if (itemType == PyType.Boolean)
                {
                    LoadNode(itemNode, Registers.GetArgRegister(1));
                    Emit(IrOp.Load, [Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String]);
                    Emit(IrOp.Call, [AssemblyEmitter.AppendListItem_bool_Label]);
                }
                else
                {
                    throw new NotImplementedException();
                }
            }
        }
        else
        {
            var dest = LoadNode(node);
            Emit(IrOp.Store, [variable, dest, type]);
        }

        return variable;
    }

    public void Emit(IrInstruction instruction)
    {
        _currentBasicBlock.Emit(instruction);
        // IrInstructions.Add(instruction);
    }

    public void Emit(IrOp op)
    {
        var instr = new IrInstruction(op);
        Emit(instr);
    }
    
    public void Emit(IrOp op, IOperand operand)
    {
        var instr = new IrInstruction(op, operand);
        Emit(instr);
    }
    
    public void Emit(IrOp op, List<object> operands)
    {
        var instr = new IrInstruction(op, operands);
        Emit(instr);
    }
    
    public void PrintIr()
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
            Console.WriteLine(ir.Op == IrOp.Label ? $"{ir}" : $"    {ir}");
        }
        Console.WriteLine();
    }

    public void PrintBlocks()
    {
        foreach (var block in _blocks)
        {
            block.Print();
            Console.WriteLine("Predecessors:");
            foreach (var pbb in block.Predecessors)
            {
                Console.WriteLine($"    {pbb}");
            }
            Console.WriteLine("Successors:");
            foreach (var sbb in block.Successors)
            {
                Console.WriteLine($"    {sbb}");
            }
            Console.WriteLine();
        }
    }

    public void PrintCfg()
    {
        foreach (var block in _blocks)
        {
            block.PrintShortInfo();
            Console.WriteLine();
            Console.WriteLine("Predecessors:");
            foreach (var pbb in block.Predecessors)
            {
                Console.WriteLine($"    {pbb}");
            }
            Console.WriteLine("Successors:");
            foreach (var sbb in block.Successors)
            {
                Console.WriteLine($"    {sbb}");
            }
            Console.WriteLine();
        }
    }
}

public class RangeValues
{
    public Node Start = new Constant(0);
    public Node End;
    public Node Increment = new Constant(1);
}