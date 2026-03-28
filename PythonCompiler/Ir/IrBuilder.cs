using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

using PythonCompiler.PythonAst;

/// <summary>
/// Generates a list of IR instructions from a list of AST nodes.
/// </summary>

public class IrBuilder
{
    public IrBuilder(Scope? outerScope = null)
    {
        Context = new IrContext();
        Scope = new Scope(outerScope);

        var entryBlock = new BasicBlock();
        _returnVar = Scope.AddNewVariable("__ret", PyType.Int);
        _exitBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        _cfg = new IrControlFlowGraph(entryBlock, _exitBlock);
        SetCurrentBlock(entryBlock);
    }

    public IrContext Context;
    public Scope Scope;

    public List<IrFunction> NestedFunctions = [];

    private Variable _returnVar;
    private IrControlFlowGraph _cfg;
    private BasicBlock _exitBlock;
    private BasicBlock _currentBlock;

    public IrControlFlowGraph FinalizeCfg()
    {
        if (_hasNonVoidReturn)
        {
            var reg = Registers.GetRetRegister(_returnVar.Type.ToAsmType());
            _exitBlock.Emit(new Load(reg, _returnVar, _returnVar.Type));
        }
        _exitBlock.Emit(new Ret());
        _exitBlock.Close();

        if (!IsCurrentBlockClosed())
        {
            Emit(new Br(_exitBlock));
            CloseCurrentBlock();
        }

        _cfg.Cleanup();
        _cfg.Verify();
        return _cfg;
    }

    public bool IsCurrentBlockClosed()
    {
        return _currentBlock.IsClosed;
    }

    public BasicBlock GetCurrentBlock()
    {
        return _currentBlock;
    }

    public void SetCurrentBlock(BasicBlock block)
    {
        _currentBlock = block;
        _cfg.TryAddBlock(block);
    }

    public void CloseCurrentBlock()
    {
        _currentBlock.Close();
    }

    public void Emit(IrInstruction instruction)
    {
        _currentBlock.Emit(instruction);
    }

    // public void Emit(IrOp op)
    // {
    //     var instr = Extensions.CreateIrInstruction(op);
    //     Emit(instr);
    // }

