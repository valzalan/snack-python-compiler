using PythonCompiler.PythonAst;
using Tuple = PythonCompiler.PythonAst.Tuple;

namespace PythonCompiler.Assembly;

public partial class Builder
{
    public Builder(Label label, Scope? scope = null)
    {
        Label = label;
        Scope = scope ?? new Scope();
    }

    public Builder(string name, Scope? scope = null)
    {
        Label = new Label(name);
        Scope = scope ?? new Scope();
    }
    
    public Label Label;
    
    public List<Subroutine> Subroutines = [];

    public List<Subroutine> ConvertToSubroutines()
    {
        var result = new List<Subroutine>();
        result.Add(new Subroutine(this));
        result.AddRange(Subroutines);
        return result;
    }

    public void Emit(Instruction instruction)
    {
        Lines.Add(instruction);
    }

    public void Emit(Label label)
    {
        Lines.Add(label);
    }
    
    public void SaveRegisters(List<Register> registers)
    {
        foreach (var register in registers)
        {
            Emit(new Instructions.Push(register));
        }
    }

    public void RestoreRegisters(List<Register> registers)
    {
        foreach (var register in registers)
        {
            Emit(new Instructions.Pop(register));
        }
    }

    public void ResetRegisters(List<Register> registers)
    {
        foreach (var register in registers)
        {
            Emit(new Instructions.Xor(register, register));
        }
    }
    
    public void CallFunction(string name, int stackAlignment)
    {
        Emit(new Instructions.Sub(Registers.StackPointer_RSP, stackAlignment));
        Emit(new Instructions.Call(name));
        Emit(new Instructions.Add(Registers.StackPointer_RSP, stackAlignment));
    }
    
    public Scope Scope;
    
    public List<SourceLine> Lines = [];
    
    private int _generatedLocalLabelCounter;

    public LocalLabel GetNewLocalLabel()
    {
        return new LocalLabel($".L{_generatedLocalLabelCounter++}");
    }

    //TODO: Rename GenStatementList?
    public void Generate(List<Node> nodes)
    {
        nodes.Where(node => node is not FunctionDef).ToList().ForEach(Generate);
        nodes.Where(node => node is FunctionDef).ToList().ForEach(Generate);
    }

