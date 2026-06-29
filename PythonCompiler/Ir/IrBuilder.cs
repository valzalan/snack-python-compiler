using PythonCompiler.Assembly;
using PythonCompiler.Ast;
using Attribute = PythonCompiler.Ast.Attribute;
using Tuple = PythonCompiler.Ast.Tuple;

namespace PythonCompiler.Ir;

/// <summary>
/// Generates a list of IR instructions from a list of AST nodes.
/// </summary>

public class IrBuilder
{
    public IrBuilder()
    {
        Context = new IrContext();

        var entryBlock = new BasicBlock();
        _exitBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        _cfg = new IrControlFlowGraph(entryBlock, _exitBlock);
        SetCurrentBlock(entryBlock);
    }

    private void BuildNodes(List<Node> nodes)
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
                BuildAssign(assign);
                break;
            case AugAssign augAssign:
                BuildAugAssign(augAssign);
                break;
            case If ifNode:
                BuildIf(ifNode);
                break;
            case For forNode:
                BuildFor(forNode);
                break;
            case While whileNode:
                BuildWhile(whileNode);
                break;
            case Break:
                BuildBreak();
                break;
            case Continue:
                BuildContinue();
                break;
            case Ast.Call call:
                BuildCall(call);
                break;
            case Return ret:
                BuildReturn(ret);
                break;
            case FunctionDef funcDef:
                BuildFunctionDef(funcDef);
                break;
            case ClassDef classDef:
                BuildClassDef(classDef);
                break;
            case Global:
            case Nonlocal:
            case Constant:
                // Ignored
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public void Build(Module module)
    {
        //TODO: TEMP
        Name = "_main";

        Scope = module.Scope;
        BuildNodes(module.Body);
    }

    public void Build(Function function)
    {
        //TODO: TEMP
        Name = function.MangledName;
        Scope = function.Scope;
        
        _returnVar = Scope.CreateNewLocal("__ret");
        _env = Scope.CreateNewLocal("__env");
        
        Emit(new Store(_env.Name, Registers.RDI));
        
        for (var i = 1; i <= function.Arguments.Count; i++)
        {
            var arg = function.Arguments[i - 1];
            var symbol = Scope.GetSymbol(arg.Name);
            //TODO: Spilled args
            var argReg = Registers.GetArgRegister(i, AsmType.Pointer);
            Emit(new Store(symbol.Name, argReg));
        }
        
        var envReg = new VirtualRegister();
        Emit(new Load(envReg, _env, _env.Type));
        for (var i = 0; i < Scope.FreeVars.Count; i++)
        {
            var symbol = Scope.FreeVars[i];
            var cellReg = new VirtualRegister();
            Emit(new Load(cellReg, new MemoryAddress(envReg, 8, i * 8), PyType.Unknown));
            Emit(new Store(symbol.Name, cellReg));
        }
        
        foreach (var symbol in Scope.CellVars)
        {
            var cellReg = new VirtualRegister();
            if (function.Arguments.Any(arg => arg.Name.Equals(symbol.Name)))
            {
                // Captured param
                var valReg = new VirtualRegister();
                Emit(new Load(valReg, symbol, symbol.Type));
                Emit(new Call(RuntimeFunctions.CreateCell, [valReg], cellReg));
            }
            else
            {
                Emit(new Call(RuntimeFunctions.CreateCell, [], cellReg));
            }
            Emit(new Store(symbol.Name, cellReg));
        }

        BuildNodes(function.Body);
    }

    //TODO: TEMP for printing ir.
    public string Name;

    public IrContext Context;
    public Scope Scope;

    private Symbol _env;
    private Symbol _returnVar;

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

