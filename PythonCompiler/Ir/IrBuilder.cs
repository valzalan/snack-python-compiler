using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

using PythonCompiler.PythonAst;

/// <summary>
/// Generates a list of IR instructions from a list of AST nodes.
/// </summary>

//TODO: Rename methods to "Build..."
public class IrBuilder
{
    private BasicBlock _currentBlock;

    private HashSet<BasicBlock> _blocks = [];

    public List<BasicBlock> GetBlocks()
    {
        return _blocks.ToList();
    }

    public bool IsCurrentBlockClosed()
    {
        return _currentBlock.IsClosed;
    }

    public List<IrInstruction> IrInstructions = [];

    public IrContext Context = new();

    //TODO: Remove!
    public List<IrBuilder> FunctionBuilders = [];

    public IrBuilder()
    {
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
                GenWhileLoop(whileNode);
                break;
            case Break:
                Emit(new Br(Context.CurrentLoopEndBlock));
                CloseCurrentBlock();
                break;
            case Continue:
                Emit(new Br(Context.CurrentNextLoopBlock));
                CloseCurrentBlock();
                break;
            case PythonAst.Call call:
                GenCall(call);
                break;
            case FunctionDef functionDef:
                GenFunctionDef(functionDef);
                break;
            case Return ret:
                BuildReturn(ret);
                break;
            default:
                throw new NotImplementedException();
        }
        