    //TODO: Rename GenStatement?
    public void Generate(Node node)
    {
        var target = node;
        if (node is Expr expr) target = expr.Value;
        
        switch (target)
        {
            case Call call:
                GenCall(call);
                break;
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
            case Return ret:
                LoadNode(ret.Value, Registers.RAX, out _);
                break;
            case Break _:
                Emit(new Instructions.Jump(CurrentLoopEndLabel));
                break;
            case Continue _:
                Emit(new Instructions.Jump(CurrentNextLoopLabel));
                break;
            case FunctionDef functionDef:
                GenFunction(functionDef);
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void GenFunction(FunctionDef functionDef)
    {
        var builder = new Builder(functionDef.Name, Scope);
        var argCount = functionDef.Args.Args.Count;
        //TODO: Arg types!
        for (var i = 0; i < Math.Min(argCount, 6); i++)
        {
            var arg = functionDef.Args.Args[i];
            var variable = builder.Scope.SetVariable(typeof(int), arg.Name);
            var reg = Registers.GetArgRegister(i);
            builder.Emit(new Instructions.Mov(variable.Address, reg));
        }
        
        for (var i = argCount - 1; i >= 6; i--)
        {
            var arg = functionDef.Args.Args[i];
            var size = Scope.OffsetSize.Bytes;
            // Take RBP being pushed to stack also into account
            var offset = size + size * (argCount - i);
            var srcAddr = new MemoryLocation(Registers.FramePointer_RBP, offset);
            builder.Scope.AddVariable(arg.Name, typeof(int), srcAddr);
        }
        
        builder.Generate(functionDef.Body);
        builder.PrependPrologue();
        builder.EndStackFrame();
        Subroutines.AddRange(builder.ConvertToSubroutines());
    }

    public void AssignListItem(Node node, string listName, int index)
    {
        switch (node)
        {
            case Constant constant:
                if (constant.TryComputeValue(out var value, out var type))
                {
                    StoreListItem(index, value, type, listName);
                }
                break;
            case Subscript subscript:
                if (subscript.TryGetNameAndIndex(out var sourceList, out var sourceIndex))
                {
                    var targetAddr = Scope.GetListItem(listName, index).Address;
                    var sourceAddr = Scope.GetListItem(sourceList, sourceIndex).Address;
                    var reg = Scope.ReserveNextRegister();
                    Emit(new Instructions.Mov(reg, sourceAddr));
                    Emit(new Instructions.Mov(targetAddr, reg));
                    Scope.FreeRegister(reg);
                }
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void GenAssignment(Assign node)
    {
        //TODO: Is there a case when targets has more items instead of a tuple?
        var targetNode = node.Targets[0];
        if (targetNode is Name nameNode)
        {
            if (node.Value is List list)
            {
                var values = new List<Tuple<Type, object>>();
                foreach (var item in list.Elements)
                {
                    if (item.TryComputeValue(out var itemVal, out var itemType))
                    {
                        values.Add(new Tuple<Type, object>(itemType, itemVal));
                    }
                }
                StoreList(values, nameNode.Id);
            }
            else
            {
                StoreValue(node.Value, nameNode.Id);
            }
        }
        else if (targetNode.TryGetNameAndIndex(out var listName, out var index))
        {
            AssignListItem(node.Value, listName, index);
        }
        else if(targetNode is Tuple targetTuple)
        {
            if (node.Value is Tuple valueTuple)
            {
                for (var i = 0; i < targetTuple.Elements.Count; i++)
                {
                    var targetName = targetTuple.Elements[i] as Name;
                    StoreValue(valueTuple.Elements[i], targetName.Id);
                }
            }
            else
            {
                foreach (var item in targetTuple.Elements)
                {
                    var targetItem = item as Name;
                    StoreValue(node.Value, targetItem.Id);
                }
            }
        }
    }

    public Register GenBinOp(BinaryOperator binop, Location left, Location right)
    {
        var leftReg = LoadLocationIfMemory(left);
        var rightReg = LoadLocationIfMemory(right);
        
        switch (binop)
        {
            case BinaryOperators.Add:
                Emit(new Instructions.Add(leftReg, rightReg));
                return leftReg;
            case BinaryOperators.Sub:
                Emit(new Instructions.Sub(leftReg, rightReg));
                return leftReg;
            case BinaryOperators.Mult:
                Emit(new Instructions.Imul(leftReg, rightReg));
                return leftReg;
            case BinaryOperators.Div:
                Emit(new Instructions.Mov(Registers.RAX, leftReg));
                Emit(new Instructions.Cdq());
                Emit(new Instructions.Idiv(rightReg));
                return Registers.RAX;
            case BinaryOperators.Mod:
                Emit(new Instructions.Mov(Registers.RAX, leftReg));
                Emit(new Instructions.Cdq());
                Emit(new Instructions.Idiv(rightReg));
                return Registers.RDX;
            case BinaryOperators.Pow:
                Emit(new Instructions.Mov(Registers.RDI, leftReg));
                Emit(new Instructions.Mov(Registers.RSI, rightReg));
                Emit(new Instructions.Call(Generator.PowerLabel));
                return Registers.RAX;
            //TODO: Check
            case BinaryOperators.FloorDiv:
                Emit(new Instructions.Mov(Registers.RAX, leftReg));
                Emit(new Instructions.Cdq());
                Emit(new Instructions.Idiv(rightReg));
                return Registers.RAX;
            case BinaryOperators.MatMult:
                throw new NotImplementedException();
            case BinaryOperators.BitAnd:
                Emit(new Instructions.And(leftReg, rightReg));
                return leftReg;
            case BinaryOperators.BitOr:
                Emit(new Instructions.Or(leftReg, rightReg));
                return leftReg;
            case BinaryOperators.BitXor:
                Emit(new Instructions.Xor(leftReg, rightReg));
                return leftReg;
            case BinaryOperators.LShift:
                Emit(new Instructions.Mov(Registers.RCX, rightReg));
                Emit(new Instructions.Sal(leftReg));
                Emit(new Instructions.Mov(rightReg, leftReg));
                return rightReg;
            case BinaryOperators.RShift:
                Emit(new Instructions.Mov(Registers.RCX, rightReg));
                Emit(new Instructions.Sar(leftReg));
                Emit(new Instructions.Mov(rightReg, leftReg));
                return rightReg;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void GenAugAssignment(AugAssign node)
    {
        var targetNode = node.Target;
        var op = node.Operation;
        
        if (targetNode is Name nameNode)
        {
            var leftReg = Scope.ReserveNextRegister();
            var address = Scope.GetVariable(nameNode.Id).Address;
            Emit(new Instructions.Mov(leftReg, address));
            
            var rightReg = Scope.ReserveNextRegister();
            LoadNode(node.Value, rightReg, out var type);
            var resultReg = GenBinOp(op, leftReg, rightReg);
            SetVariable(resultReg, type, nameNode.Id);
            
            Scope.FreeRegister(leftReg);
            Scope.FreeRegister(rightReg);
        }
        else if (targetNode.TryGetNameAndIndex(out var listName, out var index))
        {
            var itemAddr = Scope.GetListItem(listName, index).Address;
            var rightReg = Scope.ReserveNextRegister();
            
            LoadNode(node.Value, rightReg, out _);
            var resultReg = GenBinOp(op, itemAddr, rightReg);
            Emit(new Instructions.Mov(itemAddr, resultReg));
            
            Scope.FreeRegister(rightReg);
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    public void LoadBoolOp(BoolOp boolOp, Register register, out Type type)
    {
        LoadNode(boolOp.Values[0], register, out type);
        for (var i = 1; i < boolOp.Values.Count; i++)
        {
            var reg2 = Scope.ReserveNextRegister();
            LoadNode(boolOp.Values[i], reg2, out type);
            switch (boolOp.Operator)
            {
                case BooleanOperators.And:
                    Emit(new Instructions.And(register, reg2));
                    break;
                case BooleanOperators.Or:
                    Emit(new Instructions.Or(register, reg2));
                    break;
            }
            Scope.FreeRegister(reg2);
        }
    }
    
    public void LoadUnaryOp(UnaryOp unaryOp, Register register, out Type type)
    {
        LoadNode(unaryOp.Operand, register, out type);
        
        switch (unaryOp.Operator)
        {
            case UnaryOperators.USub:
                Emit(new Instructions.Neg(register));
                break;
            case UnaryOperators.UAdd:
                var tempReg = Scope.ReserveNextRegister();
                Emit(new Instructions.Mov(tempReg, register));
                Emit(new Instructions.Neg(tempReg));
                Emit(new Instructions.CMovNS(register, tempReg));
                break;
            case UnaryOperators.Not:
                Emit(new Instructions.Not(register));
                break;
            case UnaryOperators.Invert:
                Emit(new Instructions.Not(register));
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public void LoadBinOp(BinOp binOp, Register register, out Type type)
    {
        //TODO: Is mismatch in types possible?
        LoadNode(binOp.Left, register, out type);
        var rightReg = Scope.ReserveNextRegister();
        LoadNode(binOp.Right, rightReg, out var type2);
        
        //TODO:
        var resultReg = GenBinOp(binOp.Operator, register, rightReg);
        if (!resultReg.Equals(register))
        {
            Emit(new Instructions.Mov(register, resultReg));
            Scope.FreeRegister(resultReg);
        }
        Scope.FreeRegister(rightReg);
    }
    
    //TODO: Use location instead of register?
    //TODO: Rename to LoadExpression?
    //TODO: Add StoreExpression method?
    public void LoadNode(Node node, Register register, out Type type)
    {
        switch (node)
        {
            case Name name:
                var variable = Scope.GetVariable(name.Id);
                Emit(new Instructions.Mov(register, variable.Address));
                type = variable.Type;
                break;
            case Constant constant:
                if (constant.TryGetIntValue(out int intVal))
                {
                    Emit(new Instructions.Mov(register, intVal));
                    type = typeof(int);
                }
                else if (constant.TryGetStringValue(out string str))
                {
                    var strAddr = StoreString(str);
                    Emit(new Instructions.Lea(register, strAddr));
                    type = typeof(string);
                }
                else if (constant.TryGetBoolValue(out bool boolVal))
                {
                    Emit(new Instructions.Mov(register, boolVal ? 1 : 0));
                    type = typeof(bool);
                }
                else
                {
                    throw new NotImplementedException();
                }
                break;
            case BinOp binOp:
                if (binOp.TryGetIntValue(out int computedVal))
                {
                    Emit(new Instructions.Mov(register, computedVal));
                    type = typeof(int);
                }
                else
                {
                    LoadBinOp(binOp, register, out type);
                }
                break;
            case BoolOp boolOp:
                LoadBoolOp(boolOp, register, out type);
                break;
            case UnaryOp unaryOp:
                LoadUnaryOp(unaryOp, register, out type);
                break;
            case Subscript subscript:
                if (subscript.TryGetNameAndIndex(out var listName, out var index))
                {
                    var item = Scope.GetListItem(listName, index);
                    Emit(new Instructions.Mov(register, item.Address));
                    type = item.Type;
                }
                else
                {
                    //TODO:
                    // var name = subscript.Value as Name;
                    // var indexName = subscript.Slice as Name;
                    // var addr = Scope.GetVariable(name.Id).Address;
                    // Emit(new Instructions.Lea(Registers.RAX, addr));
                    // var indexAddr = Scope.GetVariable(indexName.Id).Address;
                    // Emit(new Instructions.Add(Registers.RAX, indexAddr));
                    // Emit(new Instructions.Lea(register, Registers.RAX));
                    // type = typeof(int);
                    
                    // mov eax, [myArray]       ; Load the base address of the array into eax
                    // add eax, 2               ; Add an offset of 2 to access the third element
                    // mov al, [eax]            ; Load the value of the third element into the al register
                    throw new NotImplementedException();
                }
                break;
            case Call call:
                GenCall(call);
                if(!register.Equals(Registers.RAX)) Emit(new Instructions.Mov(register, Registers.RAX));
                type = typeof(int);
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void GenCall(Call callNode)
    {
        if (callNode.Func is Name name)
        {
            switch (name.Id)
            {
                case "print":
                {
                    //TODO: Space instead of newline for multiple args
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
                            LoadNode(callNode.Args[i], reg, out _);
                        }
                        else
                        {
                            var reg = Scope.ReserveNextRegister();
                            LoadNode(callNode.Args[i], reg, out _);
                            Emit(new Instructions.Push(reg));
                            Scope.FreeRegister(reg);
                        }
                    }
                    Emit(new Instructions.Call(name.Id));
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
        LoadNode(node, Registers.RDI, out var type);

        var printLabel = Generator.PrintLabel;
        
        if (type == typeof(int))
        {
            printLabel = Generator.PrintIntLabel;
        }
        else if(type == typeof(bool))
        {
            printLabel = Generator.PrintBoolLabel;
        }
        
        Emit(new Instructions.Call(printLabel));
    }
    
    // NOTE: Call after everything else has been generated to get accurate stack offset
    public void PrependPrologue()
    {
        // Save the old base pointer
        Lines.Insert(0, new Instructions.Push(Registers.FramePointer_RBP));
        // Set the new base pointer
        Lines.Insert(1, new Instructions.Mov(Registers.FramePointer_RBP, Registers.StackPointer_RSP));
        Lines.Insert(2, new Instructions.Sub(Registers.StackPointer_RSP, Math.Abs(Scope.CurrentOffset)));
    }

    public void EndStackFrame()
    {
        // Clean up local variables
        Emit(new Instructions.Mov(Registers.StackPointer_RSP, Registers.FramePointer_RBP));
        // Restore the old base pointer
        Emit(new Instructions.Pop(Registers.FramePointer_RBP));
        // Return
        Emit(new Instructions.Ret());
    }
    
    public void GenExit()
    {
        // System call for exit
        Emit(new Instructions.Mov(Registers.RAX,0x2000001));
        // Exit code 0
        Emit(new Instructions.Xor(Registers.RDI, Registers.RDI));
        // Invoke operating system to exit
        Emit(new Instructions.SysCall());
    }
    
    public MemoryLocation SetVariable(object source, Type type, string? name = null)
    {
        var address = Scope.SetVariable(type, name).Address;
        if (source is Register reg)
        {
            Emit(new Instructions.Mov(address, reg));
        }
        else
        {
            Emit(new Instructions.Mov(address, ConvertValueToInt(source, type)));
        }
        return address;
    }
    
    public void StoreValue(Node node, string name)
    {
        Type type;
        if (node.TryComputeValue(out var value, out type))
        {
            var addr = Scope.SetVariable(type, name).Address;
            Emit(new Instructions.Mov(addr, ConvertValueToInt(value, type)));
        }
        else
        {
            var reg = Scope.ReserveNextRegister();
            LoadNode(node, reg, out type);
            var addr = Scope.SetVariable(type, name).Address;
            Emit(new Instructions.Mov(addr, reg));
            Scope.FreeRegister(reg);
        }
    }
    
    public MemoryLocation StoreString(string str, string? name = null)
    {
        var strConst = Generator.AddStringConstant(str, name);
        Scope.AddVariable(strConst.Name, typeof(string), strConst.Address);
        return strConst.Address;
    }
    
    public MemoryLocation StoreList(List<Tuple<Type, object>> items, string? name = null)
    {
        var variableList = new List<Variable>();
        foreach (var item in items)
        {
            variableList.Add(new Variable { Type = item.Item1 });
        }
        var listVar = Scope.AddNewList(variableList, name);
        
        for(var i = 0; i < items.Count; i++)
        {
            var item = listVar.Items[i];
            if (item.Type == typeof(int))
            {
                Emit(new Instructions.Mov(item.Address, (int) items[i].Item2));
            }
            else if (item.Type == typeof(string))
            {
                item.Address = StoreString((string)items[i].Item2);
            }
        }
        return listVar.Address;
    }
    
    public MemoryLocation StoreListItem(int index, object value, Type type, string name)
    {
        var address = Scope.AddNewListItem(index, type, name).Address;
        Emit(new Instructions.Mov(address, ConvertValueToInt(value, type)));
        return address;
    }
    
    // NOTE: Free after call
    public Register LoadLocationIfMemory(Location location)
    {
        if (location is Register reg) return reg;
        var register = Scope.ReserveNextRegister();
        Emit(new Instructions.Mov(register, location as MemoryLocation));
        return register;
    }
    
    public int ConvertValueToInt(object value, Type type)
    {
        if (type == typeof(bool)) return (bool) value ? 1 : 0;
        return (int)value;
    }
}