    public void BuildFunctionDef(FunctionDef funcDef)
    {
        var func = Scope.Functions[funcDef.Id];

        var funcReg = new VirtualRegister();
        Emit(new Address(funcReg, new Label(func.MangledName, true)));

        var varargs = new List<IRegister>();
        foreach (var free in func.Scope.FreeVars)
        {
            var cellReg = new VirtualRegister();
            Emit(new Load(cellReg, free, free.Type));
            varargs.Add(cellReg);
        }

        var resultReg = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateFunction, [funcReg], varargs, resultReg));
        
        //TODO: This operation could be generalized, see later?
        var symbol = Scope.GetSymbol(funcDef.Name);
        if (symbol.IsGlobal)
        {
            Emit(new StoreGlobal(symbol.Name, resultReg));
        }
        else
        {
            Emit(new Store(symbol.Name, resultReg));
        }
    }

    public void BuildClassDef(ClassDef classDef)
    {
        var cls = Scope.Classes[classDef.Id];
        var classVar = Scope.GetSymbol(classDef.Name);

        var nameReg = new VirtualRegister(PyType.String);
        Emit(new Load(nameReg, classDef.Name));

        var args = new List<IRegister>{nameReg};
        foreach (var baseName in classDef.Bases)
        {
            args.Add(LoadVariable(baseName.Id));
        }

        var clsReg = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateClass, args, clsReg));

        if (classVar.IsGlobal)
        {
            Emit(new StoreGlobal(classVar.Name, clsReg));
        }
        else
        {
            Emit(new Store(classVar.Name, clsReg));
        }

        foreach (var node in classDef.Body)
        {
            switch (node)
            {
                case FunctionDef funcDef:
                {
                    var methodName = cls.MethodNames[funcDef.Name];
                    var method = cls.Methods[funcDef.Id];
                    
                    var attr = new VirtualRegister();
                    Emit(new Box(attr, funcDef.Name));

                    var funcReg = new VirtualRegister();
                    Emit(new Address(funcReg, new Label(methodName, true)));
                    
                    var varargs = new List<IRegister>();
                    foreach (var free in method.Scope.FreeVars)
                    {
                        var cellReg = new VirtualRegister();
                        Emit(new Load(cellReg, free, free.Type));
                        varargs.Add(cellReg);
                    }
                    
                    var value = new VirtualRegister();
                    Emit(new Call(RuntimeFunctions.CreateFunction, [funcReg], varargs, value));
                    Emit(new Call(RuntimeFunctions.SetAttribute, [clsReg, attr, value]));
                    break;
                }
                case Assign assign:
                {
                    var attrName = assign.Targets[0] as Name;
                    var attr = new VirtualRegister(PyType.String);
                    Emit(new Box(attr, attrName.Id));
                    var value = LoadNode(assign.Value, null, true);
                    Emit(new Call(RuntimeFunctions.SetAttribute, [clsReg, attr, value]));
                    break;
                }
                case Pass:
                    // Do nothing
                    break;
                default:
                    throw new NotImplementedException();
            }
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
            var value = LoadNode(ret.Value, null, true);
            Emit(new Store(_returnVar.Name, value, PyType.Unknown));
        }

        Emit(new Br(_exitBlock));
        CloseCurrentBlock();
    }

    public void BuildWhile(While whileNode)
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
        BuildNodes(whileNode.Body);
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
    public void BuildAssign(Assign node)
    {
        switch (node.Targets[0])
        {
            case Name name:
                Store(node.Value, name.Id);
                break;
            case Tuple tuple:
            {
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
            }
            case Subscript subscript:
            {
                var container = LoadVariable(subscript.Value.GetName());
                var index = LoadNode(subscript.Slice, null, true);
                var item = LoadNode(node.Value, null, true);
                Emit(new Call(RuntimeFunctions.SetItem, [container, index, item]));
                break;
            }
            case Attribute attribute:
            {
                var target = LoadVariable(attribute.Value.GetName());
                var attrName = LoadNode(attribute.Attr, null, true);
                var value = LoadNode(node.Value, null, true);
                Emit(new Call(RuntimeFunctions.SetAttribute, [target, attrName, value]));
                break;
            }
            default:
                throw new NotImplementedException();
        }
    }
    
    public void BuildAugAssign(AugAssign node)
    {
        var type = node.GetNodeType(Scope);
        var reg = LoadBinOp(node.Operation, node.Target, node.Value, type);

        switch (node.Target)
        {
            case Attribute attribute:
            {
                var target = LoadVariable(attribute.Value.GetName());
                var attrName = LoadNode(attribute.Attr, null, true);
                Emit(new Call(RuntimeFunctions.SetAttribute, [target, attrName, reg]));
                break;
            }
            case Subscript subscript:
            {
                var container = LoadVariable(subscript.Value.GetName());
                var index = LoadNode(subscript.Slice, null, true);
                Emit(new Call(RuntimeFunctions.SetItem, [container, index, reg]));
                break;
            }
            default:
            {
                var name = node.Target.GetName();
                var symbol = Scope.GetSymbol(name);
                if (symbol.IsGlobal)
                {
                    Emit(new StoreGlobal(name, reg));
                }
                else
                {
                    Emit(new Store(name, reg, type));
                }
                break;
            }
        }
    }

    public void BuildFor(For forNode)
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

        var name = (forNode.Target as Name).Id;
        var loopVar = Scope.GetSymbol(name);

        var iterable = LoadNode(forNode.Iter);
        var iterator = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.IteratorCreate, [iterable], iterator));

        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        BuildNodes(forNode.Body);
        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(testBlock);
        var item = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.IteratorNext, [iterator], item));
        if (loopVar.IsGlobal)
        {
            Emit(new StoreGlobal(loopVar.Name, item));
        }
        else
        {
            Emit(new Store(loopVar.Name, item, PyType.Unknown));
        }
        Emit(new Brif(item, bodyBlock, endBLock));
        CloseCurrentBlock();

        SetCurrentBlock(endBLock);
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
        BuildNodes(node.Body);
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
            BuildNodes(node.OrElse);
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

    private List<IRegister> LoadNodes(List<Node> nodes, bool boxValues)
    {
        var result = new List<IRegister>();
        foreach (var node in nodes)
        {
            var reg = LoadNode(node, null, boxValues);
            result.Add(reg);
        }
        return result;
    }

    public IRegister BuildCall(Ast.Call callNode, IRegister? result = null)
    {
        result ??= new VirtualRegister();

        if (callNode.Func is Name name)
        {
            //TODO: This case might be the same as the generic fallback "else" case below? Check it later.
            var args = LoadNodes(callNode.Args, true);

            if (Scope.HasSymbol(name.Id))
            {
                var callable = LoadVariable(name.Id);
                var callArgs = new List<IRegister> {callable};
                callArgs.AddRange(LoadNodes(callNode.Args, true));
                //TODO: We can make the callable explicit arg here?
                Emit(new Call(RuntimeFunctions.Call, [], callArgs, result));
            }
            else if (RuntimeFunctions.Builtins.TryGetValue(name.Id, out var builtin))
            {
                var fixedArgs = args.Take(builtin.ArgCount).ToList();
                var varargs   = args.Skip(builtin.ArgCount).ToList();
                Emit(new Call(builtin, fixedArgs, varargs, result));
            }
            else
            {
                //TODO: Emit NameError call
                throw new Exception("Unknown function call.");
                // Emit(new Call(name.Id, args, result));
            }
        }
        // Method call
        else if (callNode.Func is Attribute attr)
        {
            //TODO: Need to distinguish between user defined and builtin calls here as well.

            var instance = LoadNode(attr.Value);
            var attrName = LoadNode(attr.Attr, null, true);
            var method = new VirtualRegister();
            Emit(new Call(RuntimeFunctions.GetAttribute, [instance, attrName], method));
            
            var callArgs = new List<IRegister> {method, instance};
            callArgs.AddRange(LoadNodes(callNode.Args, true));
            //TODO: Add CallMethod instead with method and instance explicit positional?
            Emit(new Call(RuntimeFunctions.Call, [], callArgs, result));
        }
        else
        {
            var callable = LoadNode(callNode.Func);
            var callArgs = new List<IRegister> {callable};
            callArgs.AddRange(LoadNodes(callNode.Args, true));
            Emit(new Call(RuntimeFunctions.Call, [], callArgs, result));
        }

        return result;
    }

    public IRegister LoadNode(Node node, IRegister? destination = null, bool boxValue = false)
    {
        var nodeType = node.GetNodeType(Scope);

        // Skip boxing already boxed values
        if (nodeType == PyType.Unknown) boxValue = false;

        var resultType = boxValue ? PyType.Unknown : nodeType;
        destination ??= new VirtualRegister(resultType);

        var loadReg = destination;

        if (node.TryGetIntValue(out var intVal))
        {
            Emit(boxValue ? new Box(loadReg, intVal) : new Load(loadReg, intVal));
        }
        else if (node.TryGetFloatValue(out var floatVal))
        {
            Emit(boxValue ? new Box(loadReg, floatVal) : new Load(loadReg, floatVal));
        }
        else if (node.TryGetBoolValue(out var boolVal))
        {
            Emit(boxValue ? new Box(loadReg, boolVal) : new Load(loadReg, boolVal));
        }
        else if(node.TryGetStringValue(out var str))
        {
            Emit(boxValue ? new Box(loadReg, str) : new Load(loadReg, str));
        }
        else
        {
            switch (node)
            {
                case Name name:
                    //TODO: Names are not always variables!! They can be functions for example!
                    loadReg = LoadVariable(name.Id, loadReg);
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
                case List list:
                    loadReg = LoadList(list, loadReg);
                    break;
                case Tuple tuple:
                    loadReg = LoadTuple(tuple, loadReg);
                    break;
                case Dict dict:
                    loadReg = LoadDict(dict, loadReg);
                    break;
                case Set set:
                    loadReg = LoadSet(set, loadReg);
                    break;
                case Subscript subscript:
                    loadReg = LoadSubscript(subscript, loadReg);
                    break;
                case Ast.Call call:
                    loadReg = BuildCall(call, loadReg);
                    break;
                case Attribute attr:
                    loadReg = LoadAttribute(attr);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        return loadReg;
    }

    private IRegister LoadAttribute(Attribute attribute, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        var target = LoadNode(attribute.Value);
        var attrName = LoadNode(attribute.Attr, null, true);
        Emit(new Call(RuntimeFunctions.GetAttribute, [target, attrName], result));
        return result;
    }

    private IRegister LoadList(List listNode, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.List);

        var argRegs = new List<IRegister>();

        for (var i = 0; i < listNode.Elements.Count; i++)
        {
            var itemNode = listNode.Elements[i];
            var reg = LoadNode(itemNode, null, true);
            argRegs.Add(reg);
        }

        Emit(new Call(RuntimeFunctions.CreateList, [], argRegs, result));

        return result;
    }

    private IRegister LoadTuple(Tuple tupleNode, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.Tuple);

        var argRegs = new List<IRegister>();

        for (var i = 0; i < tupleNode.Elements.Count; i++)
        {
            var itemNode = tupleNode.Elements[i];
            var reg = LoadNode(itemNode, null, true);
            argRegs.Add(reg);
        }

        Emit(new Call(RuntimeFunctions.CreateTuple, [], argRegs, result));

        return result;
    }

    private IRegister LoadDict(Dict dictNode, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.Dict);

        var argRegs = new List<IRegister>();

        for (var i = 0; i < dictNode.Keys.Count; i++)
        {
            var keyNode = dictNode.Keys[i];
            var keyReg = LoadNode(keyNode, null, true);
            argRegs.Add(keyReg);
            var valueNode = dictNode.Values[i];
            var valueReg = LoadNode(valueNode, null, true);
            argRegs.Add(valueReg);
        }

        Emit(new Call(RuntimeFunctions.CreateDict, [], argRegs, result));

        return result;
    }

    private IRegister LoadSet(Set setNode, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.Set);

        var argRegs = new List<IRegister>();

        for (var i = 0; i < setNode.Elements.Count; i++)
        {
            var node = setNode.Elements[i];
            var reg = LoadNode(node, null, true);
            argRegs.Add(reg);
        }

        Emit(new Call(RuntimeFunctions.CreateSet, [], argRegs, result));

        return result;
    }

    private IRegister LoadSubscript(Subscript subscript, IRegister? result = null)
    {
        result ??= new VirtualRegister();

        var target = LoadNode(subscript.Value, null, true);
        var index = LoadNode(subscript.Slice, null, true);
        Emit(new Call(RuntimeFunctions.GetItem, [target, index], result));

        return result;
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

        result ??= new VirtualRegister(type);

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
        result ??= new VirtualRegister(toType);
        Emit(new Convert(result, toType, value, fromType));
        return result;
    }

    public IRegister LoadBinOp(BinaryOperator binOp, Node leftNode, Node rightNode, PyType resultType, IRegister? result = null)
    {
        result ??= new VirtualRegister(resultType);

        var isUnknown = resultType == PyType.Unknown;
        var isFloat = resultType == PyType.Float;

        var leftType = leftNode.GetNodeType(Scope);
        var rightType = rightNode.GetNodeType(Scope);
        var boxLeft = isUnknown && leftType != PyType.Unknown;
        var boxRight = isUnknown && rightType != PyType.Unknown;

        var isDiv = binOp is BinaryOperators.Div;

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
    
    public IRegister LoadVariable(string name, IRegister? result = null)
    {
        if (!Scope.TryGetSymbol(name, out var symbol))
        {
            //TODO: Emit error handler call
            throw new Exception("NameError!!");
        }

        result ??= new VirtualRegister();
        if (symbol.IsGlobal)
        {
            Emit(new LoadGlobal(result, name));
        }
        else if (symbol.IsCaptured)
        {
            Emit(new LoadCell(result, symbol.Name));
        }
        else
        {
            Emit(new Load(result, symbol, symbol.Type));
        }
        return result;
    }
    
    public Symbol Store(Node node, string name)
    {
        var symbol = Scope.GetSymbol(name);
        symbol.IsDefined = true;

        if (node.TryComputeValue(out var value, out var type))
        {
            if (symbol.IsGlobal)
            {
                var reg = new VirtualRegister();
                Emit(new Box(reg, value, type));
                Emit(new StoreGlobal(symbol.Name, reg));
            }
            else if (symbol.IsCaptured)
            {
                var reg = new VirtualRegister();
                Emit(new Box(reg, value, type));
                Emit(new StoreCell(symbol.Name, reg));
            }
            else
            {
                Emit(new Store(symbol.Name, value, type));
            }
        }
        else if(node.TryGetNameValue(out var sourceName))
        {
            var source = LoadVariable(sourceName);
            if (symbol.IsGlobal)
            {
                Emit(new StoreGlobal(symbol.Name, source));
            }
            else
            {
                Emit(new Store(symbol.Name, source));
            }
        }
        else
        {
            var dest = LoadNode(node);
            if (symbol.IsGlobal)
            {
                Emit(new StoreGlobal(symbol.Name, dest));
            }
            else
            {
                Emit(new Store(symbol.Name, dest, type));
            }
        }

        return symbol;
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

    public void Print()
    {
        Console.WriteLine($"define {Name} {{");
        // Cfg.Entry.PrintInstructions();
        foreach (var block in _cfg.LayoutBlocks())
        {
            // if (block.Id == Cfg.Entry.Id) continue;
            // Console.WriteLine();
            // Console.WriteLine($"{block.Id}:");
            // block.PrintShortInfo();
            block.PrintDebugHeader();
            block.PrintInstructions();
        }
        Console.WriteLine("}");
        Console.WriteLine();
    }
}