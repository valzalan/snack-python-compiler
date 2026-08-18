using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Parsing;
using PythonCompiler.Runtime;
using PythonCompiler.SemanticAnalysis;
using Module = PythonCompiler.SemanticAnalysis.Module;

namespace PythonCompiler.Ir;

/// <summary>
/// Generates a list of IR instructions from a list of AST nodes.
/// </summary>

public class IrBuilder
{
    public IrBuilder(SymbolTable symbolTable)
    {
        Context = new IrContext();
        SymbolTable = symbolTable;
        var entryBlock = new BasicBlock();
        _exitBlock = new BasicBlock(Context.GetNewLocalLabel());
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
        switch (node)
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
            case Parsing.Call call:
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
            case Pass:
            case Parsing.Name:
                // Ignored
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public void Build(Module module)
    {
        //TODO: TEMP?
        Name = "_main";
        Scope = module.Scope;
        BuildNodes(module.Body);
    }

    public void Build(Function function)
    {
        //TODO: TEMP?
        Name = function.MangledName;
        Scope = function.Scope;
        
        _returnVar = Scope.CreateNewLocal("__ret");
        _env = Scope.CreateNewLocal("__env");
        
        Emit(new Store(_env.Name, Registers.RDI));
        
        // Register args
        // NOTE: First actual arg is env, start with 1
        for (var i = 1; i < Math.Min(function.Parameters.Count + 1, 6); i++)
        {
            var argName = function.Parameters[i - 1].Name;
            var symbol = Scope.GetSymbol(argName);
            var argReg = Registers.GetArgRegister(i, AsmType.Pointer);
            Emit(new Store(symbol.Name, argReg));
        }

        // Spilled args
        for (var i = 5; i < function.Parameters.Count; i++)
        {
            var argName = function.Parameters[i].Name;
            var symbol = Scope.GetSymbol(argName);
            var addr = new MemoryAddress(Registers.RBP, 8, 16 + (i - 5) * 8);
            var argReg = new VirtualRegister();
            Emit(new Load(argReg, addr, symbol.Type));
            Emit(new Store(symbol.Name, argReg, symbol.Type));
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
            if (function.Parameters.Any(p => p.Name.Equals(symbol.Name)))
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
    public SymbolTable SymbolTable;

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
        // var func = Scope.Functions[funcDef.Id];
        var func = SymbolTable.Functions[funcDef.Id];

        var funcReg = new VirtualRegister();
        Emit(new Address(funcReg, new Label(func.MangledName, true)));

        var envArgs = LoadSymbols(func.Scope.FreeVars);

        var env = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.AllocateArray, [], envArgs, env));
        
        var defaultNodes = func.Parameters.Where(p => p.Default != null).Select(p => p.Default).ToList();
        var defaults = LoadNodes(defaultNodes, true);
        var defaultsReg = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateList, [], defaults, defaultsReg));
        
        var parameters = LoadStrings(func.FixedParamNames, true);
        var paramsReg = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateList, [], parameters, paramsReg));

        var varargReg = new VirtualRegister();
        if (func.VarargName != null)
        {
            Emit(new Load(varargReg, func.VarargName));
        }
        else
        {
            Emit(new Load(varargReg, 0));
        }

        var kwargReg = new VirtualRegister();
        if (func.KwargName != null)
        {
            Emit(new Load(kwargReg, func.KwargName));
        }
        else
        {
            Emit(new Load(kwargReg, 0));
        }
        
        var resultReg = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateFunction, [funcReg, env, defaultsReg, paramsReg, varargReg, kwargReg], resultReg));
        
        var symbol = Scope.GetSymbol(funcDef.Name);
        EmitStore(symbol, resultReg);
    }

    public void BuildClassDef(ClassDef classDef)
    {
        // var cls = Scope.Classes[classDef.Id];
        // var cls = SymbolTable.Classes[classDef.Id];

        var classVar = Scope.GetSymbol(classDef.Name);

        var nameReg = new VirtualRegister(PyType.String);
        Emit(new Load(nameReg, classDef.Name));

        var bases = new List<IRegister>();
        foreach (var baseNode in classDef.Bases)
        {
            var baseName = baseNode as Name;
            bases.Add(LoadVariable(baseName.Id));
        }

        var clsReg = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateClass, [nameReg], bases, clsReg));
        
        EmitStore(classVar, clsReg);

        foreach (var node in classDef.Body)
        {
            switch (node)
            {
                case FunctionDef funcDef:
                {
                    //TODO: Call BuildFunctionDef instead?
                    // var methodName = cls.MethodNames[funcDef.Name];
                    // var method = cls.Methods[funcDef.Id];
                    var method = SymbolTable.Functions[funcDef.Id];

                    var attr = new VirtualRegister();
                    Emit(new Box(attr, funcDef.Name));

                    var funcReg = new VirtualRegister();
                    Emit(new Address(funcReg, new Label(method.MangledName, true)));
                    
                    var envArgs = LoadSymbols(method.Scope.FreeVars);

                    var env = new VirtualRegister();
                    Emit(new Call(RuntimeFunctions.AllocateArray, [], envArgs, env));
                    
                    var defaultNodes = method.Parameters.Where(p => p.Default != null).Select(p => p.Default).ToList();
                    var defaults = LoadNodes(defaultNodes, true);
                    var defaultsReg = new VirtualRegister();
                    Emit(new Call(RuntimeFunctions.CreateList, [], defaults, defaultsReg));

                    var parameters = LoadStrings(method.FixedParamNames, true);
                    var paramsReg = new VirtualRegister();
                    Emit(new Call(RuntimeFunctions.CreateList, [], parameters, paramsReg));
                    
                    var varargReg = new VirtualRegister();
                    if (method.VarargName != null)
                    {
                        Emit(new Load(varargReg, method.VarargName));
                    }
                    else
                    {
                        Emit(new Load(varargReg, 0));
                    }

                    var kwargReg = new VirtualRegister();
                    if (method.KwargName != null)
                    {
                        Emit(new Load(kwargReg, method.KwargName));
                    }
                    else
                    {
                        Emit(new Load(kwargReg, 0));
                    }
                    
                    var value = new VirtualRegister();
                    Emit(new Call(RuntimeFunctions.CreateFunction, [funcReg, env, defaultsReg, paramsReg, varargReg, kwargReg], value));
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
        //TODO: Should we actually return NoneLiterals? Yes i think so. Python spec says that None is returned otherwise.
        if (ret.Value != null && ret.Value is not NoneLiteral)
        {
            _hasNonVoidReturn = true;
            var value = LoadNode(ret.Value, null, true);
            Emit(new Store(_returnVar.Name, value));
        }

        Emit(new Br(_exitBlock));
        CloseCurrentBlock();
    }

    public void BuildWhile(While whileNode)
    {
        var hasElse = whileNode.ElseBody.Count != 0;
        var testBlock = new BasicBlock(Context.GetNewLocalLabel());
        var bodyBlock = new BasicBlock(Context.GetNewLocalLabel());
        var elseBlock = new BasicBlock(Context.GetNewLocalLabel());
        var endBlock = new BasicBlock(Context.GetNewLocalLabel());

        Context.CurrentLoopEndBlock = endBlock;
        Context.CurrentNextLoopBlock = testBlock;

        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        BuildNodes(whileNode.Body);
        if (!_currentBlock.IsClosed)
        {
            Emit(new Br(testBlock));
            CloseCurrentBlock();
        }

        SetCurrentBlock(testBlock);
        var testReg = LoadNode(whileNode.Test);
        Emit(new Brif(testReg, bodyBlock, hasElse ? elseBlock : endBlock));
        CloseCurrentBlock();

        if (hasElse)
        {
            SetCurrentBlock(elseBlock);
            BuildNodes(whileNode.ElseBody);
            //TODO: Do we need to add an IsClosed guard here too?
            Emit(new Br(endBlock));
            CloseCurrentBlock();
        }

        SetCurrentBlock(endBlock);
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
            case TupleLiteral tuple:
            {
                if (node.Value is TupleLiteral valueTuple)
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
                var container = LoadNode(subscript.Value);
                var index = LoadNode(subscript.Slice, null, true);
                var item = LoadNode(node.Value, null, true);
                Emit(new Call(RuntimeFunctions.SetItem, [container, index, item]));
                break;
            }
            case Parsing.Attribute attribute:
            {
                //TODO: THIS WILL NEED TO BE A LOADNODE AS WELL!!?
                var target = LoadVariable(attribute.Value.GetName());
                var attrName = LoadString(attribute.Attr, true);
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
        var reg = LoadBinOp(node.Operator, node.Target, node.Value, type);

        switch (node.Target)
        {
            case Parsing.Attribute attribute:
            {
                var target = LoadVariable(attribute.Value.GetName());
                var attrName = LoadString(attribute.Attr, true);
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
                EmitStore(symbol, reg, type);
                break;
            }
        }
    }

    public void BuildFor(For forNode)
    {
        var hasElse = forNode.ElseBody.Count != 0;
        var testBlock = new BasicBlock(Context.GetNewLocalLabel());
        var bodyBlock = new BasicBlock(Context.GetNewLocalLabel());
        var elseBlock = new BasicBlock(Context.GetNewLocalLabel());
        var endBlock = new BasicBlock(Context.GetNewLocalLabel());

        Context.CurrentLoopEndBlock = endBlock;
        Context.CurrentNextLoopBlock = testBlock;

        //TODO: Tuple targets! what else?
        var name = (forNode.Target as Name).Id;
        var loopVar = Scope.GetSymbol(name);

        var iterable = LoadNode(forNode.Iter, null, true);
        var iterator = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.IteratorCreate, [iterable], iterator));

        var item = new VirtualRegister();
        
        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        EmitStore(loopVar, item);
        BuildNodes(forNode.Body);
        if (!_currentBlock.IsClosed)
        {
            Emit(new Br(testBlock));
            CloseCurrentBlock();
        }

        SetCurrentBlock(testBlock);
        Emit(new Call(RuntimeFunctions.IteratorNext, [iterator], item));
        Emit(new Brif(item, bodyBlock, hasElse ? elseBlock : endBlock));
        CloseCurrentBlock();

        if (hasElse)
        {
            SetCurrentBlock(elseBlock);
            BuildNodes(forNode.ElseBody);
            //TODO: Do we need to add an IsClosed guard here too?
            Emit(new Br(endBlock));
            CloseCurrentBlock();
        }
        
        SetCurrentBlock(endBlock);
    }

    public void BuildIf(If node)
    {
        var hasOrElse = node.ElseBody.Count != 0;
        var prevBlock = _currentBlock;
        var bodyBlock = new BasicBlock(Context.GetNewLocalLabel());
        var endBlock = new BasicBlock(Context.GetNewLocalLabel());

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
            var elseBlock = new BasicBlock(Context.GetNewLocalLabel());
            SetCurrentBlock(elseBlock);
            BuildNodes(node.ElseBody);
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
    public IRegister BuildCompare(Compare compare, bool boxResult = false)
    {
        var result = new VirtualRegister();
        
        var leftType = compare.Left.GetNodeType(Scope);
        //TODO: Multiple compare operators?
        var rightType = compare.Comparators[0].GetNodeType(Scope);

        var leftReg = LoadNode(compare.Left, null, true);
        var rightReg = LoadNode(compare.Comparators[0], null, true);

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
        var isInt = leftType == PyType.Int && rightType == PyType.Int;
        var cond = compare.Operators[0].ToComparison();

        if (isInt)
        {
            Emit(new Cmp(cond, result, leftReg, rightReg));
        }
        else if (isFloat)
        {
            Emit(new Fcmp(cond, result, leftReg, rightReg));
        }
        else
        {
            Emit(new Rcmp(cond, result, leftReg, rightReg));
        }

        if (boxResult)
        {
            var boxReg = new VirtualRegister();
            Emit(new Box(boxReg, result, PyType.Boolean));
            return boxReg;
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
    
    private IRegister LoadString(string value, bool boxValue)
    {
        var reg = new VirtualRegister();
        Emit(boxValue ? new Box(reg, value, PyType.String) : new Load(reg, value));
        return reg;
    }
    
    private List<IRegister> LoadStrings(IEnumerable<string> values, bool boxValues)
    {
        var result = new List<IRegister>();
        foreach (var value in values)
        {
            result.Add(LoadString(value, boxValues));
        }
        return result;
    }

    private void LoadCallArguments(Parsing.Call call, VirtualRegister argc, VirtualRegister args, VirtualRegister kwargs)
    {
        Emit(new Load(argc, call.Args.Count));
        Emit(new Call(RuntimeFunctions.AllocateArray, [], LoadNodes(call.Args, true), args));
        
        var dictRegs = new List<IRegister>();
        foreach (var keyword in call.Keywords)
        {
            dictRegs.Add(LoadString(keyword.Name, true));
            dictRegs.Add(LoadNode(keyword.Value, null, true));
        }

        Emit(new Call(RuntimeFunctions.CreateDict, [], dictRegs, kwargs));
    }
    
    public IRegister BuildCall(Parsing.Call callNode, IRegister? result = null)
    {
        result ??= new VirtualRegister();

        var argc = new VirtualRegister();
        var args = new VirtualRegister();
        var kwargs = new VirtualRegister();
        
        if (callNode.Func is Name name)
        {
            if (Scope.HasSymbol(name.Id))
            {
                LoadCallArguments(callNode, argc, args, kwargs);
                var callable = LoadVariable(name.Id);
                Emit(new Call(RuntimeFunctions.Call, [callable, argc, args, kwargs], result));
            }
            else if (RuntimeFunctions.Builtins.TryGetValue(name.Id, out var builtin))
            {
                //TODO: Builtin kwargs support
                var builtinArgs = LoadNodes(callNode.Args, true);
                if (builtin.IsVariadic)
                {
                    var fixedArgs = builtinArgs.Take(builtin.ArgCount).ToList();
                    var varargs   = builtinArgs.Skip(builtin.ArgCount).ToList();
                    Emit(new Call(builtin, fixedArgs, varargs, result));
                }
                else
                {
                    Emit(new Call(builtin, builtinArgs, result));
                }
            }
            else
            {
                //TODO: Emit NameError call
                throw new Exception("Unknown function call.");
                // Emit(new Call(name.Id, args, result));
            }
        }
        // Method call
        else if (callNode.Func is Parsing.Attribute attr)
        {
            LoadCallArguments(callNode, argc, args, kwargs);
            //TODO: Need to distinguish between user defined and builtin calls here as well?
            var instance = LoadNode(attr.Value);
            var attrName = LoadString(attr.Attr, true);
            var method = new VirtualRegister();
            Emit(new Call(RuntimeFunctions.GetAttribute, [instance, attrName], method));
            Emit(new Call(RuntimeFunctions.Call, [method, argc, args, kwargs], result));
        }
        else
        {
            //TODO:!!! This can't happen?
            LoadCallArguments(callNode, argc, args, kwargs);
            var callable = LoadNode(callNode.Func);
            Emit(new Call(RuntimeFunctions.Call, [callable, argc, args, kwargs], result));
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
                    loadReg = LoadVariable(name.Id, loadReg);
                    break;
                case AugAssign augAssign:
                    loadReg = LoadBinOp(augAssign.Operator, augAssign.Target, augAssign.Value, nodeType, loadReg);
                    break;
                case BinaryExpr binOp:
                    loadReg = LoadBinOp(binOp.Operator, binOp.Left, binOp.Right, nodeType, loadReg);
                    break;
                case UnaryExpr unaryOp:
                    loadReg = LoadUnaryOp(unaryOp, loadReg);
                    break;
                case BooleanExpr boolOp:
                    loadReg = LoadBoolOp(boolOp, loadReg);
                    break;
                case Compare compare:
                    loadReg = BuildCompare(compare, boxValue);
                    break;
                case ListLiteral list:
                    loadReg = LoadList(list, loadReg);
                    break;
                case TupleLiteral tuple:
                    loadReg = LoadTuple(tuple, loadReg);
                    break;
                case DictLiteral dict:
                    loadReg = LoadDict(dict, loadReg);
                    break;
                case SetLiteral set:
                    loadReg = LoadSet(set, loadReg);
                    break;
                case Subscript subscript:
                    loadReg = LoadSubscript(subscript, loadReg);
                    break;
                case Parsing.Call call:
                    loadReg = BuildCall(call, loadReg);
                    break;
                case Parsing.Attribute attr:
                    loadReg = LoadAttribute(attr);
                    break;
                case NoneLiteral:
                    Emit(new Load(loadReg, new Label("_noneObject", true), PyType.None));
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        return loadReg;
    }

    private IRegister LoadAttribute(Parsing.Attribute attribute, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        var target = LoadNode(attribute.Value);
        var attrName = LoadString(attribute.Attr, true);
        Emit(new Call(RuntimeFunctions.GetAttribute, [target, attrName], result));
        return result;
    }

    private IRegister LoadList(ListLiteral listNode, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.List);
        var argRegs = LoadNodes(listNode.Elements, true);
        Emit(new Call(RuntimeFunctions.CreateList, [], argRegs, result));
        return result;
    }

    private IRegister LoadTuple(TupleLiteral tupleNode, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.Tuple);
        var argRegs = LoadNodes(tupleNode.Elements, true);
        Emit(new Call(RuntimeFunctions.CreateTuple, [], argRegs, result));
        return result;
    }

    private IRegister LoadDict(DictLiteral dictNode, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.Dict);

        var argRegs = new List<IRegister>();

        for (var i = 0; i < dictNode.Keys.Count; i++)
        {
            argRegs.Add(LoadNode(dictNode.Keys[i], null, true));
            argRegs.Add(LoadNode(dictNode.Values[i], null, true));
        }

        Emit(new Call(RuntimeFunctions.CreateDict, [], argRegs, result));

        return result;
    }

    private IRegister LoadSet(SetLiteral setNode, IRegister? result = null)
    {
        result ??= new VirtualRegister(PyType.Set);
        var argRegs = LoadNodes(setNode.Elements, true);
        Emit(new Call(RuntimeFunctions.CreateSet, [], argRegs, result));
        return result;
    }

    private IRegister LoadSubscript(Subscript subscript, IRegister? result = null)
    {
        result ??= new VirtualRegister();

        var target = LoadNode(subscript.Value, null, true);
        if (subscript.Slice is Slice slice)
        {
            var start = LoadNode(slice.Start, null, true);
            var stop = LoadNode(slice.Stop, null, true);
            var step = LoadNode(slice.Step, null, true);
            var sliceReg = new VirtualRegister();
            Emit(new Call(RuntimeFunctions.CreateSlice, [], [start, stop, step], sliceReg));
            Emit(new Call(RuntimeFunctions.GetSlice, [target, sliceReg], result));
        }
        else
        {
            var index = LoadNode(subscript.Slice, null, true);
            Emit(new Call(RuntimeFunctions.GetItem, [target, index], result));
        }
        return result;
    }

    //TODO: Implement short-circuiting!!!!
    private IRegister LoadBoolOp(BooleanExpr boolOp, IRegister? result = null)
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
                case BooleanOperator.And:
                    if (isUnknown)
                    {
                        Emit(new Rand(result, reg1, reg2));
                    }
                    else
                    {
                        Emit(new And(result, reg1, reg2));
                    }
                    break;
                case BooleanOperator.Or:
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

    private IRegister LoadUnaryOp(UnaryExpr unaryOp, IRegister? result = null)
    {
        var type = unaryOp.Operand.GetNodeType(Scope);

        result ??= new VirtualRegister(type);

        var value = LoadNode(unaryOp.Operand);
        
        switch (unaryOp.Operator)
        {
            // -
            case UnaryOperator.USub:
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
            case UnaryOperator.UAdd:
                //TODO:?
                // The unary + (plus) operator yields its numeric argument unchanged
                break;
            // not
            case UnaryOperator.Not:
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
            case UnaryOperator.Invert:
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

        var isDiv = binOp is BinaryOperator.Div;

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
            case BinaryOperator.Add:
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
            case BinaryOperator.Sub:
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
            case BinaryOperator.Mult:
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

            case BinaryOperator.Div:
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
            case BinaryOperator.FloorDiv:
                if (isUnknown)
                {
                    Emit(new FloorDiv(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Div(result, leftReg, rightReg));
                }
                break;
            case BinaryOperator.Mod:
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
            case BinaryOperator.Pow:
                Emit(new Pow(result, leftReg, rightReg));
                break;
            case BinaryOperator.MatMult:
                throw new NotImplementedException();
                break;
            case BinaryOperator.BitAnd:
                if (isUnknown)
                {
                    Emit(new RBitAnd(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new BitAnd(result, leftReg, rightReg));
                }
                break;
            case BinaryOperator.BitOr:
                if (isUnknown)
                {
                    Emit(new RBitOr(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new BitOr(result, leftReg, rightReg));
                }
                break;
            case BinaryOperator.BitXor:
                if (isUnknown)
                {
                    Emit(new RBitXor(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new BitXor(result, leftReg, rightReg));
                }
                break;
            case BinaryOperator.LShift:
                if (isUnknown)
                {
                    Emit(new RLshift(result, leftReg, rightReg));
                }
                else
                {
                    Emit(new Lshift(result, leftReg, rightReg));
                }
                break;
            case BinaryOperator.RShift:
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
    
    //TODO: Rename?
    public IRegister LoadVariable(string name, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        
        if (!Scope.TryGetSymbol(name, out var symbol))
        {
            Console.WriteLine($"Symbol \"{name}\" not found, assuming dynamic global.");
            // NOTE: Global symbols are dynamic, name might not be bound, but still be valid.
            Emit(new LoadGlobal(result, name));
            return result;
        }
        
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
    
    //TODO: These might be confusing later, because we are not switching on the symbols's global or isCaptured props here. Maybe remove or IDK.
    // This is for just emitting regular loads
    public IRegister LoadSymbol(Symbol symbol, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        Emit(new Load(result, symbol, symbol.Type));
        return result;
    }

    public List<IRegister> LoadSymbols(List<Symbol> symbols)
    {
        var result = new List<IRegister>();
        foreach (var symbol in symbols)
        {
            result.Add(LoadSymbol(symbol));
        }
        return result;
    }
    
    //TODO: Is this useful?
    public Symbol Store(Node node, string name)
    {
        var symbol = Scope.GetSymbol(name);
        var reg = LoadNode(node, null, true);
        EmitStore(symbol, reg);
        return symbol;
    }

    private void EmitStore(Symbol symbol, IRegister reg, PyType type = PyType.Unknown)
    {
        if (symbol.IsGlobal)
        {
            Emit(new StoreGlobal(symbol.Name, reg));
        }
        else if (symbol.IsCaptured)
        {
            Emit(new StoreCell(symbol.Name, reg));
        }
        else
        {
            Emit(new Store(symbol.Name, reg, type));
        }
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