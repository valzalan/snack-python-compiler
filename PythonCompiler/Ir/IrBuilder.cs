using System.Collections;
using System.Diagnostics;
using PythonCompiler.Codegen;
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
            case Import import:
                BuildImport(import);
                //TODO: Emit call to run top level code of imported module and possibly some kind of init?? idk
                break;
            default:
                Debug.WriteLine($"{node.GetType()} ignored while building ir.");
                // Ignored
                break;
        }
    }

    public void Build(Module module)
    {
        Name = module.Name;
        Scope = module.Scope;
        BuildNodes(module.Body);
    }

    public void Build(Function function)
    {
        Name = function.MangledName;
        Scope = function.Scope;
        
        _returnVar = Scope.CreateNewLocal("?ret");
        _env = Scope.CreateNewLocal("?env");
        
        Emit(new Store(_env.Name, Registers.GetGprArgReg(0)));

        var argRegCount = Settings.CallingConvention.ArgRegisterCount;
        
        // Register args
        // NOTE: First actual arg is env, start with 1
        for (var i = 1; i < Math.Min(function.Parameters.Count + 1, argRegCount); i++)
        {
            var argName = function.Parameters[i - 1].Name;
            var symbol = Scope.GetSymbol(argName);
            var argReg = Registers.GetArgRegister(i, AsmType.Pointer);
            Emit(new Store(symbol.Name, argReg));
        }

        // Spilled args
        for (var i = argRegCount - 1; i < function.Parameters.Count; i++)
        {
            var argName = function.Parameters[i].Name;
            var symbol = Scope.GetSymbol(argName);
            var spillIndex = i - (argRegCount - 1);
            var shadowSpace = Settings.CallingConvention.ShadowSpace;
            var addr = new MemoryAddress(Registers.RBP, 8, 16 + shadowSpace + spillIndex * 8);
            var argReg = new VirtualRegister();
            Emit(new Load(argReg, addr, PyType.Unknown));
            Emit(new Store(symbol.Name, argReg));
        }
        
        var envReg = new VirtualRegister();
        Emit(new Load(envReg, _env, PyType.Unknown));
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
                Emit(new Load(valReg, symbol, PyType.Unknown));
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
            var reg = Registers.GetRetRegister(AsmType.Pointer);
            _exitBlock.Emit(new Load(reg, _returnVar, PyType.Unknown));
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

    public void BuildImport(Import import)
    {
        foreach (var alias in import.Names)
        {
            //TODO: We can also track if we have already imported a certain builtin here in c#
            if (SymbolTable.BuiltinModules.TryGetValue(alias.OriginalName, out var initLabel))
            {
                var moduleName = LoadValue(alias.OriginalName, true);
                var moduleInit = new VirtualRegister();
                Emit(new Address(moduleInit, initLabel));
                var reg = LoadCall(RuntimeFunctions.LoadModule, [moduleName, moduleInit]);
                EmitStore(Scope.GetSymbol(alias.GetName()), reg);
            }
            else
            {
                var module = SymbolTable.ImportedModules[alias.OriginalName];
                var name = LoadValue(module.Name, true);
                var path = LoadValue(module.FilePath, true);
                var reg = LoadCall(RuntimeFunctions.CreateModule, [name, path]);
                var symbol = Scope.GetSymbol(alias.GetName());
                EmitStore(symbol, reg);
                Emit(new Call(RuntimeFunctions.SetCurrentModule, [reg]));
                Emit(new Call(module.EntryLabel, true));
                Emit(new Call(RuntimeFunctions.SetCurrentModule));
            }
        }
    }
    
    public IRegister LoadFunctionDef(FunctionDef funcDef)
    {
        var func = SymbolTable.Functions[funcDef.Id];

        var name = LoadValue(func.DefinedName, true);
        
        var funcReg = new VirtualRegister();
        Emit(new Address(funcReg, new Label(func.MangledName)));

        // NOTE: DO NOT call LoadSymbols for these, we have to load the Cells themselves, they would route through LoadCell otherwise
        var envArgs = new List<IRegister>();
        foreach (var freeVar in func.Scope.FreeVars)
        {
            var reg = new VirtualRegister();
            Emit(new Load(reg, freeVar));
            envArgs.Add(reg);
        }
        
        var env = LoadCall(RuntimeFunctions.AllocateArray, [], envArgs);
        
        var defaults = LoadNodes(func.Defaults);
        var defaultsReg = LoadCall(RuntimeFunctions.CreateList, [], defaults);

        var posOnlyCount = LoadValue(func.PosOnlyParamNames.Count, false);
        
        var standardParams = LoadValues(func.StandardParamNames, true);
        var standard = LoadCall(RuntimeFunctions.CreateList, [], standardParams);

        var kwOnlyParams = LoadValues(func.KeywordOnlyParamNames, true);
        var kwOnly = LoadCall(RuntimeFunctions.CreateList, [], kwOnlyParams);

        var kwOnlyDefaultRegs = new List<IRegister>();
        foreach (var pair in func.KeywordOnlyDefaults)
        {
            kwOnlyDefaultRegs.Add(LoadValue(pair.Key, true));
            kwOnlyDefaultRegs.Add(LoadNode(pair.Value));
        }
        var kwOnlyDefaults = LoadCall(RuntimeFunctions.CreateDict, [], kwOnlyDefaultRegs);
        
        var vararg = LoadValue(func.VarArg?.Name, false);
        var kwarg = LoadValue(func.KwArg?.Name, false);
        
        var signature = LoadCall(RuntimeFunctions.CreateSignature, [defaultsReg, posOnlyCount, standard, kwOnly, kwOnlyDefaults, vararg, kwarg]);
        
        return LoadCall(RuntimeFunctions.CreateFunction, [name, funcReg, signature, env]);
    }

    public void BuildFunctionDef(FunctionDef funcDef)
    {
        var func = LoadFunctionDef(funcDef);
        var symbol = Scope.GetSymbol(funcDef.Name);
        EmitStore(symbol, func);
    }

    public enum Dunder
    {
        __init__,
    }
    
    private static HashSet<string> DunderNames = ["__init__"];

    private static Dictionary<string, int> DunderDict = new()
    {
        {"__init__", 0}
    };

    public void BuildClassDef(ClassDef classDef)
    {
        var classVar = Scope.GetSymbol(classDef.Name);

        var nameReg = new VirtualRegister(PyType.String);
        Emit(new Load(nameReg, classDef.Name));

        var bases = new List<IRegister>();
        foreach (var baseNode in classDef.Bases)
        {
            var baseName = baseNode as Name;
            bases.Add(LoadSymbol(baseName.Id));
        }

        var typeReg = new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateType, [nameReg], bases, typeReg));
        
        //TODO: Refactor?
        var prevClass = Context.CurrentClass;
        Context.CurrentClass = typeReg;
        var prevScope = Scope;
        Scope = SymbolTable.Classes[classDef.Id].Scope;
        BuildNodes(classDef.Body);
        Scope = prevScope;
        Context.CurrentClass = prevClass;
        
        EmitStore(classVar, typeReg);
    }

    public void BuildContinue()
    {
        Emit(new Br(Context.NextLoopBlock));
        CloseCurrentBlock();
    }

    public void BuildBreak()
    {
        Emit(new Br(Context.LoopEndBlock));
        CloseCurrentBlock();
    }

    private bool _hasNonVoidReturn;

    public void BuildReturn(Return ret)
    {
        //TODO: Should we actually return NoneLiterals? Yes i think so. Python spec says that None is returned otherwise.
        if (ret.Value != null && ret.Value is not NoneLiteral)
        {
            _hasNonVoidReturn = true;
            var value = LoadNode(ret.Value);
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

        Context.EnterLoop(endBlock, testBlock);

        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        BuildNodes(whileNode.Body);
        if (!IsCurrentBlockClosed())
        {
            Emit(new Br(testBlock));
            CloseCurrentBlock();
        }

        SetCurrentBlock(testBlock);
        var testReg = LoadNode(whileNode.Test);
        var boolReg = LoadCall(RuntimeFunctions.ConvertToBool, [testReg]);
        Emit(new Brif(boolReg, bodyBlock, hasElse ? elseBlock : endBlock));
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
        
        Context.LeaveLoop();
    }

    //TODO: Error handling is pretty basic here, and also error block is redundantly emitted for every level
    public void UnpackForTargets(IEnumerable<Node> targets, IRegister container)
    {
        var targetList = targets.ToList();
        
        var endBlock = new BasicBlock(Context.GetNewLocalLabel());
        var continueBlock = new BasicBlock(Context.GetNewLocalLabel());
        var errorBlock = new BasicBlock(Context.GetNewLocalLabel());
        
        //TODO??
        var hasStarred = targetList.Any(t => t is Starred);
        
        var iter = LoadCall(RuntimeFunctions.IteratorCreate, [container]);
      
        foreach (var target in targetList)
        {
            var reg = LoadCall(RuntimeFunctions.IteratorNext, [iter]);
            if (target is Name name)
            {
                var symbol = Scope.GetSymbol(name.Id);
                Emit(new Brif(reg, continueBlock, errorBlock));
                CloseCurrentBlock();
                SetCurrentBlock(continueBlock);
                EmitStore(symbol, reg);
                continueBlock = new BasicBlock(Context.GetNewLocalLabel());
            }
            else if (target is Starred starred)
            {
                throw new Exception("Not yet supported.");
                // var symbol = Scope.GetSymbol(starred.Id);
            }
            else if (target is TupleLiteral tuple)
            {
                UnpackForTargets(tuple.Elements, reg);
            }
            else if (target is ListLiteral list)
            {
                UnpackForTargets(list.Elements, reg);
            }
        }
        
        var nullReg = LoadCall(RuntimeFunctions.IteratorNext, [iter]);
        Emit(new Brif(nullReg, errorBlock, endBlock));
        CloseCurrentBlock();
        SetCurrentBlock(errorBlock);
        Emit(new Error("Value count does not match target count for unpacking."));
        CloseCurrentBlock();
        SetCurrentBlock(endBlock);
    }

    //TODO: Rename BuildUnpacking?
    private void BuildUnpack(IRegister targetContainer, Node source, ExternFunction appendFunc)
    {
        var container = LoadNode(source);
        var iter = LoadCall(RuntimeFunctions.IteratorCreate, [container]);

        var testBlock = new BasicBlock(Context.GetNewLocalLabel());
        var itemReg = new VirtualRegister();
        var bodyBlock = new BasicBlock(Context.GetNewLocalLabel(), [itemReg]);
        var endBlock = new BasicBlock(Context.GetNewLocalLabel());
        
        Emit(new Br(testBlock));
        CloseCurrentBlock();
        
        SetCurrentBlock(testBlock);
        var reg = LoadCall(RuntimeFunctions.IteratorNext, [iter]);
        Emit(new Brif(reg, new BasicBlockOperand(bodyBlock, [reg]), new BasicBlockOperand(endBlock)));
        CloseCurrentBlock();
        
        SetCurrentBlock(bodyBlock);
        Emit(new Call(appendFunc, [targetContainer, itemReg]));
        Emit(new Br(testBlock));
        CloseCurrentBlock();
        
        SetCurrentBlock(endBlock);
    }

    private void BuildDictUnpack(IRegister targetDict, IRegister sourceDict)
    {
        var iter = LoadCall(RuntimeFunctions.IteratorCreate, [sourceDict]);

        var testBlock = new BasicBlock(Context.GetNewLocalLabel());
        var keyRegParam = new VirtualRegister();
        var valueRegParam = new VirtualRegister();
        var bodyBlock = new BasicBlock(Context.GetNewLocalLabel(), [keyRegParam, valueRegParam]);
        var endBlock = new BasicBlock(Context.GetNewLocalLabel());
        
        Emit(new Br(testBlock));
        CloseCurrentBlock();
        
        SetCurrentBlock(testBlock);
        var valueReg = LoadCall(RuntimeFunctions.DictGetValue, [iter]);
        var keyReg = LoadCall(RuntimeFunctions.IteratorNext, [iter]);
        Emit(new Brif(keyReg, new BasicBlockOperand(bodyBlock, [keyReg, valueReg]), new BasicBlockOperand(endBlock)));
        CloseCurrentBlock();
        
        SetCurrentBlock(bodyBlock);
        Emit(new Call(RuntimeFunctions.DictSetItem, [targetDict, keyRegParam, valueRegParam]));
        Emit(new Br(testBlock));
        CloseCurrentBlock();
        
        SetCurrentBlock(endBlock);
    }
    
    public void BuildAssign(Assign node)
    {
        var value = LoadNode(node.Value);
        
        foreach (var target in node.Targets)
        {
            switch (target)
            {
                case Name name:
                {
                    var symbol = Scope.GetSymbol(name.Id);
                    EmitStore(symbol, value);
                    break;
                }
                case TupleLiteral tuple:
                {
                    UnpackForTargets(tuple.Elements, value);
                    break;
                }
                case ListLiteral list:
                {
                    UnpackForTargets(list.Elements, value);
                    break;
                }
                case Subscript subscript:
                {
                    var container = LoadNode(subscript.Value);
                    //TODO: Actual slice index!
                    var index = LoadNode(subscript.Slice);
                    Emit(new Call(RuntimeFunctions.SetItem, [container, index, value]));
                    break;
                }
                case Parsing.Attribute attribute:
                {
                    var attrTarget = LoadNode(attribute.Value);
                    var attrName = LoadValue(attribute.Attr, true);
                    Emit(new Call(RuntimeFunctions.SetAttribute, [attrTarget, attrName, value]));
                    break;
                }
                default:
                    throw new NotImplementedException();
            }
        }
    }
    
    public void BuildAugAssign(AugAssign node)
    {
        var reg = LoadBinOp(node.Operator, node.Target, node.Value);

        switch (node.Target)
        {
            case Parsing.Attribute attribute:
            {
                var target = LoadNode(attribute.Value);
                var attrName = LoadValue(attribute.Attr, true);
                Emit(new Call(RuntimeFunctions.SetAttribute, [target, attrName, reg]));
                break;
            }
            case Subscript subscript:
            {
                var container = LoadNode(subscript.Value);
                var index = LoadNode(subscript.Slice);
                Emit(new Call(RuntimeFunctions.SetItem, [container, index, reg]));
                break;
            }
            default:
            {
                var name = node.Target.GetName();
                var symbol = Scope.GetSymbol(name);
                EmitStore(symbol, reg);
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
        
        Context.EnterLoop(endBlock, testBlock);
        
        var names = forNode.Target.CollectNames();
        var symbols = names.Select(name => Scope.GetSymbol(name.Id)).ToList();
        var unpack = names.Count > 1;

        var iterable = LoadNode(forNode.Iter);
        var iterator = LoadCall(RuntimeFunctions.IteratorCreate, [iterable]);

        var item = new VirtualRegister();
        
        Emit(new Br(testBlock));
        CloseCurrentBlock();

        SetCurrentBlock(bodyBlock);
        if (unpack)
        {
            UnpackForTargets(names, item);
        }
        else
        {
            EmitStore(symbols[0], item);
        }
        
        BuildNodes(forNode.Body);
        if (!IsCurrentBlockClosed())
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
        
        Context.LeaveLoop();
    }

    public void BuildIf(If node)
    {
        var hasOrElse = node.ElseBody.Count != 0;
        var bodyBlock = new BasicBlock(Context.GetNewLocalLabel());
        var endBlock = new BasicBlock(Context.GetNewLocalLabel());
        var elseBlock = new BasicBlock(Context.GetNewLocalLabel());
        
        var testReg = LoadNode(node.Test);
        var boolReg = LoadCall(RuntimeFunctions.ConvertToBool, [testReg]);
        Emit(new Brif(boolReg, bodyBlock, hasOrElse ? elseBlock : endBlock));
        CloseCurrentBlock();
        
        SetCurrentBlock(bodyBlock);
        BuildNodes(node.Body);
        if (!IsCurrentBlockClosed())
        {
            Emit(new Br(endBlock));
            CloseCurrentBlock();
        }
        if (hasOrElse)
        {
            SetCurrentBlock(elseBlock);
            BuildNodes(node.ElseBody);
            if (!elseBlock.IsClosed)
            {
                elseBlock.Emit(new Br(endBlock));
                elseBlock.Close();
            }
        }
        SetCurrentBlock(endBlock);
    }

    
    public IRegister BuildCompare(Compare compare, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        
        var endBlock = new BasicBlock(Context.GetNewLocalLabel());
        var nextBlock = new BasicBlock(Context.GetNewLocalLabel());
        
        var left = LoadNode(compare.Left);
        for (var i = 0; i < compare.Operators.Count; i++)
        {
            var right = LoadNode(compare.Comparators[i]);
            var cond = compare.Operators[i].ToComparison();
            Emit(new Cmp(cond, result, left, right));
            var boolRes = LoadCall(RuntimeFunctions.ConvertToBool, [result]);
            Emit(new Brif(boolRes, nextBlock, endBlock));
            CloseCurrentBlock();
            left = right;
            SetCurrentBlock(nextBlock);
            nextBlock = new BasicBlock(Context.GetNewLocalLabel());
        }

        SetCurrentBlock(endBlock);
        return result;
    }

    private IRegister BuildIfExpression(IfExpression ifExpr, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        
        var trueBlock = new BasicBlock(Context.GetNewLocalLabel());
        var falseBlock = new BasicBlock(Context.GetNewLocalLabel());
        var endBlock = new BasicBlock(Context.GetNewLocalLabel(), [result]);

        var test = LoadNode(ifExpr.Test);
        var condition = LoadCall(RuntimeFunctions.ConvertToBool, [test]);
        Emit(new Brif(condition, trueBlock, falseBlock));
        CloseCurrentBlock();

        SetCurrentBlock(trueBlock);
        var trueValue = LoadNode(ifExpr.Body);
        Emit(new Br(new BasicBlockOperand(endBlock, [trueValue])));
        CloseCurrentBlock();

        SetCurrentBlock(falseBlock);
        var falseValue = LoadNode(ifExpr.OrElse);
        Emit(new Br(new BasicBlockOperand(endBlock, [falseValue])));
        CloseCurrentBlock();

        SetCurrentBlock(endBlock);
        return result;
    }

    private List<IRegister> LoadNodes(List<Node> nodes)
    {
        var result = new List<IRegister>();
        foreach (var node in nodes)
        {
            var reg = LoadNode(node);
            result.Add(reg);
        }
        return result;
    }

    private IRegister LoadValue(object value, bool boxValue)
    {
        var reg = new VirtualRegister();
        Emit(boxValue ? new Box(reg, value) : new Load(reg, value));
        return reg;
    }
    
    private List<IRegister> LoadValues(IEnumerable values, bool boxValues)
    {
        var result = new List<IRegister>();
        foreach (var value in values)
        {
            result.Add(LoadValue(value, boxValues));
        }
        return result;
    }
    
    private IRegister LoadCall(ExternFunction func, List<IRegister> args, List<IRegister>? varargs = null)
    {
        var result = new VirtualRegister();
        if (varargs == null)
        {
            Emit(new Call(func, args, result));
        }
        else
        {
            Emit(new Call(func, args, varargs, result));
        }
        
        return result;
    }

    private void LoadCallArguments(Parsing.Call call, VirtualRegister args, VirtualRegister kwargs)
    {
        Emit(new Call(RuntimeFunctions.CreateList, [], [], args));
        
        foreach (var arg in call.Args)
        {
            if (arg is Starred starred)
            {
                BuildUnpack(args, starred.Value, RuntimeFunctions.ListAppend);
            }
            else
            {
                Emit(new Call(RuntimeFunctions.ListAppend, [args, LoadNode(arg)]));
            }
        }

        Emit(new Call(RuntimeFunctions.CreateDict, [], [], kwargs));
        
        foreach (var keyword in call.Keywords)
        {
            if (keyword.Name == null)
            {
                BuildDictUnpack(kwargs, LoadNode(keyword.Value));
            }
            else
            {
                var keyReg = LoadValue(keyword.Name, true);
                var valueReg = LoadNode(keyword.Value);
                Emit(new Call(RuntimeFunctions.DictSetItem, [kwargs, keyReg, valueReg]));
            }
        }
    }
    
    public IRegister BuildCall(Parsing.Call callNode, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        
        var args = new VirtualRegister();
        var kwargs = new VirtualRegister();
        
        if (callNode.Func is Name name)
        {
            LoadCallArguments(callNode, args, kwargs);
            var callable = LoadSymbol(name.Id);
            Emit(new Call(RuntimeFunctions.Call, [callable, args, kwargs], result));
        }
        // Method call
        else if (callNode.Func is Parsing.Attribute attr)
        {
            LoadCallArguments(callNode, args, kwargs);
            //TODO: Need to distinguish between user defined and builtin calls here as well?
            // In case of modules it's not a "method" but whatever
            var method = LoadAttribute(attr);
            Emit(new Call(RuntimeFunctions.Call, [method, args, kwargs], result));
        }
        else
        {
            //TODO:!!! This can't happen?
            LoadCallArguments(callNode, args, kwargs);
            var callable = LoadNode(callNode.Func);
            Emit(new Call(RuntimeFunctions.Call, [callable, args, kwargs], result));
        }

        return result;
    }

    public IRegister LoadNode(Node node, IRegister? destination = null)
    {
        destination ??= new VirtualRegister();
        var loadReg = destination;
        switch (node)
        {
            case Name name:
                loadReg = LoadSymbol(name.Id, loadReg);
                break;
            case AugAssign augAssign:
                loadReg = LoadBinOp(augAssign.Operator, augAssign.Target, augAssign.Value, loadReg);
                break;
            case BinaryExpr binOp:
                loadReg = LoadBinOp(binOp.Operator, binOp.Left, binOp.Right, loadReg);
                break;
            case UnaryExpr unaryOp:
                loadReg = LoadUnaryOp(unaryOp, loadReg);
                break;
            case BooleanExpr boolOp:
                loadReg = LoadBoolOp(boolOp, loadReg);
                break;
            case Compare compare:
                loadReg = BuildCompare(compare, loadReg);
                break;
            case IfExpression ifExpr:
                loadReg = BuildIfExpression(ifExpr, loadReg);
                break;
            case IntLiteral intLiteral:
                Emit(new Box(loadReg, intLiteral.Value));
                break;
            case FloatLiteral floatLiteral:
                Emit(new Box(loadReg, floatLiteral.Value));
                break;
            case BoolLiteral boolLiteral:
                Emit(new Box(loadReg, boolLiteral.Value));
                break;
            case StringLiteral stringLiteral:
                Emit(new Box(loadReg, stringLiteral.Value));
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
            case Slice slice:
                loadReg = LoadSlice(slice, loadReg);
                break;
            case NoneLiteral:
                Emit(new Load(loadReg, AssemblyEmitter.NoneObject, PyType.None));
                break;
            // case Starred starred:
                // BuildUnpack();
            default:
                throw new NotImplementedException();
        }
        return loadReg;
    }

    private IRegister LoadSlice(Slice slice, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        var start = LoadNode(slice.Start);
        var stop = LoadNode(slice.Stop);
        var step = LoadNode(slice.Step);
        Emit(new Call(RuntimeFunctions.CreateSlice, [], [start, stop, step], result));
        return result;
    }

    private IRegister LoadAttribute(Parsing.Attribute attribute, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        var target = LoadNode(attribute.Value);
        var attrName = LoadValue(attribute.Attr, true);
        Emit(new Call(RuntimeFunctions.GetAttribute, [target, attrName], result));
        return result;
    }

    private IRegister LoadList(ListLiteral listNode, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateList, [], [], result));
        foreach (var item in listNode.Elements)
        {
            if (item is Starred starred)
            {
                BuildUnpack(result, starred.Value, RuntimeFunctions.ListAppend);
            }
            else
            {
                var itemReg = LoadNode(item);
                Emit(new Call(RuntimeFunctions.ListAppend, [result, itemReg]));
            }
        }
        return result;
    }

    private IRegister LoadTuple(TupleLiteral tupleNode, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        var argRegs = LoadNodes(tupleNode.Elements);
        Emit(new Call(RuntimeFunctions.CreateTuple, [], argRegs, result));
        return result;
    }

    private IRegister LoadDict(DictLiteral dictNode, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateDict, [], [], result));
        for (var i = 0; i < dictNode.Keys.Count; i++)
        {
            if (dictNode.Keys[i] == null)
            {
                BuildDictUnpack(result, LoadNode(dictNode.Values[i]));
            }
            else
            {
                var keyReg = LoadNode(dictNode.Keys[i]!);
                var valueReg = LoadNode(dictNode.Values[i]);
                Emit(new Call(RuntimeFunctions.DictSetItem, [result, keyReg, valueReg]));
            }
        }
        return result;
    }

    private IRegister LoadSet(SetLiteral setNode, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        Emit(new Call(RuntimeFunctions.CreateSet, [], [], result));
        foreach (var item in setNode.Elements)
        {
            if (item is Starred starred)
            {
                BuildUnpack(result, starred.Value, RuntimeFunctions.SetAdd);
            }
            else
            {
                var itemReg = LoadNode(item);
                Emit(new Call(RuntimeFunctions.SetAdd, [result, itemReg]));
            }
        }
        return result;
    }

    private IRegister LoadSubscript(Subscript subscript, IRegister? result = null)
    {
        result ??= new VirtualRegister();

        var target = LoadNode(subscript.Value);
        if (subscript.Slice is Slice slice)
        {
            var start = LoadNode(slice.Start);
            var stop = LoadNode(slice.Stop);
            var step = LoadNode(slice.Step);
            var sliceReg = new VirtualRegister();
            Emit(new Call(RuntimeFunctions.CreateSlice, [], [start, stop, step], sliceReg));
            Emit(new Call(RuntimeFunctions.GetSlice, [target, sliceReg], result));
        }
        else
        {
            var index = LoadNode(subscript.Slice);
            Emit(new Call(RuntimeFunctions.GetItem, [target, index], result));
        }
        return result;
    }

    private IRegister LoadBoolOp(BooleanExpr boolOp, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        
        var endBlock = new BasicBlock(Context.GetNewLocalLabel(), [result]);
        var rightBlock = new BasicBlock(Context.GetNewLocalLabel());

        var left = LoadNode(boolOp.Left);
        var boolReg = LoadCall(RuntimeFunctions.ConvertToBool, [left]);
        
        if (boolOp.Operator == BooleanOperator.Or)
        {
            Emit(new Brif(boolReg, new BasicBlockOperand(endBlock, [left]), new BasicBlockOperand(rightBlock)));
        }
        else if (boolOp.Operator == BooleanOperator.And)
        {
            Emit(new Brif(boolReg, new BasicBlockOperand(rightBlock), new BasicBlockOperand(endBlock, [left])));
        }
        
        CloseCurrentBlock();
        SetCurrentBlock(rightBlock);
        var right = LoadNode(boolOp.Right);
        Emit(new Br(new BasicBlockOperand(endBlock, [right])));
        CloseCurrentBlock();
        SetCurrentBlock(endBlock);
        return result;
    }

    private IRegister LoadUnaryOp(UnaryExpr unaryOp, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        var value = LoadNode(unaryOp.Operand);
        
        switch (unaryOp.Operator)
        {
            // -
            case UnaryOperator.USub:
                Emit(new Neg(result, value));
                break;
            // +
            case UnaryOperator.UAdd:
                //TODO:?
                // The unary + (plus) operator yields its numeric argument unchanged
                break;
            // not
            case UnaryOperator.Not:
                Emit(new Not(result, value));
                break;
            // ~
            case UnaryOperator.Invert:
                Emit(new Invert(result, value));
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

    public IRegister LoadBinOp(BinaryOperator binOp, Node leftNode, Node rightNode, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        
        var leftReg = LoadNode(leftNode);
        var rightReg = LoadNode(rightNode);

        switch (binOp)
        {
            case BinaryOperator.Add:
                Emit(new Add(result, leftReg, rightReg));
                break;
            case BinaryOperator.Sub:
                Emit(new Sub(result, leftReg, rightReg));
                break;
            case BinaryOperator.Mult:
                Emit(new Mult(result, leftReg, rightReg));
                break;
            case BinaryOperator.Div:
                Emit(new Div(result, leftReg, rightReg));
                break;
            case BinaryOperator.FloorDiv:
                Emit(new FloorDiv(result, leftReg, rightReg));
                break;
            case BinaryOperator.Mod:
                Emit(new Mod(result, leftReg, rightReg));
                break;
            case BinaryOperator.Pow:
                Emit(new Pow(result, leftReg, rightReg));
                break;
            case BinaryOperator.MatMult:
                throw new NotImplementedException();
                break;
            case BinaryOperator.BitAnd:
                Emit(new BitAnd(result, leftReg, rightReg));
                break;
            case BinaryOperator.BitOr:
                Emit(new BitOr(result, leftReg, rightReg));
                break;
            case BinaryOperator.BitXor:
                Emit(new BitXor(result, leftReg, rightReg));
                break;
            case BinaryOperator.LShift:
                Emit(new Lshift(result, leftReg, rightReg));
                break;
            case BinaryOperator.RShift:
                Emit(new Rshift(result, leftReg, rightReg));
                break;
            default:
                throw new NotImplementedException();
        }
        return result;
    }
    
    public IRegister LoadSymbol(string name, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        if (!Scope.TryGetSymbol(name, out var symbol))
        {
            // NOTE: Global symbols are dynamic, name might not be bound, but still be valid.
            // This is also the branch that builtin symbols would hit.
            Emit(new LoadGlobal(result, name));
            return result;
        }
        LoadSymbol(symbol, result);
        return result;
    }
    
    public IRegister LoadSymbol(Symbol symbol, IRegister? result = null)
    {
        result ??= new VirtualRegister();
        switch (symbol.Storage)
        {
            case SymbolStorage.Local:
                Emit(new Load(result, symbol, PyType.Unknown));
                break;
            case SymbolStorage.Global:
                Emit(new LoadGlobal(result, symbol.Name));
                break;
            case SymbolStorage.Cell:
                Emit(new LoadCell(result, symbol.Name));
                break;
            case SymbolStorage.Class:
                Emit(new LoadClassAttr(result, Context.CurrentClass, symbol.Name));
                break;
        }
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
        var reg = LoadNode(node);
        EmitStore(symbol, reg);
        return symbol;
    }

    private void EmitStore(Symbol symbol, IRegister reg, PyType type = PyType.Unknown)
    {
        switch (symbol.Storage)
        {
            case SymbolStorage.Local:
                Emit(new Store(symbol.Name, reg, type));
                break;
            case SymbolStorage.Global:
                Emit(new StoreGlobal(symbol.Name, reg));
                break;
            case SymbolStorage.Cell:
                Emit(new StoreCell(symbol.Name, reg));
                break;
            case SymbolStorage.Class:
                Emit(new StoreClassAttr(symbol.Name, Context.CurrentClass, reg));
                break;
        }
    }
    
    public void PrintBlocks()
    {
        foreach (var block in _cfg.LayoutBlocks())
        {
            block.Print();
            Debug.WriteLine("Predecessors:");
            foreach (var pbb in block.Predecessors)
            {
                Debug.WriteLine($"    {pbb}");
            }
            Debug.WriteLine("Successors:");
            foreach (var sbb in block.Successors)
            {
                Debug.WriteLine($"    {sbb}");
            }
            Debug.Write("\n");
        }
    }
    
    [Conditional("DEBUG")]
    public void Print()
    {
        Debug.WriteLine($"define {Name} {{");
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
        Debug.WriteLine("}");
        Debug.Write("\n");
    }
}