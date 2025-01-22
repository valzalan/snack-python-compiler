using PythonCompiler.PythonAst;
using Tuple = PythonCompiler.PythonAst.Tuple;

namespace PythonCompiler.Assembly;

public partial class InstructionBuilder
{
    public InstructionBuilder(string label, Scope? scope = null)
    {
        Scope = scope ?? new Scope();
        Instructions.Add(new Label(label));
    }

    public Scope Scope;
    
    //TODO: Rename
    public List<SourceLine> Instructions = [];
    
    public void AddNewLocalLabel(string name)
    {
        Instructions.Add(new LocalLabel(name));
    }

    private int _generatedLocalLabelCounter;

    public string GetNewLocalLabelName()
    {
        return $".L{_generatedLocalLabelCounter++}";
    }
    
    public Tuple<Register, Register> LoadCompareValues(Compare compare)
    {
        var leftReg = LoadNodeValue(compare.Left);
        var rightReg = LoadNodeValue(compare.Comparators[0]);
        return new Tuple<Register, Register>(leftReg, rightReg);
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
                AddInstructions(call);
                break;
            case Assign assign:
                AddInstructions(assign);
                break;
            case AugAssign augAssign:
                AddInstructions(augAssign);
                break;
            case If ifNode:
                AddInstructions(ifNode);
                break;
            case For forNode:
                AddInstructions(forNode);
                break;
            case While whileNode:
                AddInstructions(whileNode);
                break;
            case Return ret:
                AddInstructions(ret);
                break;
            case FunctionDef functionDef:
                AddInstructions(functionDef);
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void AddInstructions(FunctionDef functionDef)
    {
        var builder = new InstructionBuilder(functionDef.Name, Scope);
        builder.BeginStackFrame();
        builder.AddInstructions(functionDef.Body);
        builder.EndStackFrame();
        
        Instructions.InsertRange(0, builder.Instructions);
    }

    public void AssignListItem(Node value, string listName, int index)
    {
        switch (value)
        {
            case Constant constant:
                if (constant.TryGetIntValue(out int intVal))
                {
                    StoreListItem(index, intVal, listName);
                }
                break;
            case Subscript subscript:
                if (subscript.Value.TryGetNameValue(out var sourceList) && subscript.Slice.TryGetIntValue(out var sourceIndex))
                {
                    var targetAddr = Scope.GetListItem(listName, index).Address;
                    var sourceAddr = Scope.GetListItem(sourceList, sourceIndex).Address;
                    var reg = LoadVariable(sourceAddr);
                    Instructions.Add(new Instructions.Mov(targetAddr, reg));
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
            case BinOp binOp:
                var resultReg = AddInstructions(binOp, targetName);
                Scope.FreeRegister(resultReg);
                break;
            case Call call:
                AddInstructions(call);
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
    
    public void AddInstructions(Assign assignNode)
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
    
    //TODO: Simplify
    public void AddInstructions(AugAssign augAssignNode)
    {
        var targetNode = augAssignNode.Target;
        if (targetNode is Name nameNode)
        {
            var binop = augAssignNode.Operation as BinaryOperator;
            var leftReg = LoadVariable(nameNode.Id);
            var rightReg = LoadNodeValue(augAssignNode.Value);
           
            switch (binop)
            {
                case BinaryOperators.Add:
                    Instructions.Add(new Instructions.Add(leftReg, rightReg));
                    StoreVariable(leftReg, nameNode.Id);
                    break;
                case BinaryOperators.Sub:
                    Instructions.Add(new Instructions.Sub(leftReg, rightReg));
                    StoreVariable(leftReg, nameNode.Id);
                    break;
                case BinaryOperators.Mult:
                    Instructions.Add(new Instructions.Imul(leftReg, rightReg));
                    StoreVariable(leftReg, nameNode.Id);
                    break;
                case BinaryOperators.Div:
                    Instructions.Add(new Instructions.Mov(Registers.EAX, leftReg));
                    Instructions.Add(new Instructions.Cdq());
                    Instructions.Add(new Instructions.Idiv(rightReg));
                    StoreVariable(Registers.EAX, nameNode.Id);
                    break;
                case BinaryOperators.Mod:
                    Instructions.Add(new Instructions.Mov(Registers.EAX, leftReg));
                    Instructions.Add(new Instructions.Cdq());
                    Instructions.Add(new Instructions.Idiv(rightReg));
                    StoreVariable(Registers.EDX, nameNode.Id);
                    break;
                default:
                    throw new NotImplementedException();
            }
            Scope.FreeRegister(leftReg);
            Scope.FreeRegister(rightReg);
        }
        else if (targetNode is Subscript subscriptNode)
        {
            subscriptNode.Value.TryGetNameValue(out var listName);
            subscriptNode.Slice.TryGetIntValue(out var index);
            
            var binop = augAssignNode.Operation as BinaryOperator;
            var itemAddr = Scope.GetListItem(listName, index).Address;
            var rightReg = LoadNodeValue(augAssignNode.Value);
           
            switch (binop)
            {
                case BinaryOperators.Add:
                    Instructions.Add(new Instructions.Add(itemAddr, rightReg));
                    break;
                case BinaryOperators.Sub:
                    Instructions.Add(new Instructions.Sub(itemAddr, rightReg));
                    break;
                //TODO: Check
                case BinaryOperators.Mult:
                    var leftReg = LoadVariable(itemAddr);
                    Instructions.Add(new Instructions.Imul(leftReg, rightReg));
                    Instructions.Add(new Instructions.Mov(itemAddr, leftReg));
                    Scope.FreeRegister(leftReg);
                    break;
                case BinaryOperators.Div:
                    Instructions.Add(new Instructions.Mov(Registers.EAX, itemAddr));
                    Instructions.Add(new Instructions.Cdq());
                    Instructions.Add(new Instructions.Idiv(rightReg));
                    Scope.FreeRegister(rightReg);
                    Instructions.Add(new Instructions.Mov(itemAddr, Registers.EAX));
                    break;
                case BinaryOperators.Mod:
                    Instructions.Add(new Instructions.Mov(Registers.EAX, itemAddr));
                    Instructions.Add(new Instructions.Cdq());
                    Instructions.Add(new Instructions.Idiv(rightReg));
                    Scope.FreeRegister(rightReg);
                    Instructions.Add(new Instructions.Mov(itemAddr, Registers.EDX));
                    break;
                default:
                    throw new NotImplementedException();
            }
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
            var resultReg = LoadUnaryOpValue(unaryOp);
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
            var resultReg = LoadBinOpValue(binOpNode);
            StoreVariable(resultReg, targetName);
            return resultReg;
        }
    }

    public Register LoadUnaryOpValue(UnaryOp unaryOp)
    {
        var reg = LoadNodeValue(unaryOp.Operand);
        
        switch (unaryOp.Operator)
        {
            case UnaryOperators.USub:
                Instructions.Add(new Instructions.Neg(reg));
                break;
            // case UAdd:
            //     throw new NotImplementedException();
            // case Not:
            //     throw new NotImplementedException();
            // case Invert:
            //     throw new NotImplementedException();
            default:
                throw new NotImplementedException();
        }
        return reg;
    }
    
    public Register LoadBinOpValue(BinOp binOp)
    {
        var leftReg = LoadNodeValue(binOp.Left);
        var rightReg = LoadNodeValue(binOp.Right);
        
        switch (binOp.Operator)
        {
            case BinaryOperators.Add:
                Instructions.Add(new Instructions.Add(leftReg, rightReg));
                break;
            case BinaryOperators.Sub:
                Instructions.Add(new Instructions.Sub(leftReg, rightReg));
                break;
            case BinaryOperators.Mult:
                Instructions.Add(new Instructions.Imul(leftReg, rightReg));
                break;
            case BinaryOperators.Div:
                Instructions.Add(new Instructions.Mov(Registers.EAX, leftReg));
                Instructions.Add(new Instructions.Cdq());
                Instructions.Add(new Instructions.Idiv(rightReg));
                Scope.FreeRegister(rightReg);
                return Registers.EAX;
            case BinaryOperators.Mod:
                Instructions.Add(new Instructions.Mov(Registers.EAX, leftReg));
                Instructions.Add(new Instructions.Cdq());
                Instructions.Add(new Instructions.Idiv(rightReg));
                Scope.FreeRegister(rightReg);
                return Registers.EDX;
            default:
                throw new NotImplementedException();
        }
        
        Scope.FreeRegister(rightReg);
        return leftReg;
    }
    
    public Register LoadNodeValue(Node node)
    {
        switch (node)
        {
            case Name name:
                return LoadVariable(name.Id);
            case Constant constant:
                if (constant.TryGetIntValue(out int intVal))
                {
                    return LoadIntValue(intVal);
                }
                else if (constant.TryGetStringValue(out string str))
                {
                    var strAddr = StoreString(str);
                    return LoadVariable(strAddr);
                }
                else
                {
                    throw new NotImplementedException();
                }
            case BinOp binOp:
                return AddInstructions(binOp);
            case UnaryOp unaryOp:
                return AddInstructions(unaryOp);
            case Subscript subscript:
                if (subscript.Value.TryGetNameValue(out var listName) && subscript.Slice.TryGetIntValue(out var index))
                {
                    var addr = Scope.GetListItem(listName, index).Address;
                    return LoadVariable(addr);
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
    
    //TODO:
    public Operand GetNodeValue(Node node)
    {
        if (node.TryGetIntValue(out int intValue))
        {
            return new ImmediateOperand(intValue);
        }
        
        if (node.TryGetNameValue(out string name))
        {
            var register = LoadVariable(name);
            return new RegisterOperand(register);
        }
        
        //TODO: string constants?

        if (node is BinOp binOp)
        {
        }
        
        throw new ArgumentException();
    }

    //TODO: Handle builtins properly
    public void AddInstructions(Call callNode)
    {
        if (callNode.Func is Name name)
        {
            switch (name.Id)
            {
                case "print":
                {
                    Print(callNode);
                    break;
                }
                default:
                    Instructions.Add(new Instructions.Call(name.Id));
                    break;
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }

    public void AddInstructions(Return returnNode)
    {
        if (returnNode.Value is IntConstant intConstant)
        {
            Instructions.Add(new Instructions.Mov(Registers.Return_RAX, intConstant.IntValue));
        }
        else if (returnNode.Value is BinOp binOp)
        {
            Instructions.Add(new Instructions.Mov(Registers.Return_RAX, LoadBinOpValue(binOp)));
        }
        else if (returnNode.Value is not NoneConstant)
        {
            throw new NotImplementedException();
        }
    }
    
    public void BeginStackFrame()
    {
        // Save the old base pointer
        Instructions.Add(new Instructions.Push(Registers.FramePointer_RBP));
        // Set the new base pointer
        Instructions.Add(new Instructions.Mov(Registers.FramePointer_RBP, Registers.StackPointer_RSP));
    }

    public void EndStackFrame()
    {
        // Clean up local variables
        Instructions.Add(new Instructions.Mov(Registers.StackPointer_RSP, Registers.FramePointer_RBP));
        // Restore the old base pointer
        Instructions.Add(new Instructions.Pop(Registers.FramePointer_RBP));
        // Return
        Instructions.Add(new Instructions.Ret());
    }
    
    //TODO Later: Proper exit codes.
    public void AddExitInstructions()
    {
        // System call for exit
        Instructions.Add(new Instructions.Mov(Registers.Return_RAX, 0x02000001));
        // Exit code 0
        Instructions.Add(new Instructions.Xor(Registers.RDI, Registers.RDI));
        // Invoke operating system to exit
        Instructions.Add(new Instructions.SysCall());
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
                Instructions.Add(new Instructions.Mov(item.Address, (int) items[i].Item2));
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
        Instructions.Add(new Instructions.Mov(address, value));
        return address;
    }
    
    public MemoryLocation StoreListItem(int index, char value, string name)
    {
        var address = Scope.AddNewListItem(index, typeof(char), name).Address;
        Instructions.Add(new Instructions.Mov(address, value));
        return address;
    }
    
    public MemoryLocation StoreVariable(int value, string? name = null)
    {
        if (name != null && Scope.VariableExists(name))
        {
            var addr = Scope.GetVariable(name).Address;
            Instructions.Add(new Instructions.Mov(addr, value));
            return addr;
        }
        else
        {
            var address = Scope.AddNewVariable(typeof(int), name).Address;
            Instructions.Add(new Instructions.Mov(address, value));
            return address;
        }
    }
    
    //TODO: Check
    public MemoryLocation StoreVariable(Register register, string? name = null)
    {
        if (name != null && Scope.VariableExists(name))
        {
            var addr = Scope.GetVariable(name).Address;
            Instructions.Add(new Instructions.Mov(addr, register));
            return addr;
        }
        else
        {
            var address = Scope.AddNewVariable(null, name).Address;
            Instructions.Add(new Instructions.Mov(address, register));
            return address;
        }
    }
    
    //TODO: Overwriting case?
    public MemoryLocation StoreVariable(MemoryLocation srcAddress, string? name = null)
    {
        if (name != null && Scope.VariableExists(name))
        {
            //TODO: Check types
            // var srcVariable = Scope.GetVariable(srcAddress);
            // TODO: Type info by searching for srcAddr in scope?
            var address = Scope.GetVariable(name).Address;
            var reg = Scope.ReserveNextRegister();
            Instructions.Add(new Instructions.Mov(reg, srcAddress));
            Instructions.Add(new Instructions.Mov(address, reg));
            Scope.FreeRegister(reg);
            return address;
        }
        else
        {
            var srcVariable = Scope.GetVariable(srcAddress);
            // TODO: Type info by searching for srcAddr in scope?
            var address = Scope.AddNewVariable(srcVariable.Type, name).Address;
            var reg = Scope.ReserveNextRegister();
            Instructions.Add(new Instructions.Mov(reg, srcAddress));
            Instructions.Add(new Instructions.Mov(address, reg));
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
        Instructions.Add(new Instructions.Mov(register, srcAddress));
        return register;
    }
    
    // NOTE: Free after call
    public Register LoadIntValue(int value)
    {
        var register = Scope.ReserveNextRegister();
        Instructions.Add(new Instructions.Mov(register, value));
        return register;
    }
}