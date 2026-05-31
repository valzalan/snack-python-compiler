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
        Initialize();
    }

    public void Build(Module module)
    {
        //TODO: TEMP
        Name = "_main";

        Scope = module.Scope;
        foreach (var node in module.Body)
        {
            Build(node);
        }
    }

    public void Build(Function function)
    {
        //TODO: TEMP
        Name = function.Name;

        Scope = function.Scope;
        _returnVar = Scope.CreateNewLocal("__ret");

        //TODO: THIS IS FINE!
        for(var i = 0; i < function.Arguments.Count; i++)
        {
            var arg = function.Arguments[i];
            var binding = Scope.CreateNewLocal(arg.Name, arg.Type);
            //TODO: THIS IS NOT FINE?
            var argReg = Registers.GetArgRegister(i, arg.Type.ToAsmType());
            Emit(new Store(binding.Name, argReg, arg.Type));
        }

        foreach (var node in function.Body)
        {
            Build(node);
        }

        // NestedFunctions = _irBuilder.NestedFunctions;
        // ClassFunctions = _irBuilder.ClassFunctions;
    }

    //TODO: TEMP for printing ir.
    public string Name;

    private void Initialize()
    {
        var entryBlock = new BasicBlock();
        _exitBlock = new BasicBlock()
        {
            Label = Context.GetNewLocalLabel()
        };
        _cfg = new IrControlFlowGraph(entryBlock, _exitBlock);
        SetCurrentBlock(entryBlock);
    }

    // public IrBuilder(Scope? enclosingScope = null)
    // {
    //     Context = new IrContext();
    //     Scope = new Scope(enclosingScope);
    //
    //     var entryBlock = new BasicBlock();
    //     _returnVar = Scope.CreateNewLocal("__ret", PyType.Int);
    //     _exitBlock = new BasicBlock()
    //     {
    //         Label = Context.GetNewLocalLabel()
    //     };
    //     _cfg = new IrControlFlowGraph(entryBlock, _exitBlock);
    //     SetCurrentBlock(entryBlock);
    // }

    public IrContext Context;
    public Scope Scope;

    public List<Function> NestedFunctions = [];

    private NameBinding _returnVar;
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

    //TODO: Rename to BuildStatement?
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
            case Global global:
                BuildGlobal(global);
                break;
            case Nonlocal nonlocal:
                BuildNonlocal(nonlocal);
                break;
            case Constant:
                // Constant statements are ignored
                break;
            default:
                throw new NotImplementedException();
        }
    }

    private void BuildGlobal(Global global)
    {
        foreach (var name in global.Names)
        {
            if (Scope.LocalExists(name))
            {
                throw new Exception($"SyntaxError: name '{name}' is assigned to before global declaration");
            }
            Scope.AddGlobalDirective(name);
        }
    }

    private void BuildNonlocal(Nonlocal nonlocal)
    {
        if (Scope.IsTopLevel)
        {
            throw new Exception("SyntaxError: nonlocal declaration not allowed at module level");
        }

        foreach (var name in nonlocal.Names)
        {
            if (Scope.LocalExists(name))
            {
                throw new Exception($"SyntaxError: name '{name}' is assigned to before nonlocal declaration");
            }

            if (!Scope.EnclosingScope!.LocalExists(name))
            {
                throw new Exception($"SyntaxError: no binding for nonlocal '{name}' found");
            }

            Scope.AddNonlocalDirective(name);
        }
    }

    //TODO: Maybe like this (same as with classes?)
    // private Dictionary<string, List<IrFunction>> _definedFunctions = new();

    private void BuildFunctionDef(FunctionDef funcDef)
    {
        //TODO: Mangle function name
        // var func = new IrFunction(funcDef.Name, funcDef.Args.Args, funcDef.Body, Scope);
        // func.Build();
        // func.FinalizeCfg();

        var func = new Function(funcDef, Scope);

        NestedFunctions.Add(func);

        var funcReg = new VirtualRegister();
        Emit(new Address(funcReg, new Label(func.Name, true)));

        var objReg = new VirtualRegister();
        Emit(new Box(objReg, funcReg, PyType.Function));

        var funcVar = Scope.GetOrCreate(func.Name, PyType.Function);
        if (funcVar.IsGlobal)
        {
            Emit(new StoreGlobal(funcVar.Name, objReg));
        }
        else
        {
            Emit(new Store(funcVar.Name, objReg, PyType.Unknown));
        }
    }

    private Dictionary<string, List<Class>> _definedClasses = new();

    //TODO: Maybe add a classDef Ir instruction?
    // that might make the whole thing too dynamic. we want to keep as much static as possible
    private void BuildClassDef(ClassDef classDef)
    {
        var classVar = Scope.GetOrCreate(classDef.Name, PyType.Class);

        var bases = new List<Class>();
        foreach (var node in classDef.Bases)
        {
            bases.Add(_definedClasses[node.Id].Last());
        }
        var cls = new Class(classDef.Name, bases, classVar);

        var nameReg = new VirtualRegister(PyType.String);
        Emit(new Load(nameReg, classDef.Name));

        var args = new List<IRegister>{nameReg};
        if (cls.Bases.Count > 0)
        {
            args.Add(LoadVariable(cls.Bases[0].Name));
        }

        var clsReg = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateClass, args, clsReg));

        if (classVar.IsGlobal)
        {
            Emit(new StoreGlobal(classVar.Name, clsReg));
        }
        else
        {
            Emit(new Store(classVar.Name, clsReg, PyType.Unknown));
        }

        if (!_definedClasses.ContainsKey(classDef.Name))
        {
            _definedClasses[classDef.Name] = [cls];
        }
        else
        {
            _definedClasses[classDef.Name].Add(cls);
        }

        foreach (var node in classDef.Body)
        {
            switch (node)
            {
                case FunctionDef funcDef:
                {
                    BuildClassFunction(cls, funcDef);
                    var funcName = cls.MethodNames[funcDef.Name];

                    var attr = new VirtualRegister();
                    Emit(new Box(attr, funcDef.Name));

                    var funcReg = new VirtualRegister();
                    Emit(new Address(funcReg, new Label(funcName, true)));

                    var value = new VirtualRegister();
                    Emit(new Box(value, funcReg, PyType.Function));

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

    public List<Function> ClassFunctions = [];

    //TODO: "Class method" is a specific kind of function defined on a class with the @classmethod decorator!!!
    // Its not a generic term METHOD IS! IDE CALLS THEM METHODS
    // NOOOO AGAIN!!!! THEY ARE CALLED METHODS!!! BUT INSTANCE METHODS???
    private void BuildClassFunction(Class cls, FunctionDef funcDef)
    {
        var index = _definedClasses[cls.Name].Count - 1;
        var name = $"{cls.Name}_{funcDef.Name}{index}";
        cls.MethodNames.Add(funcDef.Name, name);
        if (funcDef.Name == "__init__")
        {
            cls.HasInit = true;
            cls.InitFunctionName = name;
        }
        // var func = new IrFunction(name, funcDef.Args.Args, funcDef.Body, Scope);
        // func.Build();
        // func.FinalizeCfg();

        var func = new Function(funcDef, Scope);
        func.Name = name;
        ClassFunctions.Add(func);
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
    
    public void BuildAugAssignment(AugAssign node)
    {
        var type = node.GetNodeType(Scope);
        var name = node.Target.GetName();
        var reg = LoadBinOp(node.Operation, node.Target, node.Value, type);
        var binding = Scope.GetOrCreate(name, type);
        if (binding.IsGlobal)
        {
            Emit(new StoreGlobal(name, reg));
        }
        else
        {
            Emit(new Store(name, reg, type));
        }
    }

    public void BuildForLoop(For forNode)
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
        var loopVar = Scope.GetOrCreate(name);

        var iterable = LoadNode(forNode.Iter);
        var iterator = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.IteratorCreate, [iterable], iterator));

        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        Build(forNode.Body);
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

        //TODO: Need a way here to check what the name refers to dynamically.
        // Need to do some kind of dispatch?
        if (callNode.Func is Name name)
        {
            // Class constructor call
            //TODO: THIS IS NOT OK! classes don't have priority! Last bound thing gets called with that name, be it a func or class
            if (_definedClasses.TryGetValue(name.Id, out var classList))
            {
                var cls = classList.Last();
                var classReg = LoadVariable(cls.NameBinding.Name);
                Emit(new Call(RuntimeFunctions.CreateInstance, [classReg], result));
                if (cls.HasInit)
                {
                    var args = new List<IRegister>{result};
                    args.AddRange(LoadNodes(callNode.Args, true));
                    Emit(new Call(cls.InitFunctionName, args));
                }
            }
            // Regular function call
            else
            {
                var args = LoadNodes(callNode.Args, true);
                Emit(new Call(name.Id, args, result));
            }
        }
        // Method call
        else if (callNode.Func is Attribute attr)
        {
            var instance = LoadNode(attr.Value);
            var attrName = LoadNode(attr.Attr, null, true);
            var obj = new VirtualRegister();
            Emit(new Call(RuntimeFunctions.GetAttribute, [instance, attrName], obj));

            var funcReg = new VirtualRegister();
            Emit(new Unbox(funcReg, obj));

            var args = new List<IRegister>{instance};
            args.AddRange(LoadNodes(callNode.Args, true));
            Emit(new Call(funcReg, args));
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

        Emit(new Call(RuntimeFunctions.CreateList, argRegs, result));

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

        Emit(new Call(RuntimeFunctions.CreateTuple, argRegs, result));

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

        Emit(new Call(RuntimeFunctions.CreateDict, argRegs, result));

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

        Emit(new Call(RuntimeFunctions.CreateSet, argRegs, result));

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
        var binding = Scope.GetBinding(name);
        result ??= new VirtualRegister();
        if (binding.IsGlobal)
        {
            Emit(new LoadGlobal(result, name));
        }
        else
        {
            Emit(new Load(result, binding, binding.Type));
        }
        return result;
    }
    
    public NameBinding Store(Node node, string name)
    {
        var type = node.GetNodeType(Scope);
        var binding = Scope.GetOrCreate(name, type);

        if (node.TryComputeValue(out var value, out type))
        {
            if (binding.IsGlobal)
            {
                var reg = new VirtualRegister();
                Emit(new Box(reg, value, type));
                Emit(new StoreGlobal(binding.Name, reg));
            }
            else
            {
                Emit(new Store(binding.Name, value, type));
            }
        }
        else if(node.TryGetNameValue(out var sourceName))
        {
            var source = LoadVariable(sourceName);
            if (binding.IsGlobal)
            {
                Emit(new StoreGlobal(binding.Name, source));
            }
            else
            {
                Emit(new Store(binding.Name, source, PyType.Unknown));
            }
        }
        else
        {
            var dest = LoadNode(node);
            if (binding.IsGlobal)
            {
                Emit(new StoreGlobal(binding.Name, dest));
            }
            else
            {
                Emit(new Store(binding.Name, dest, type));
            }
        }

        return binding;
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