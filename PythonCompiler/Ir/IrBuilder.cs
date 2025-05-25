using PythonCompiler.Assembly;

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
        switch (node)
        {
            case Name name:
                var variable = Context.GetVariable(name.Id);
                Emit(new IrLoad(destination, variable.Name, variable.Type));
                break;
            case Constant constant:
                if (constant.TryComputeValue(out var value, out var type))
                {
                    Emit(new IrLoad(destination, value, type));
                }
                else
                {
                    throw new NotImplementedException();
                }
                break;
            case BinOp binOp:
                if (binOp.TryGetIntValue(out var computedVal))
                {
                    Emit(new IrLoad(destination, computedVal, typeof(int)));
                }
                else
                {
                    LoadBinOp(binOp, destination);
                }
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