    public void Emit(IrOp op, IRegister result, IOperand operand1, IOperand operand2)
    {
        var instr = Util.CreateIrInstruction(op, result, operand1, operand2);
        Emit(instr);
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
                BuildAssignment(assign);
                break;
            case AugAssign augAssign:
                BuildAugAssignment(augAssign);
                break;
            case If ifNode:
                BuildIf(ifNode);
                break;
            case For forNode:
                BuildForLoop(forNode);
                break;
            case While whileNode:
                BuildWhileLoop(whileNode);
                break;
            case Break:
                BuildBreak();
                break;
            case Continue:
                BuildContinue();
                break;
            case PythonAst.Call call:
                BuildCall(call);
                break;
            case Return ret:
                BuildReturn(ret);
                break;
            case FunctionDef funcDef:
                var func = new IrFunction(funcDef, Scope);
                func.Build();
                func.FinalizeCfg();
                NestedFunctions.Add(func);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public void BuildContinue()
    {
        Emit(new Br(Context.CurrentNextLoopBlock));
        CloseCurrentBlock();
    }

    public void BuildBreak()
    {
        Emit(new Br(Context.CurrentLoopEndBlock));
        CloseCurrentBlock();
    }

    private bool _hasNonVoidReturn;

    public void BuildReturn(Return ret)
    {
        if (ret.Value is not NoneConstant)
        {
            _hasNonVoidReturn = true;
            var type = ret.Value.GetNodeType(Scope);
            var value = LoadNode(ret.Value);
            Emit(new Store(_returnVar, value, type));
        }

        Emit(new Br(_exitBlock));
        CloseCurrentBlock();
    }

    public void BuildWhileLoop(While whileNode)
    {
        var testBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        var bodyBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        var endBLock = new BasicBlock()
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
    public void BuildAssignment(Assign node)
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
                //TODO:
                // var listName = subscript.Value.GetName();
                // var type = node.GetNodeType(Scope);
                //
                // if (type == PyType.Int)
                // {
                //     LoadNode(node.Value, Registers.GetArgRegister(1, type));
                //     LoadNode(subscript.Slice, Registers.GetArgRegister(2));
                //     Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String));
                //     // Emit(IrOp.Call, [AssemblyEmitter.SetListItem_int_Label]);
                // }
                // else if (type == PyType.Float)
                // {
                //     LoadNode(node.Value, Registers.GetArgRegister(0, true));
                //     LoadNode(subscript.Slice, Registers.GetArgRegister(1));
                //     Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String));
                //     // Emit(IrOp.Call, [AssemblyEmitter.SetListItem_float_Label]);
                // }
                // else if(type == PyType.Boolean)
                // {
                //     LoadNode(node.Value, Registers.GetArgRegister(1));
                //     LoadNode(subscript.Slice, Registers.GetArgRegister(2));
                //     Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String));
                //     // Emit(IrOp.Call, [AssemblyEmitter.SetListItem_bool_Label]);
                // }
                // else if (type == PyType.Unknown)
                // {
                //     throw new NotImplementedException();
                // }
                // else
                // {
                //     throw new NotImplementedException();
                // }
                //
                // //TODO: KNOWN NEGATIVE INDEX!!!
                // if (subscript.Slice.TryGetIntValue(out var index))
                // {
                //     var variable = Scope.GetVariable(listName);
                //     var itemType = node.Value.GetNodeType(Scope);
                //     // variable.ItemTypes[index] = itemType;
                // }
                // else
                // {
                //     var variable = Scope.GetVariable(listName);
                //     // So sad :( one unknown index and the whole thing collapses, bye bye types.
                //     // for (var i = 0; i < variable.ItemTypes.Count; i++)
                //     // {
                //     //     variable.ItemTypes[i] = PyType.Unknown;
                //     // }
                //
                //     LoadNode(subscript.Slice, Registers.GetArgRegister(1));
                //     Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(listName), PyType.String));
                //     Emit(new Load(Registers.GetArgRegister(2), new ImmOperand<int>((int) type), PyType.Int));
                //     // Emit(IrOp.Call, [AssemblyEmitter.SetListItemTypeLabel]);
                // }
                
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void BuildAugAssignment(AugAssign node)
    {
        var type = node.GetNodeType(Scope);
        var name = node.Target.GetName();
        var reg = new VirtualRegister(type);
        
        LoadBinOp(node.Operation, node.Target, node.Value, type, reg);
        
        var variable = Scope.SetVariable(name, type);
        Emit(new Store(variable, reg, type));
    }

    //TODO: Float types?
    public void GenLoop(List<Node> body, string loopVarName, RangeValues range)
    {
        //TODO: Decrement still not working! RangeValue needs a -1 in incr.

        var testBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        var bodyBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        var endBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        var nextLoopBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        var decBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        var incBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };

        Context.CurrentLoopEndBlock = endBlock;
        Context.CurrentNextLoopBlock = nextLoopBlock;

        var loopVar = Store(range.Start, loopVarName);
        var endReg = LoadNode(range.End);
        var incReg = LoadNode(range.Increment);
        var incType = range.Increment.GetNodeType(Scope);
        var endType = range.End.GetNodeType(Scope);

        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        Build(body);
        if (!_currentBlock.IsClosed)
        {
            Emit(new Br(nextLoopBlock));
            CloseCurrentBlock();
        }

        SetCurrentBlock(nextLoopBlock);

        var loopReg = Load(loopVarName);
        var vr = new VirtualRegister(loopVar.Type);
        if (incType != PyType.Unknown)
        {
            var boxedIncReg = new VirtualRegister(incType);
            Emit(new Box(boxedIncReg, incReg, incType));
            Emit(new Radd(vr, loopReg, boxedIncReg));
        }
        else
        {
            Emit(new Radd(vr, loopReg, incReg));
        }
        Emit(new Store(loopVar, vr, loopVar.Type));
        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(testBlock);
        var res = new VirtualRegister(PyType.Boolean);
        Emit(new Cmp(Comparison.Lt, res, incReg, new ImmOperand<int>(0)));
        Emit(new Brif(res, decBlock, incBlock));
        CloseCurrentBlock();

        //TODO: Get next item addr, check if its 0? if not, nextloop?
        SetCurrentBlock(incBlock);
        var res2 = new VirtualRegister(PyType.Boolean);
        var loopReg2 = Load(loopVarName);
        if (endType != PyType.Unknown)
        {
            var boxedEndReg = new VirtualRegister(endType);
            Emit(new Box(boxedEndReg, endReg, endType));
            Emit(new Rcmp(Comparison.Lt, res2, loopReg2, boxedEndReg));
        }
        else
        {
            Emit(new Rcmp(Comparison.Lt, res2, loopReg2, endReg));
        }
        Emit(new Brif(res2, bodyBlock, endBlock));
        CloseCurrentBlock();

        SetCurrentBlock(decBlock);
        var res3 = new VirtualRegister(PyType.Boolean);
        var loopReg3 = Load(loopVarName);
        if (endType != PyType.Unknown)
        {
            var boxedEndReg = new VirtualRegister(endType);
            Emit(new Box(boxedEndReg, endReg, endType));
            Emit(new Rcmp(Comparison.Lt, res3, loopReg3, boxedEndReg));
        }
        else
        {
            Emit(new Rcmp(Comparison.Lt, res3, loopReg3, endReg));
        }
        Emit(new Brif(res3, bodyBlock, endBlock));
        CloseCurrentBlock();

        SetCurrentBlock(endBlock);
    }
    
    //TODO: List arguments
    public void BuildForLoop(For forNode)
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

    public void BuildIf(If node)
    {
        var hasOrElse = node.OrElse.Count != 0;
        var prevBlock = _currentBlock;
        var bodyBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel(),
        };
        var endBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };

