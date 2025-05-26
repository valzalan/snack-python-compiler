namespace PythonCompiler.Ir;

using PythonCompiler.PythonAst;

public class IrBuilder
{
    public List<IrInstruction> IrInstructions = [];

    public IrContext Context = new();
    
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
            case Call call:
                GenCall(call);
                break;
            default:
                throw new NotImplementedException();
        }
        
        Context.PrintStatus();
    }
    
    public void GenAssignment(Assign node)
    {
        var targetNode = node.Targets[0];
        if (targetNode is Name nameNode)
        { 
            Store(node.Value, nameNode.Id);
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
                    //TODO: Handle multiple args, but NOT with seperate print calls. Should build an output string and print that once instead
                    foreach (var node in callNode.Args)
                    {
                        GenPrint(node);
                    }
                    break;
                }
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
        var vreg = Context.GetNewVirtualRegister(type == typeof(float));
        LoadNode(node, vreg);
        Emit(new IrCall("print", [vreg])
        {
            Type = type
        });
    }
    
    public void LoadNode(Node node, VirtualRegister destination)
    {
        if (node.TryComputeValue(out var value, out var type))
        {
            Emit(new IrLoad(destination, value, type));
            return;
        }
        
        switch (node)
        {
            case Name name:
                var variable = Context.GetVariable(name.Id);
                Emit(new IrLoad(destination, variable.Name, variable.Type));
                break;
            case BinOp binOp:
                LoadBinOp(binOp, destination);
                break;
            case UnaryOp unaryOp:
                LoadUnaryOp(unaryOp, destination);
                break;
            
            // case Call call:
            //     GenCall(call);
            //     if(!register.Equals(Registers.RAX)) Emit(new Instructions.Mov(register, Registers.RAX));
            //     type = typeof(int);
            //     break;
            default:
                throw new NotImplementedException();
        }
    }

    private void LoadUnaryOp(UnaryOp unaryOp, VirtualRegister destination)
    {
        var type = unaryOp.GetNodeType(Context);
        LoadNode(unaryOp.Operand, destination);
        
        switch (unaryOp.Operator)
        {
            // -
            case UnaryOperators.USub:
            {
                //TODO: Temp only required for floats
                var tempReg = Context.GetNewVirtualRegister(true);
                Emit(new IrNeg(destination){Type = type, TempReg = tempReg});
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
                var tempReg = Context.GetNewVirtualRegister(false);
                Emit(new IrNot(destination){TempReg = tempReg});
                break;
            }
            // ~
            case UnaryOperators.Invert:
                Emit(new IrInvert(destination));
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public void LoadBinOp(BinOp binOp, VirtualRegister register)
    {
        var leftType = binOp.Left.GetNodeType(Context);
        var rightType = binOp.Right.GetNodeType(Context);
        var isDiv = binOp.Operator is BinaryOperators.Div;
        
        var leftReg = Context.GetNewVirtualRegister(leftType == typeof(float));
        LoadNode(binOp.Left, leftReg);
        // For division, we convert any int values to floats
        if ((isDiv && leftType == typeof(int)) || (rightType == typeof(float) && leftType == typeof(int)))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(new IrConvert(freg, leftReg));
            leftReg = freg;
        }
        var rightReg = Context.GetNewVirtualRegister(rightType == typeof(float));
        LoadNode(binOp.Right, rightReg);
        if ((isDiv && rightType == typeof(int)) || (leftType == typeof(float) && rightType == typeof(int)))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(new IrConvert(freg, rightReg));
            rightReg = freg;
        }

        var resultType = binOp.GetNodeType(Context);

        switch (binOp.Operator)
        {
            case BinaryOperators.Add:
                Emit(new IrAdd(leftReg, rightReg, register, resultType));
                break;
            case BinaryOperators.Sub:
                Emit(new IrSub(leftReg, rightReg, register, resultType));
                break;
            case BinaryOperators.Mult:
                Emit(new IrMult(leftReg, rightReg, register, resultType));
                break;
            case BinaryOperators.Div:
                Emit(new IrDiv(leftReg, rightReg, register, resultType));
                break;
            case BinaryOperators.Mod:
                Emit(new IrMod(leftReg, rightReg, register, resultType));
                break;
            //     if (leftType == typeof(int) && rightType == typeof(int))
            //     {
            //         Emit(new Instructions.Mov(Registers.RAX, leftReg));
            //         Emit(new Instructions.Cdq());
            //         Emit(new Instructions.Idiv(rightReg));
            //         return Registers.RDX;
            //     }
            //     if (leftType == typeof(float) && rightType == typeof(float))
            //     {
            //         // TODO: Need to know memory location instead of register here
            //         // fld DWORD [rbp-16]
            //         // fld DWORD [rbp-8]
            //         // fprem
            //         // fstp DWORD [rbp-24]
            //     }
            //     return leftReg;
            // case BinaryOperators.Pow:
            //     Emit(new Instructions.Mov(Registers.RDI, leftReg));
            //     Emit(new Instructions.Mov(Registers.RSI, rightReg));
            //     Emit(new Instructions.Call(Generator.PowerLabel));
            //     return Registers.RAX;
            // //TODO: Check
            // case BinaryOperators.FloorDiv:
            //     Emit(new Instructions.Mov(Registers.RAX, leftReg));
            //     Emit(new Instructions.Cdq());
            //     Emit(new Instructions.Idiv(rightReg));
            //     return Registers.RAX;
            // case BinaryOperators.MatMult:
            //     throw new NotImplementedException();
            // // &
            // case BinaryOperators.BitAnd:
            //     Emit(new Instructions.And(leftReg, rightReg));
            //     return leftReg;
            // // |
            // case BinaryOperators.BitOr:
            //     Emit(new Instructions.Or(leftReg, rightReg));
            //     return leftReg;
            // // ^
            // case BinaryOperators.BitXor:
            //     Emit(new Instructions.Xor(leftReg, rightReg));
            //     return leftReg;
            // // <<
            // case BinaryOperators.LShift:
            //     Emit(new Instructions.Mov(Registers.RCX, rightReg));
            //     Emit(new Instructions.Sal(leftReg));
            //     Emit(new Instructions.Mov(rightReg, leftReg));
            //     return rightReg;
            // // >>
            // case BinaryOperators.RShift:
            //     Emit(new Instructions.Mov(Registers.RCX, rightReg));
            //     Emit(new Instructions.Sar(leftReg));
            //     Emit(new Instructions.Mov(rightReg, leftReg));
            //     return rightReg;
            default:
                throw new NotImplementedException();
        }
    }
    
    public void Store(Node node, string name)
    {
        var type = node.GetNodeType(Context);
        Context.AddVariable(name, type);
        
        if (node.TryComputeValue(out var value, out _))
        {
            if (type == typeof(float))
            {
                // Storing immediate float value requires a temp register.
                var tempReg = Context.GetNewVirtualRegister(true);
                Emit(new IrStore(name, value, type, tempReg));
            }
            else
            {
                Emit(new IrStore(name, value, type));
            }
        }
        else if(node.TryGetNameValue(out var sourceName))
        {
            var sourceVar = Context.GetVariable(sourceName);
            var destination = Context.GetNewVirtualRegister(type == typeof(float));
            Emit(new IrLoad(destination, sourceVar.Name, sourceVar.Type));
            Emit(new IrStore(name, destination, sourceVar.Type));
            //TODO: Handle if type changes
        }
        else
        {
            var destination = Context.GetNewVirtualRegister(type == typeof(float));
            LoadNode(node, destination);
            Emit(new IrStore(name, destination, type));
        }
    }

    public void Emit(IrInstruction instruction)
    {
        IrInstructions.Add(instruction);
    }

    public void PrintInstructions()
    {
        foreach (var instr in IrInstructions)
        {
            Console.WriteLine(instr);
        }
    }
}