        // Context.PrintStatus();
    }

    private void BuildReturn(Return ret)
    {
        var type = ret.Value.GetNodeType(Context);
        var value = LoadNode(ret.Value);
        Emit(new Ret(value, type));
        CloseCurrentBlock();
    }

    //TODO: Arg types!
    private void GenFunctionDef(FunctionDef functionDef)
    {
        var functionBuilder = new IrBuilder();
        var argCount = functionDef.Args.Args.Count;
        
        // Register arguments
        for (var i = 0; i < Math.Min(argCount, 6); i++)
        {
            var arg = functionDef.Args.Args[i];
            var variable = functionBuilder.Context.AddVariable(arg.Name, PyType.Int);
            var reg = Registers.GetArgRegister(i);
            functionBuilder.Emit(new Store(variable, reg, variable.Type));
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

    public void GenWhileLoop(While whileNode)
    {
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
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        Build(whileNode.Body);
        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(testBlock);
        var testReg = LoadNode(whileNode.Test);
        Emit(new Brif(testReg, bodyBlock, endBLock));
        CloseCurrentBlock();

        SetCurrentBlock(endBLock);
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
                    Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String));
                    Emit(IrOp.Call, [AssemblyEmitter.SetListItem_int_Label]);
                }
                else if (type == PyType.Float)
                {
                    LoadNode(node.Value, Registers.GetArgRegister(0, true));
                    LoadNode(subscript.Slice, Registers.GetArgRegister(1));
                    Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String));
                    Emit(IrOp.Call, [AssemblyEmitter.SetListItem_float_Label]);
                }
                else if(type == PyType.Boolean)
                {
                    LoadNode(node.Value, Registers.GetArgRegister(1));
                    LoadNode(subscript.Slice, Registers.GetArgRegister(2));
                    Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String));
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
                    Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String));
                    Emit(new Load(Registers.GetArgRegister(2), new ImmOperand<int>((int) type), PyType.Int));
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
        Emit(new Store(variable, reg, type));
    }

    //TODO: Float types?
    public void GenLoop(List<Node> body, string loopVarName, RangeValues range)
    {
        // var testBlock = new BasicBlock("test")
        // {
        //     Label = Context.GetNewLocalLabel()
        // };
        var bodyBlock = new BasicBlock("body")
        {
            Label = Context.GetNewLocalLabel()
        };
        var endBlock = new BasicBlock("end")
        {
            Label = Context.GetNewLocalLabel()
        };
        var nextLoopBlock = new BasicBlock("nextLoop")
        {
            Label = Context.GetNewLocalLabel()
        };
        // var decBlock = new BasicBlock("dec")
        // {
        //     Label = Context.GetNewLocalLabel()
        // };
        var incBlock = new BasicBlock("inc")
        {
            Label = Context.GetNewLocalLabel()
        };

        Context.CurrentLoopEndBlock = endBlock;
        Context.CurrentNextLoopBlock = nextLoopBlock;

        var loopVar = Store(range.Start, loopVarName);
        //TODO: Avoid collisions
        var endVar = Store(range.End, "end");
        var incVar = Store(range.Increment, "inc");

        Emit(new Br(incBlock));
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        Build(body);
        if (!_currentBlock.IsClosed)
        {
            Emit(new Br(nextLoopBlock));
            CloseCurrentBlock();
        }

        SetCurrentBlock(nextLoopBlock);
        var loopReg1 = Load(loopVarName);
        var incReg1 = Load(incVar.Name);
        var loopRegRes = new VirtualRegister();
        Emit(new Add(loopRegRes, incReg1, loopReg1));
        Emit(new Store(loopVar, loopRegRes, loopVar.Type));
        Emit(new Br(incBlock));
        CloseCurrentBlock();

        // SetCurrentBlock(testBlock);
        // var res = new VirtualRegister();
        // var incReg2 = Load(incVar.Name);
        // Emit(new Cmp(Condition.Less, false, res, incReg2, new ImmOperand<int>(0)));
        // Emit(new Brif(res, decBlock, incBlock));
        // CloseCurrentBlock();

        //TODO: Get next item addr, check if its 0? if not, nextloop?
        SetCurrentBlock(incBlock);
        var res2 = new VirtualRegister();
        var loopReg2 = Load(loopVarName);
        var endReg1 = Load(endVar.Name);
        Emit(new Cmp(Condition.Less, res2, loopReg2, endReg1));
        Emit(new Brif(res2, bodyBlock, endBlock));
        CloseCurrentBlock();

        // SetCurrentBlock(decBlock);
        // var res3 = new VirtualRegister();
        // var loopReg3 = Load(loopVarName);
        // var endReg2 = Load(endVar.Name);
        // Emit(new Cmp(Condition.Greater, false, res3, loopReg3, endReg2));
        // Emit(new Brif(res3, bodyBlock, endBlock));
        // CloseCurrentBlock();

        SetCurrentBlock(endBlock);
    }
    
    //TODO: List arguments
    public void GenForLoop(For forNode)
    {
        //TODO: Load iter node instead?
        if (forNode.Iter is PythonAst.Call call)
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
        _currentBlock = block;
        _blocks.Add(block);
    }

    public void CloseCurrentBlock()
    {
        _currentBlock.Close();
    }

    public void GenIf(If node)
    {
        var hasOrElse = node.OrElse.Count != 0;
        var prevBlock = _currentBlock;
        var bodyBlock = new BasicBlock("body")
        {
            Label = Context.GetNewLocalLabel(),
        };
        var endBlock = new BasicBlock("end")
        {
            Label = Context.GetNewLocalLabel()
        };

        var testReg = LoadNode(node.Test);

        SetCurrentBlock(bodyBlock);
        Build(node.Body);
        if (!_currentBlock.IsClosed)
        {
            Emit(new Br(endBlock));
            CloseCurrentBlock();
        }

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
            prevBlock.Emit(new Brif(testReg, bodyBlock, elseBlock));
        }
        else
        {
            prevBlock.Emit(new Brif(testReg, bodyBlock, endBlock));
        }
        prevBlock.Close();

        SetCurrentBlock(endBlock);
    }

    //TODO: Handle multiple comparisons
    public IRegister GenCompare(Compare compare, IRegister? result = null)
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

        if (isFloat)
        {
            Emit(new Fcmp(cond, result, leftReg, rightReg));
        }
        else
        {
            Emit(new Cmp(cond, result, leftReg, rightReg));
        }

        return result;
    }
    
    public void GenCall(PythonAst.Call callNode)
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
                    var args = new List<IRegister>();
                    var argTypes = new List<PyType>();
                    for (var i = 0; i < callNode.Args.Count; i++)
                    {
                        var argNode = callNode.Args[i];
                        var reg = LoadNode(argNode);
                        args.Add(reg);
                        var type = argNode.GetNodeType(Context);
                        argTypes.Add(type);
                    }

                    var result = new VirtualRegister();
                    Emit(new Call(new Label(name.Id), result, PyType.Int, args, argTypes));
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
            var argReg = LoadNode(node);
            var label = AssemblyEmitter.GetPrintLabelForType(type);
            Emit(new Call(label, [argReg], [type]));
        }
        else if(node is Subscript subscript)
        {
            //TODO: Should store whole context in runtime too. Then have a print call, add variable name as argument, get type and print in runtime?
            
            var name = subscript.Value.GetName();
            
            //TODO: Valszeg kell majd egy LoadNodeType, ami ezt csinálja minden node-ra
            LoadNode(subscript.Slice, Registers.GetArgRegister(1));
            Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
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
            Emit(new Load(destination, intVal, PyType.Int));
        }
        else if (node.TryGetFloatValue(out var floatVal))
        {
            // Temp register needed for float imm
            Emit(new Load(destination, floatVal, PyType.Float));
        }
        else if (node.TryGetBoolValue(out var boolVal))
        {
            Emit(new Load(destination, boolVal, PyType.Boolean));
        }
        else if(node.TryGetStringValue(out var str))
        {
            Emit(new Load(destination, new ImmOperand<string>(str), PyType.String));
        }
        else
        {
            switch (node)
            {
                case Name name:
                    var variable = Context.GetVariable(name.Id);
                    Emit(new Load(destination, variable, variable.Type));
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
                case Compare compare:
                    GenCompare(compare, destination);
                    break;
                case PythonAst.Call call:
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
        Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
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
    private IRegister LoadBoolOp(BoolOp boolOp, IRegister? result = null)
    {
        // In the context of Boolean operations, and also when expressions are used by control flow statements,
        // the following values are interpreted as false: False, None, numeric zero of all types, and empty strings
        // and containers (including strings, tuples, lists, dictionaries, sets and frozensets).
        // All other values are interpreted as true.
        var resultType = boolOp.GetNodeType(Context);

        if (result == null) result = new VirtualRegister(resultType == PyType.Float);

        var reg1 = LoadNode(boolOp.Values[0]);
        for (var i = 1; i < boolOp.Values.Count; i++)
        {
            //TODO: Note that neither and nor or restrict the value and type they return to False and True, but rather return the last evaluated argument.
            // https://docs.python.org/3.13/reference/expressions.html#boolean-operations
            // return type
            // var reg2 = new VirtualRegister();
            var reg2 = LoadNode(boolOp.Values[i]);
            switch (boolOp.Operator)
            {
                case BooleanOperators.And:
                    Emit(new And(result, reg1, reg2));
                    break;
                case BooleanOperators.Or:
                    Emit(new Or(result, reg1, reg2));
                    break;
            }
        }

        return result;
    }

    private IRegister LoadUnaryOp(UnaryOp unaryOp, IRegister? result = null)
    {
        var type = unaryOp.Operand.GetNodeType(Context);

        if (result == null) result = new VirtualRegister(type == PyType.Float);

        var value = LoadNode(unaryOp.Operand);
        
        switch (unaryOp.Operator)
        {
            // -
            case UnaryOperators.USub:
            {
                if (type == PyType.Float)
                {
                    Emit(new FNeg(result, value));
                }
                else
                {
                    Emit(new Neg(result, value));
                }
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
                Emit(new Not(result, value));
                break;
            }
            // ~
            case UnaryOperators.Invert:
                Emit(new Invert(result, value));
                break;
            default:
                throw new NotImplementedException();
        }

        return result;
    }

    public IRegister Convert(IRegister value, PyType type, PyType toType, IRegister? result = null)
    {
        if (result == null)
        {
            result = new VirtualRegister(toType == PyType.Float || toType == PyType.Double);
        }

        Emit(new Convert(result, toType, value, type));
        return result;
    }

    public IRegister LoadBinOp(BinaryOperator binOp, Node leftNode, Node rightNode, PyType resultType, IRegister? result = null)
    {
        var isFloat = resultType == PyType.Float;

        var leftType = leftNode.GetNodeType(Context);
        var rightType = rightNode.GetNodeType(Context);
        var isDiv = binOp is BinaryOperators.Div;

        if (result == null) result = new VirtualRegister(resultType == PyType.Float);

        var leftReg = LoadNode(leftNode);
        // For division, we convert any int values to floats
        if ((isDiv && leftType == PyType.Int) || (rightType == PyType.Float && leftType == PyType.Int))
        {
            leftReg = Convert(leftReg, PyType.Int, PyType.Float);
            leftType = PyType.Float;
        }

        var rightReg = LoadNode(rightNode);
        if ((isDiv && rightType == PyType.Int) || (leftType == PyType.Float && rightType == PyType.Int))
        {
            rightReg = Convert(rightReg, PyType.Int, PyType.Float);
            rightType = PyType.Float;
        }

        switch (binOp)
        {
            case BinaryOperators.Add:
                if (isFloat)
                {
                    Emit(new Fadd(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Add(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.BitAnd:
                Emit(new BitAnd(result, leftReg, rightReg));
                break;
            case BinaryOperators.BitOr:
                Emit(new BitOr(result, leftReg, rightReg));
                break;
            case BinaryOperators.BitXor:
                Emit(new BitXor(result, leftReg, rightReg));
                break;
            //TODO: Is div ALWAYS going to be an fdiv? Division of integers results in a float...
            case BinaryOperators.Div:
                Emit(new Fdiv(result, leftReg, rightReg));
                break;
            //TODO: This is going to be the normal div?
            case BinaryOperators.FloorDiv:
                Emit(new Div(result, leftReg, rightReg));
                break;
            case BinaryOperators.LShift:
                Emit(new Lshift(result, leftReg, rightReg));
                break;
            case BinaryOperators.MatMult:
                throw new NotImplementedException();
                break;
            case BinaryOperators.Mod:
                if (isFloat)
                {
                    Emit(new Fmod(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Mod(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.Mult:
                if (isFloat)
                {
                    Emit(new Fmult(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Mult(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.Pow:
                leftReg = Convert(leftReg, leftType, PyType.Double);
                // Emit(IrOp.Convert, [Registers.GetArgRegister(0, true), leftReg, PyType.Double, leftType]);
                rightReg = Convert(rightReg, rightType, PyType.Double);
                // Emit(IrOp.Convert, [Registers.GetArgRegister(1, true), rightReg, PyType.Double, rightType]);
                var callRes = new VirtualRegister(true);
                Emit(new Call(AssemblyEmitter.PowLabel, callRes, PyType.Double, [leftReg, rightReg], [PyType.Double, PyType.Double]));
                // Emit(IrOp.Call, [AssemblyEmitter.PowLabel]);
                Convert(callRes, PyType.Double, resultType);
                // Emit(IrOp.Convert, [result, Registers.Xmm0, resultType, PyType.Double]);
                break;
            case BinaryOperators.RShift:
                Emit(new Rshift(result, leftReg, rightReg));
                break;
            case BinaryOperators.Sub:
                if (isFloat)
                {
                    Emit(new Fsub(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Sub(result, leftReg, rightReg));
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(binOp));
        }

        return result;
    }
    
    public VirtualRegister Load(string name)
    {
        var variable = Context.GetVariable(name);
        var register = new VirtualRegister(variable.Type == PyType.Float);
        Emit(new Load(register, variable, variable.Type));
        return register;
    }
    
    public Variable Store(Node node, string name)
    {
        var type = node.GetNodeType(Context);
        var variable = Context.AddVariable(name, type);
        
        if (node.TryComputeValue(out var value, out _))
        {
            Emit(new Store(variable, value, type));
        }
        else if(node.TryGetNameValue(out var sourceName))
        {
            var sourceVar = Context.GetVariable(sourceName);
            var destination = new VirtualRegister(type == PyType.Float);
            Emit(new Load(destination, sourceVar, sourceVar.Type));
            Emit(new Store(variable, destination, sourceVar.Type));
            //TODO: Handle if type changes
        }
        else if (node is List listNode)
        {
            Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
            Emit(IrOp.Call, [AssemblyEmitter.CreateListLabel]);

            foreach (var itemNode in listNode.Elements)
            {
                var itemType = itemNode.GetNodeType(Context);
                variable.ItemTypes.Add(itemType);
                
                if (itemType == PyType.Int)
                {
                    LoadNode(itemNode, Registers.GetArgRegister(1));
                    Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
                    Emit(IrOp.Call, [AssemblyEmitter.AppendListItem_int_Label]);
                }
                else if (itemType == PyType.Float)
                {
                    LoadNode(itemNode, Registers.GetArgRegister(0, true));
                    Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
                    Emit(IrOp.Call, [AssemblyEmitter.AppendListItem_float_Label]);
                }
                else if (itemType == PyType.Boolean)
                {
                    LoadNode(itemNode, Registers.GetArgRegister(1));
                    Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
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
            Emit(new Store(variable, dest, type));
        }

        return variable;
    }

    public void Emit(IrInstruction instruction)
    {
        _currentBlock.Emit(instruction);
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
    
    // public void PrintIr()
    // {
    //     PrintInstructions(Name, IrInstructions);
    //     foreach (var function in FunctionBuilders)
    //     {
    //         PrintInstructions(function.Name, function.IrInstructions);
    //     }
    // }
    //
    // public void PrintInstructions(string label, List<IrInstruction> irList)
    // {
    //     Console.WriteLine($"{label}:");
    //     foreach (var ir in irList)
    //     {
    //         Console.WriteLine(ir.Op == IrOp.Label ? $"{ir}" : $"    {ir}");
    //     }
    //     Console.WriteLine();
    // }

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