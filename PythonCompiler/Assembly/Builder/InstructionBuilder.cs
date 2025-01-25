using PythonCompiler.PythonAst;
using Tuple = PythonCompiler.PythonAst.Tuple;

namespace PythonCompiler.Assembly;

public partial class Builder
{
    public Builder(Scope? scope = null)
    {
        Scope = scope ?? new Scope();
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

    public string GetNewLocalLabelName()
    {
        return $".L{_generatedLocalLabelCounter++}";
    }
    
    public Tuple<Register, Register> LoadCompareValues(Compare compare)
    {
        var leftReg = Scope.ReserveNextRegister();
        LoadNode(compare.Left, leftReg, out var type1);
        var rightReg = Scope.ReserveNextRegister();
        LoadNode(compare.Comparators[0], rightReg, out var type2);
        return new Tuple<Register, Register>(leftReg, rightReg);
    }
    
    public void LoadCompare(Compare compare, Register register)
    {
        //TODO:
        // var leftReg = LoadNodeValue(compare.Left);
        // var rightReg = LoadNodeValue(compare.Comparators[0]);
    }

    public void AddInstructions(List<Node> nodes)
    {
        foreach (var node in nodes)
        {
            AddInstruction(node);
        }
    }

    public void AddInstruction(Node node)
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
                GenReturn(ret);
                break;
            // case FunctionDef functionDef:
            //     AddInstructions(functionDef);
            //     break;
            default:
                throw new NotImplementedException();
        }
    }
    
    // public void AddInstructions(FunctionDef functionDef)
    // {
    //     var builder = new InstructionBuilder(functionDef.Name, Scope);
    //     builder.BeginStackFrame();
    //     builder.AddInstructions(functionDef.Body);
    //     builder.EndStackFrame();
    //     
    //     Instructions.InsertRange(0, builder.Instructions);
    // }

    public void AssignListItem(Node value, string listName, int index)
    {
        switch (value)
        {
            case Constant constant:
                if (constant.TryGetIntValue(out int intVal))
                {
                    StoreListItem(index, intVal, listName);
                }
                //TODO: Other types
                break;
            case Subscript subscript:
                if (subscript.Value.TryGetNameValue(out var sourceList) && subscript.Slice.TryGetIntValue(out var sourceIndex))
                {
                    var targetAddr = Scope.GetListItem(listName, index).Address;
                    var sourceAddr = Scope.GetListItem(sourceList, sourceIndex).Address;
                    var reg = LoadVariable(sourceAddr);
                    Lines.Add(new Instructions.Mov(targetAddr, reg));
                    Scope.FreeRegister(reg);
                }
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void AssignVariable(Node value, string targetName)
    {
        switch (value)
        {
            case Constant constant:
                if (constant.TryGetIntValue(out int intVal))
                {
                    StoreVariable(intVal, targetName);
                }
                else if (constant.TryGetStringValue(out string str))
                {
                    StoreString(str, targetName);
                }
                else if(constant.TryGetBoolValue(out bool boolVal))
                {
                    StoreVariable(boolVal, targetName);
                }
                else
                {
                    throw new NotImplementedException();
                }
                break;
            case Name name:
                // TODO: Should copy instead
                var srcAddress = Scope.GetVariable(name.Id).Address;
                StoreVariable(srcAddress, targetName);
                break;
            case UnaryOp unaryOp:
                AddInstructions(unaryOp, targetName);
                break;
            case BoolOp boolOp:
                // AddInstructions(boolOp, targetName);
                break;
            case BinOp binOp:
                var resultReg = AddInstructions(binOp, targetName);
                Scope.FreeRegister(resultReg);
                break;
            case Call call:
                GenCall(call);
                StoreVariable(Registers.Return_RAX, targetName);
                break;
            case List list:
                var values = new List<Tuple<Type, object>>();
                foreach (var node in list.Elements)
                {
                    if (node.TryGetIntValue(out var intItem))
                    {
                        values.Add(new Tuple<Type, object>(typeof(int), intItem));
                    }

                    if (node.TryGetStringValue(out var strItem))
                    {
                        values.Add(new Tuple<Type, object>(typeof(string), strItem));
                    }
                }
                StoreList(values, targetName);
                break;
            case Subscript subscript:
                if (subscript.Value.TryGetNameValue(out var listName) && subscript.Slice.TryGetIntValue(out var index))
                {
                    var addr = Scope.GetListItem(listName, index).Address;
                    StoreVariable(addr, targetName);
                }
                else
                {
                    throw new NotImplementedException();
                }
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void GenAssignment(Assign assignNode)
    {
        //TODO: Is there a case when targets has more items instead of a tuple?
        var targetNode = assignNode.Targets[0];
        if (targetNode is Name nameNode)
        {
            AssignVariable(assignNode.Value, nameNode.Id);
        }
        else if (targetNode is Subscript subscriptNode)
        {
            subscriptNode.Value.TryGetNameValue(out var listName);
            subscriptNode.Slice.TryGetIntValue(out var index);
            AssignListItem(assignNode.Value, listName, index);
        }
        else if(targetNode is Tuple targetTuple)
        {
            if (assignNode.Value is Tuple valueTuple)
            {
                for (var i = 0; i < targetTuple.Elements.Count; i++)
                {
                    var targetName = targetTuple.Elements[i] as Name;
                    var targetValue = valueTuple.Elements[i];
                    AssignVariable(targetValue, targetName.Id);
                }
            }
            else
            {
                foreach (var item in targetTuple.Elements)
                {
                    var targetItem = item as Name;
                    AssignVariable(assignNode.Value, targetItem.Id);
                }
            }
        }
    }

    public Register AddInstructions(BinaryOperator binop, Location left, Location right)
    {
        var leftReg = LoadLocation(left);
        var rightReg = LoadLocation(right);
        
        switch (binop)
        {
            case BinaryOperators.Add:
                Emit(new Instructions.Add(leftReg, rightReg));
                return leftReg;
            case BinaryOperators.Sub:
                Emit(new Instructions.Sub(leftReg, rightReg));
                return leftReg;
            //TODO: Check
            case BinaryOperators.Mult:
                Emit(new Instructions.Imul(leftReg, rightReg));
                return leftReg;
            case BinaryOperators.Div:
                Emit(new Instructions.Mov(Registers.EAX, rightReg));
                Emit(new Instructions.Cdq());
                Emit(new Instructions.Idiv(rightReg));
                return Registers.EAX;
            case BinaryOperators.Mod:
                Emit(new Instructions.Mov(Registers.EAX, leftReg));
                Emit(new Instructions.Cdq());
                Emit(new Instructions.Idiv(rightReg));
                return Registers.EDX;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void GenAugAssignment(AugAssign augAssignNode)
    {
        var targetNode = augAssignNode.Target;
        if (targetNode is Name nameNode)
        {
            var leftReg = LoadVariable(nameNode.Id);
            var rightReg = Scope.ReserveNextRegister();
            LoadNode(augAssignNode.Value, rightReg, out var type);

            var resultReg = AddInstructions((BinaryOperator) augAssignNode.Operation, leftReg, rightReg);
            StoreVariable(resultReg, nameNode.Id);
            Scope.FreeRegister(leftReg);
            Scope.FreeRegister(rightReg);
        }
        else if (targetNode is Subscript subscriptNode)
        {
            subscriptNode.Value.TryGetNameValue(out var listName);
            subscriptNode.Slice.TryGetIntValue(out var index);
            
            var itemAddr = Scope.GetListItem(listName, index).Address;
            var rightReg = Scope.ReserveNextRegister();
            LoadNode(augAssignNode.Value, rightReg, out var type);
            var resultReg = AddInstructions((BinaryOperator)augAssignNode.Operation, itemAddr, rightReg);
            Emit(new Instructions.Mov(itemAddr, resultReg));
            Scope.FreeRegister(rightReg);
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    public Register AddInstructions(UnaryOp unaryOp, string? targetName = null)
    {
        if (unaryOp.TryGetIntValue(out int computedVal))
        {
            var addr = StoreVariable(computedVal, targetName);
            return LoadVariable(addr);
        }
        else
        {
            var resultReg = Scope.ReserveNextRegister();
            LoadUnaryOp(unaryOp, resultReg, out var type);
            StoreVariable(resultReg, targetName);
            return resultReg;
        }
    }

    public Register AddInstructions(BinOp binOpNode, string? targetName = null)
    {
        if (binOpNode.TryGetIntValue(out int computedVal))
        {
            var addr = StoreVariable(computedVal, targetName);
            return LoadVariable(addr);
        }
        else
        {
            var resultReg = Scope.ReserveNextRegister();
            LoadBinOp(binOpNode, resultReg, out var type);
            StoreVariable(resultReg, targetName);
            return resultReg;
        }
    }
    
    // public Register AddInstructions(BoolOp boolOpNode, string? targetName = null)
    // {
    //     if (boolOpNode.TryGetBoolValue(out bool computedVal))
    //     {
    //         var addr = StoreVariable(computedVal, targetName);
    //         return LoadVariable(addr);
    //     }
    //     else
    //     {
    //         var resultReg = LoadBoolOpValue(boolOpNode);
    //         StoreVariable(resultReg, targetName);
    //         return resultReg;
    //     }
    // }
    
    public void LoadBoolOp(BoolOp boolOp, Register register)
    {
        LoadNode(boolOp.Values[0], register, out _);
        for (var i = 1; i < boolOp.Values.Count; i++)
        {
            var reg2 = Scope.ReserveNextRegister();
            LoadNode(boolOp.Values[i], reg2, out _);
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

    //TODO: Remove
    // public Register LoadUnaryOpValue(UnaryOp unaryOp)
    // {
    //     var reg = LoadNodeValue(unaryOp.Operand);
    //     
    //     switch (unaryOp.Operator)
    //     {
    //         case UnaryOperators.USub:
    //             Emit(new Instructions.Neg(reg));
    //             break;
    //         // case UAdd:
    //         //     throw new NotImplementedException();
    //         // case Not:
    //         //     throw new NotImplementedException();
    //         // case Invert:
    //         //     throw new NotImplementedException();
    //         default:
    //             throw new NotImplementedException();
    //     }
    //     return reg;
    // }
    
    public void LoadUnaryOp(UnaryOp unaryOp, Register register, out Type type)
    {
        LoadNode(unaryOp.Operand, register, out type);
        
        switch (unaryOp.Operator)
        {
            case UnaryOperators.USub:
                Emit(new Instructions.Neg(register));
                break;
            // case UAdd:
            //     throw new NotImplementedException();
            case UnaryOperators.Not:
                Emit(new Instructions.Not(register));
                break;
            // case Invert:
            //     throw new NotImplementedException();
            default:
                throw new NotImplementedException();
        }
    }
    
    //TODO: Remove
    // public Register LoadBinOpValue(BinOp binOp)
    // {
    //     var leftReg = LoadNodeValue(binOp.Left);
    //     var rightReg = LoadNodeValue(binOp.Right);
    //     var resultReg = AddInstructions(binOp.Operator, leftReg, rightReg);
    //     Scope.FreeRegister(rightReg);
    //     return resultReg;
    // }
    
    public void LoadBinOp(BinOp binOp, Register register, out Type type)
    {
        //TODO: Is mismatch in types possible?
        LoadNode(binOp.Left, register, out type);
        var rightReg = Scope.ReserveNextRegister();
        LoadNode(binOp.Right, rightReg, out var type2);
        //TODO:
        AddInstructions(binOp.Operator, register, rightReg);
        Scope.FreeRegister(rightReg);
    }
    
    //TODO: Remove
    // public Register LoadBoolOpValue(BoolOp boolOp)
    // {
    //     var reg = LoadNodeValue(boolOp.Values[0]);
    //     for (var i = 1; i < boolOp.Values.Count; i++)
    //     {
    //         var reg2 = LoadNodeValue(boolOp.Values[i]);
    //         switch (boolOp.Operator)
    //         {
    //             case BooleanOperators.And:
    //                 Emit(new Instructions.And(reg, reg2));
    //                 break;
    //             case BooleanOperators.Or:
    //                 Emit(new Instructions.Or(reg, reg2));
    //                 break;
    //         }
    //         Scope.FreeRegister(reg2);
    //     }
    //     return reg;
    // }

    public void LoadNode(Node node, Register register, out Type type)
    {
        //TODO: Remove
        type = null;
        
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
                    Emit(new Instructions.Mov(register, strAddr));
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
                    // var resultReg = LoadBinOpValue(binOp);
                    // StoreVariable(resultReg, targetName);
                    // return resultReg;
                    throw new NotImplementedException();
                }
                break;
            case BoolOp boolOp:
                LoadBoolOp(boolOp, register);
                break;
            case UnaryOp unaryOp:
                // return AddInstructions(unaryOp);
                throw new NotImplementedException();
                break;
            case Subscript subscript:
                // if (subscript.Value.TryGetNameValue(out var listName) && subscript.Slice.TryGetIntValue(out var index))
                // {
                //     var addr = Scope.GetListItem(listName, index).Address;
                //     return LoadVariable(addr);
                // }
                // else
                // {
                //     throw new NotImplementedException();
                // }
                throw new NotImplementedException();
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    //TODO: Remove
    // public Register LoadNodeValue(Node node)
    // {
    //     switch (node)
    //     {
    //         case Name name:
    //             return LoadVariable(name.Id);
    //         case Constant constant:
    //             if (constant.TryGetIntValue(out int intVal))
    //             {
    //                 return LoadIntValue(intVal);
    //             }
    //             else if (constant.TryGetStringValue(out string str))
    //             {
    //                 var strAddr = StoreString(str);
    //                 return LoadVariable(strAddr);
    //             }
    //             else if (constant.TryGetBoolValue(out bool boolVal))
    //             {
    //                 return LoadBoolValue(boolVal);
    //             }
    //             else
    //             {
    //                 throw new NotImplementedException();
    //             }
    //         case BinOp binOp:
    //             return AddInstructions(binOp);
    //         case BoolOp boolOp:
    //             return LoadBoolOpValue(boolOp);
    //         case UnaryOp unaryOp:
    //             return AddInstructions(unaryOp);
    //         case Subscript subscript:
    //             if (subscript.Value.TryGetNameValue(out var listName) && subscript.Slice.TryGetIntValue(out var index))
    //             {
    //                 var addr = Scope.GetListItem(listName, index).Address;
    //                 return LoadVariable(addr);
    //             }
    //             else
    //             {
    //                 throw new NotImplementedException();
    //             }
    //             break;
    //         default:
    //             throw new NotImplementedException();
    //     }
    // }
    
    public void GenCall(Call callNode)
    {
        if (callNode.Func is Name name)
        {
            switch (name.Id)
            {
                case "print":
                {
                    //TODO: print all arguments
                    GenPrint(callNode.Args[0]);
                    break;
                }
                default:
                    Emit(new Instructions.Call(name.Id));
                    break;
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }

    public void GenReturn(Return returnNode)
    {
        if (returnNode.Value is IntConstant intConstant)
        {
            Emit(new Instructions.Mov(Registers.Return_RAX, intConstant.IntValue));
        }
        else if (returnNode.Value is BinOp binOp)
        {
            // Emit(new Instructions.Mov(Registers.Return_RAX, LoadBinOp(binOp)));
        }
        else if (returnNode.Value is not NoneConstant)
        {
            throw new NotImplementedException();
        }
    }
    
    public void GenPrint(Node node)
    {
        LoadNode(node, Registers.RDI, out var type);

        if (type == typeof(int))
        {
            Emit(new Instructions.Call(Generator.PrintIntLabel));
        }
        else if(type == typeof(bool))
        {
            Emit(new Instructions.Call(Generator.PrintBoolLabel));
        }
        else
        {
            Emit(new Instructions.Call(Generator.PrintLabel));
        }
    }
    
    public void BeginStackFrame()
    {
        // Save the old base pointer
        Emit(new Instructions.Push(Registers.FramePointer_RBP));
        // Set the new base pointer
        Emit(new Instructions.Mov(Registers.FramePointer_RBP, Registers.StackPointer_RSP));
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
    
    //TODO Later: Proper exit codes.
    public void AddExitInstructions()
    {
        // System call for exit
        Emit(new Instructions.Mov(Registers.Return_RAX, 0x02000001));
        // Exit code 0
        Emit(new Instructions.Xor(Registers.RDI, Registers.RDI));
        // Invoke operating system to exit
        Emit(new Instructions.SysCall());
    }
    
    //TODO: Check if needed for every stack addition
    //     // var int32Size = 4;
    //     // Make room for a 4-byte local variable
    //     // Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, int32Size));
    
    public MemoryLocation StoreVariable(Operand value, string? name = null)
    {
        if (value is ImmediateOperand imm) return StoreVariable(imm.ImmediateValue, name);
        if (value is RegisterOperand reg) return StoreVariable(reg.RegisterValue, name);
        if (value is MemoryOperand mem) return StoreVariable(mem.AddressValue, name);
        throw new ArgumentException();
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
    
    public MemoryLocation StoreString(string str, string? name = null)
    {
        var strConst = Generator.AddStringConstant(str, name);
        var strVar = new Variable(strConst.Name, typeof(string), strConst.Address);
        Scope.AddVariable(strVar);
        return strConst.Address;
    }
    
    public MemoryLocation StoreListItem(int index, int value, string name)
    {
        var address = Scope.AddNewListItem(index, typeof(int), name).Address;
        Emit(new Instructions.Mov(address, value));
        return address;
    }
    
    public MemoryLocation StoreListItem(int index, char value, string name)
    {
        var address = Scope.AddNewListItem(index, typeof(char), name).Address;
        Emit(new Instructions.Mov(address, value));
        return address;
    }
    
    public MemoryLocation StoreVariable(bool value, string? name = null)
    {
        if (name != null && Scope.VariableExists(name))
        {
            var addr = Scope.GetVariable(name).Address;
            Emit(new Instructions.Mov(addr, value ? 1 : 0));
            return addr;
        }
        else
        {
            var address = Scope.AddNewVariable(typeof(bool), name).Address;
            Emit(new Instructions.Mov(address, value ? 1 : 0));
            return address;
        }
    }
    
    public MemoryLocation StoreVariable(int value, string? name = null)
    {
        if (name != null && Scope.VariableExists(name))
        {
            var addr = Scope.GetVariable(name).Address;
            Emit(new Instructions.Mov(addr, value));
            return addr;
        }
        else
        {
            var address = Scope.AddNewVariable(typeof(int), name).Address;
            Emit(new Instructions.Mov(address, value));
            return address;
        }
    }
    
    //TODO: Check
    public MemoryLocation StoreVariable(Register register, string? name = null)
    {
        if (name != null && Scope.VariableExists(name))
        {
            var addr = Scope.GetVariable(name).Address;
            Emit(new Instructions.Mov(addr, register));
            return addr;
        }
        else
        {
            var address = Scope.AddNewVariable(typeof(int), name).Address;
            Emit(new Instructions.Mov(address, register));
            return address;
        }
    }
    
    public MemoryLocation StoreVariable(MemoryLocation srcAddress, string? name = null)
    {
        if (name != null && Scope.VariableExists(name))
        {
            //TODO: Check types
            // var srcVariable = Scope.GetVariable(srcAddress);
            // TODO: Type info by searching for srcAddr in scope?
            var address = Scope.GetVariable(name).Address;
            var reg = Scope.ReserveNextRegister();
            Emit(new Instructions.Mov(reg, srcAddress));
            Emit(new Instructions.Mov(address, reg));
            Scope.FreeRegister(reg);
            return address;
        }
        else
        {
            var srcVariable = Scope.GetVariable(srcAddress);
            // TODO: Type info by searching for srcAddr in scope?
            var address = Scope.AddNewVariable(srcVariable.Type, name).Address;
            var reg = Scope.ReserveNextRegister();
            Emit(new Instructions.Mov(reg, srcAddress));
            Emit(new Instructions.Mov(address, reg));
            Scope.FreeRegister(reg);
            return address;
        }
    }
    
    // NOTE: Free after call
    public Register LoadVariable(string name)
    {
        var address = Scope.GetVariable(name).Address;
        return LoadVariable(address);
    }
    
    // NOTE: Free after call
    public Register LoadVariable(MemoryLocation srcAddress)
    {
        var register = Scope.ReserveNextRegister();
        Emit(new Instructions.Mov(register, srcAddress));
        return register;
    }
    
    // NOTE: Free after call
    public Register LoadIntValue(int value)
    {
        var register = Scope.ReserveNextRegister();
        Emit(new Instructions.Mov(register, value));
        return register;
    }
    
    public Register LoadBoolValue(bool value)
    {
        var register = Scope.ReserveNextRegister();
        Emit(new Instructions.Mov(register, value ? 1 : 0));
        return register;
    }
    
    public Register LoadLocation(Location location)
    {
        if (location is Register reg) return reg;
        return LoadVariable(location as MemoryLocation);
    }
}