        var testType = node.Test.GetNodeType(Scope);
        var testReg = LoadNode(node.Test);

        if (testType == PyType.Unknown)
        {
            var reg = new VirtualRegister(testType);
            Emit(new Cast(reg, PyType.Boolean, testReg));
            testReg = reg;
        }

        SetCurrentBlock(bodyBlock);
        Build(node.Body);
        if (!_currentBlock.IsClosed)
        {
            Emit(new Br(endBlock));
            CloseCurrentBlock();
        }

        if (hasOrElse)
        {
            var elseBlock = new BasicBlock()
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
    public IRegister BuildCompare(Compare compare, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.Boolean);

        var leftType = compare.Left.GetNodeType(Scope);
        //TODO: Multiple compare operators?
        var rightType = compare.Comparators[0].GetNodeType(Scope);
        var isUnknown = leftType == PyType.Unknown || rightType == PyType.Unknown;
        var boxLeft = isUnknown && leftType != PyType.Unknown;
        var boxRight = isUnknown && rightType != PyType.Unknown;

        var leftReg = LoadNode(compare.Left, null, boxLeft);
        var rightReg = LoadNode(compare.Comparators[0], null, boxRight);

        if (rightType == PyType.Float && leftType == PyType.Int)
        {
            leftReg = Convert(leftReg, PyType.Int, PyType.Float);
            leftType = PyType.Float;
        }

        if (leftType == PyType.Float && rightType == PyType.Int)
        {
            rightReg = Convert(rightReg, PyType.Int, PyType.Float);
            rightType = PyType.Float;
        }

        var isFloat = leftType == PyType.Float || rightType == PyType.Float;
        var cond = compare.Operators[0].ToComparison();

        if (isUnknown)
        {
            Emit(new Rcmp(cond, result, leftReg, rightReg));
        }
        else if (isFloat)
        {
            Emit(new Fcmp(cond, result, leftReg, rightReg));
        }
        else
        {
            Emit(new Cmp(cond, result, leftReg, rightReg));
        }

        return result;
    }
    
    public IRegister BuildCall(PythonAst.Call callNode, IRegister? result = null)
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
                        BuildPrint(node);
                    }
                    break;
                }
                default:
                {
                    var args = new List<IRegister>();
                    var argTypes = new List<PyType>();
                    for (var i = 0; i < callNode.Args.Count; i++)
                    {
                        var argNode = callNode.Args[i];
                        var reg = LoadNode(argNode);
                        args.Add(reg);
                        var type = argNode.GetNodeType(Scope);
                        argTypes.Add(type);
                    }

                    if (result == null)
                    {
                        Emit(new Call(new Label(name.Id), args, argTypes));
                    }
                    else
                    {
                        Emit(new Call(new Label(name.Id), result, PyType.Int, args, argTypes));
                    }
                    return result;
                }
            }
        }
        else
        {
            throw new NotImplementedException();
        }
        return null;
    }
    
    public void BuildPrint(Node node)
    {
        var type = node.GetNodeType(Scope);
        
        if (type != PyType.Unknown)
        {
            var argReg = LoadNode(node);
            var label = AssemblyEmitter.GetPrintLabelForType(type);
            Emit(new Call(label, [argReg], [type]));
        }
        else if(node is Subscript subscript)
        {
            //TODO: Should store whole context in runtime too. Then have a print call, add variable name as argument, get type and print in runtime?
            
            // var name = subscript.Value.GetName();
            //
            // //TODO: Valszeg kell majd egy LoadNodeType, ami ezt csinálja minden node-ra
            // LoadNode(subscript.Slice, Registers.GetArgRegister(1));
            // Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
            // // Emit(IrOp.Call, AssemblyEmitter.GetListItemTypeLabel);
            //
            // //TODO:
            // // Emit(IrOp.Push, Registers.RAX);
            //
            // LoadNode(node, vreg);
            //
            // //TODO:
            // // Emit(IrOp.Pop, Registers.GetArgRegister(1));
            // Emit(IrOp.Call, ExternLabels.PrintUnknown);
        }
        else
        {
            var reg = LoadNode(node);
            Emit(new Call(ExternLabels.PrintPyObject, [reg], [type]));
            // Emit(new Call(AssemblyEmitter.PrintUnknownLabel));
            // throw new NotImplementedException();
        }
    }

    public IRegister LoadNode(Node node, IRegister? destination = null, bool boxValue = false)
    {
        var nodeType = node.GetNodeType(Scope);
        var resultType = boxValue ? PyType.Unknown : nodeType;
        destination ??= new VirtualRegister(resultType);
        var loadReg = boxValue ? new VirtualRegister(nodeType) : destination;

        if (node.TryGetIntValue(out var intVal))
        {
            Emit(new Load(loadReg, intVal));
        }
        else if (node.TryGetFloatValue(out var floatVal))
        {
            Emit(new Load(loadReg, floatVal));
        }
        else if (node.TryGetBoolValue(out var boolVal))
        {
            Emit(new Load(loadReg, boolVal));
        }
        else if(node.TryGetStringValue(out var str))
        {
            Emit(new Load(loadReg, str));
        }
        else
        {
            switch (node)
            {
                case Name name:
                    var variable = Scope.GetVariable(name.Id);
                    Emit(new Load(loadReg, variable, variable.Type));
                    break;
                case AugAssign augAssign:
                    loadReg = LoadBinOp(augAssign.Operation, augAssign.Target, augAssign.Value, nodeType, loadReg);
                    break;
                case BinOp binOp:
                    loadReg = LoadBinOp(binOp.Operator, binOp.Left, binOp.Right, nodeType, loadReg);
                    break;
                case UnaryOp unaryOp:
                    loadReg = LoadUnaryOp(unaryOp, loadReg);
                    break;
                case BoolOp boolOp:
                    loadReg = LoadBoolOp(boolOp, loadReg);
                    break;
                case Compare compare:
                    loadReg = BuildCompare(compare, loadReg);
                    break;
                case PythonAst.Call call:
                    BuildCall(call, loadReg);
                    break;
                case List list:
                    throw new NotImplementedException();
                    //TODO: Load list pointer?? What
                    break;
                case Subscript subscript:
                    LoadSubscript(subscript, loadReg);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        if (boxValue)
        {
            Emit(new Box(destination, loadReg, nodeType));
        }

        return destination;
    }

    private void LoadSubscript(Subscript subscript, IOperand register)
    {
        //TODO:
        // var name = subscript.Value.GetName();
        // var list = Scope.GetVariable(name);
        // Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
        // LoadNode(subscript.Slice, Registers.GetArgRegister(1));

        // if (subscript.Slice.TryGetIntValue(out var index))
        // {
        //     var itemType = list.ItemTypes[index];
        //     if (itemType == PyType.Int)
        //     {
        //         // Emit(IrOp.Call, [AssemblyEmitter.GetListItem_int_Label]);
        //         // Emit(IrOp.Move, [register, Registers.RAX]);
        //     }
        //     else if (itemType == PyType.Float)
        //     {
        //         // Emit(IrOp.Call, [AssemblyEmitter.GetListItem_float_Label]);
        //         // Emit(IrOp.Move, [register, Registers.Xmm0]);
        //     }
        //     else if(itemType == PyType.Boolean)
        //     {
        //         // Emit(IrOp.Call, [AssemblyEmitter.GetListItem_bool_Label]);
        //         // Emit(IrOp.Move, [register, Registers.RAX]);
        //     }
        //     else if (itemType == PyType.Unknown)
        //     {
        //         //TODO: GetListItemType?
        //         // Void pointerezni kéne?
        //         // A void pointer legalább fix regular registerbe fér, nem kell aggódni itt
        //         // Ez a register itt nagyon nem az igazi. DE MER ABBA VAN A CÍM. UNKNOWN TYPE == POINTER.
        //         // CSAK VISSZAADJUK A POINTERT ÍGY SZÉPEN, DEREF RUNTIMEON BELÜL
        //         // Emit(IrOp.Call, [AssemblyEmitter.GetListItem_unknown_Label]);
        //         // Emit(IrOp.Move, [register, Registers.RAX]);
        //     }
        //     else
        //     {
        //         throw new NotImplementedException();
        //     }
        // }
        // else
        // {
        //     throw new NotImplementedException();
        // }
        // Emit(Operation.Call, [Generator.GetListItemLabel]);
        
    }

    //TODO: Implement short-circuiting!!!!
    private IRegister LoadBoolOp(BoolOp boolOp, IRegister? result = null)
    {
        // In the context of Boolean operations, and also when expressions are used by control flow statements,
        // the following values are interpreted as false: False, None, numeric zero of all types, and empty strings
        // and containers (including strings, tuples, lists, dictionaries, sets and frozensets).
        // All other values are interpreted as true.

        //TODO: Note that neither and nor or restrict the value and type they return to False and True,
        // but rather return the last evaluated argument.
        var resultType = boolOp.GetNodeType(Scope);
        var isUnknown = resultType == PyType.Unknown;

        if (result == null) result = new VirtualRegister(resultType);

        var reg1 = LoadNode(boolOp.Values[0]);
        for (var i = 1; i < boolOp.Values.Count; i++)
        {
            // https://docs.python.org/3.13/reference/expressions.html#boolean-operations
            // return type
            // var reg2 = new VirtualRegister();
            var reg2 = LoadNode(boolOp.Values[i]);
            switch (boolOp.Operator)
            {
                case BooleanOperators.And:
                    if (isUnknown)
                    {
                        Emit(new Rand(result, reg1, reg2));
                    }
                    else
                    {
                        Emit(new And(result, reg1, reg2));
                    }
                    break;
                case BooleanOperators.Or:
                    if (isUnknown)
                    {
                        Emit(new Ror(result, reg1, reg2));
                    }
                    else
                    {
                        Emit(new Or(result, reg1, reg2));
                    }
                    break;
            }
        }

        return result;
    }

    private IRegister LoadUnaryOp(UnaryOp unaryOp, IRegister? result = null)
    {
        var type = unaryOp.Operand.GetNodeType(Scope);

        if (result == null) result = new VirtualRegister(type);

        var value = LoadNode(unaryOp.Operand);
        
        switch (unaryOp.Operator)
        {
            // -
            case UnaryOperators.USub:
            {
                if (type == PyType.Unknown)
                {
                    Emit(new RNeg(result, value));
                }
                else if (type == PyType.Float)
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
                if (type == PyType.Unknown)
                {
                    Emit(new RNot(result, value));
                }
                else
                {
                    Emit(new Not(result, value));
                }
                break;
            }
            // ~
            case UnaryOperators.Invert:
                if (type == PyType.Unknown)
                {
                    Emit(new RInvert(result, value));
                }
                else
                {
                    Emit(new Invert(result, value));
                }
                break;
            default:
                throw new NotImplementedException();
        }

        return result;
    }

    public IRegister Convert(IRegister value, PyType fromType, PyType toType, IRegister? result = null)
    {
        if (result == null)
        {
            result = new VirtualRegister(toType);
        }

        Emit(new Convert(result, toType, value, fromType));
        return result;
    }

    public IRegister LoadBinOp(BinaryOperator binOp, Node leftNode, Node rightNode, PyType resultType, IRegister? result = null)
    {
        var isUnknown = resultType == PyType.Unknown;
        var isFloat = resultType == PyType.Float;

        var leftType = leftNode.GetNodeType(Scope);
        var rightType = rightNode.GetNodeType(Scope);
        var boxLeft = isUnknown && leftType != PyType.Unknown;
        var boxRight = isUnknown && rightType != PyType.Unknown;

        var isDiv = binOp is BinaryOperators.Div;

        if (result == null) result = new VirtualRegister(resultType);

        var leftReg = LoadNode(leftNode, null, boxLeft);
        // For division, we convert any int values to floats
        if ((!boxLeft && isDiv && leftType == PyType.Int) || (rightType == PyType.Float && leftType == PyType.Int))
        {
            leftReg = Convert(leftReg, PyType.Int, PyType.Float);
            leftType = PyType.Float;
        }

        var rightReg = LoadNode(rightNode, null, boxRight);
        if ((!boxRight && isDiv && rightType == PyType.Int) || (leftType == PyType.Float && rightType == PyType.Int))
        {
            rightReg = Convert(rightReg, PyType.Int, PyType.Float);
            rightType = PyType.Float;
        }

        switch (binOp)
        {
            case BinaryOperators.Add:
                if (isUnknown)
                {
                    Emit(new Radd(result, leftReg, rightReg));
                }
                else if (isFloat)
                {
                    Emit(new Fadd(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Add(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.Sub:
                if (isUnknown)
                {
                    Emit(new Rsub(result, leftReg, rightReg));
                }
                else if (isFloat)
                {
                    Emit(new Fsub(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Sub(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.Mult:
                if (isUnknown)
                {
                    Emit(new Rmult(result, leftReg, rightReg));
                }
                else if (isFloat)
                {
                    Emit(new Fmult(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Mult(result, leftReg, rightReg));
                }
                break;

            case BinaryOperators.Div:
                if (isUnknown)
                {
                    Emit(new Rdiv(result, leftReg, rightReg));
                }
                else
                {
                    //TODO: Is div ALWAYS going to be an fdiv? Division of integers results in a float...
                    Emit(new Fdiv(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.FloorDiv:
                if (isUnknown)
                {
                    Emit(new FloorDiv(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Div(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.Mod:
                if (isUnknown)
                {
                    Emit(new Rmod(result, leftReg, rightReg));
                }
                else if (isFloat)
                {
                    Emit(new Fmod(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Mod(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.Pow:
                Emit(new Pow(result, leftReg, rightReg));
                break;
            case BinaryOperators.MatMult:
                throw new NotImplementedException();
                break;
            case BinaryOperators.BitAnd:
                if (isUnknown)
                {
                    Emit(new RBitAnd(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new BitAnd(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.BitOr:
                if (isUnknown)
                {
                    Emit(new RBitOr(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new BitOr(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.BitXor:
                if (isUnknown)
                {
                    Emit(new RBitXor(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new BitXor(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.LShift:
                if (isUnknown)
                {
                    Emit(new RLshift(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Lshift(result, leftReg, rightReg));
                }
                break;
            case BinaryOperators.RShift:
                if (isUnknown)
                {
                    Emit(new RRshift(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Rshift(result, leftReg, rightReg));
                }
                break;
            default:
                throw new NotImplementedException();
        }

        return result;
    }
    
    public VirtualRegister Load(string name)
    {
        var variable = Scope.GetVariable(name);
        var register = new VirtualRegister(variable.Type);
        Emit(new Load(register, variable, variable.Type));
        return register;
    }
    
    public Variable Store(Node node, string name)
    {
        var type = node.GetNodeType(Scope);
        var variable = Scope.SetVariable(name, type);
        
        if (node.TryComputeValue(out var value, out _))
        {
            Emit(new Store(variable, value, type));
        }
        else if(node.TryGetNameValue(out var sourceName))
        {
            var sourceVar = Scope.GetVariable(sourceName);
            var reg = new VirtualRegister(type);
            Emit(new Load(reg, sourceVar, sourceVar.Type));
            Emit(new Store(variable, reg, sourceVar.Type));
            //TODO: Handle if type changes
        }
        else if (node is List listNode)
        {
            //TODO:
            // Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
            // // Emit(IrOp.Call, [AssemblyEmitter.CreateListLabel]);
            //
            // foreach (var itemNode in listNode.Elements)
            // {
            //     var itemType = itemNode.GetNodeType(Scope);
            //     // variable.ItemTypes.Add(itemType);
            //
            //     if (itemType == PyType.Int)
            //     {
            //         LoadNode(itemNode, Registers.GetArgRegister(1));
            //         Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
            //         // Emit(IrOp.Call, [AssemblyEmitter.AppendListItem_int_Label]);
            //     }
            //     else if (itemType == PyType.Float)
            //     {
            //         LoadNode(itemNode, Registers.GetArgRegister(0, true));
            //         Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
            //         // Emit(IrOp.Call, [AssemblyEmitter.AppendListItem_float_Label]);
            //     }
            //     else if (itemType == PyType.Boolean)
            //     {
            //         LoadNode(itemNode, Registers.GetArgRegister(1));
            //         Emit(new Load(Registers.GetArgRegister(0), new ImmOperand<string>(name), PyType.String));
            //         // Emit(IrOp.Call, [AssemblyEmitter.AppendListItem_bool_Label]);
            //     }
            //     else
            //     {
            //         throw new NotImplementedException();
            //     }
            // }
        }
        else
        {
            var dest = LoadNode(node);
            Emit(new Store(variable, dest, type));
        }

        return variable;
    }

    public void PrintBlocks()
    {
        foreach (var block in _cfg.LayoutBlocks())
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
}