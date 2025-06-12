using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

using PythonCompiler.PythonAst;

//TODO: Make word usages clear between Build, Gen, Emit
// Build and gen are kinda the same, emit is misleading i think, it just sounded cool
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
            case AugAssign augAssign:
                // GenAugAssignment(augAssign);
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
            case Break _:
                Emit(Operation.Jump, Context.CurrentLoopEndLabel);
                break;
            case Continue _:
                Emit(Operation.Jump, Context.CurrentNextLoopLabel);
                break;
            case Call call:
                GenCall(call);
                break;
            default:
                throw new NotImplementedException();
        }
        
        Context.PrintStatus();
    }

    public void GenWhileLoop(While whileNode)
    {
        var loopTestLabel = Context.GetNewLocalLabel();
        var loopBodyLabel = Context.GetNewLocalLabel();
        var loopEndLabel = Context.GetNewLocalLabel();
        
        Context.CurrentLoopEndLabel = loopEndLabel;
        Context.CurrentNextLoopLabel = loopTestLabel;
        
        Emit(Operation.Jump, loopTestLabel);
        
        Emit(Operation.Label, loopBodyLabel);
        Build(whileNode.Body);
        
        Emit(Operation.Label, loopTestLabel);

        if (whileNode.Test is Compare compare)
        {
            GenCompare(compare);
        
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Emit(Operation.JumpIfEqual, loopBodyLabel);
                    break;
                case ComparisonOperators.NotEq:
                    Emit(Operation.JumpIfNotEqual, loopBodyLabel);
                    break;
                case ComparisonOperators.Lt:
                    Emit(Operation.JumpIfLess, loopBodyLabel);
                    break;
                case ComparisonOperators.LtE:
                    Emit(Operation.JumpIfLessOrEqual, loopBodyLabel);
                    break;
                case ComparisonOperators.Gt:
                    Emit(Operation.JumpIfGreater, loopBodyLabel);
                    break;
                case ComparisonOperators.GtE:
                    Emit(Operation.JumpIfGreaterOrEqual, loopBodyLabel);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        else
        {
            //TODO TEST:
            var type = whileNode.Test.GetNodeType(Context);
            var reg = Context.GetNewVirtualRegister(type == typeof(float));
            LoadNode(whileNode.Test, reg);
            //TODO: Compare to 0 and invert switch cases?
            Emit(Operation.Compare, [reg, 1, typeof(int)]);
            Emit(Operation.JumpIfEqual, loopBodyLabel);
        }
        
        Emit(Operation.Label, loopEndLabel);
    }

    public void GenAssignment(Assign node)
    {
        var targetNode = node.Targets[0];
        if (targetNode is Name nameNode)
        { 
            Store(node.Value, nameNode.Id);
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    //TODO: Float types
    public void GenLoop(List<Node> body, string loopVarName, RangeValues range)
    {
        var loopTestLabel = Context.GetNewLocalLabel();
        var loopBodyLabel = Context.GetNewLocalLabel();
        var loopEndLabel = Context.GetNewLocalLabel();
        var nextLoopLabel = Context.GetNewLocalLabel();
        
        Context.CurrentLoopEndLabel = loopEndLabel;
        Context.CurrentNextLoopLabel = nextLoopLabel;
        
        var loopVar = Store(range.Start, loopVarName);
        var loopReg = Load(loopVarName);
        
        var endVar = Store(range.End, "~loopEndVar");
        var endReg = Load(endVar.Name);
       
        var incVar = Store(range.Increment, "~loopIncVar");
        var incReg = Load(incVar.Name);

        Emit(Operation.Jump, loopTestLabel);
        
        Emit(Operation.Label, loopBodyLabel);
        
        Build(body);
        
        Emit(Operation.Label, nextLoopLabel);
        
        // update loop counter
        Emit(Operation.Add, [loopReg, incReg, loopReg, typeof(int)]);
        Emit(Operation.Store, [loopVarName, loopReg, typeof(int)]);
        
        Emit(Operation.Label, loopTestLabel);
        
        var decreasingLabel = Context.GetNewLocalLabel();

        Emit(Operation.Compare, [incReg, 0, typeof(int)]);
        Emit(Operation.JumpIfLess, decreasingLabel);
        
        Emit(Operation.Compare, [loopReg, endReg, typeof(int)]);
        Emit(Operation.JumpIfLess, loopBodyLabel);
        
        Emit(Operation.Jump, loopEndLabel);
        
        Emit(Operation.Label, decreasingLabel);
        Emit(Operation.Compare, [loopReg, endReg, typeof(int)]);
        Emit(Operation.JumpIfGreater, loopBodyLabel);
        
        Emit(Operation.Label, loopEndLabel);
    }
    
    //TODO: List arguments
    public void GenForLoop(For forNode)
    {
        //TODO: Load iter node instead?
        if (forNode.Iter is Call call)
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
    
    public void GenIf(If node)
    {
        var hasOrElse = node.OrElse.Any();

        LabelOperand label, endLabel, elseLabel = null;
            
        if (hasOrElse)
        {
            elseLabel = Context.GetNewLocalLabel();
            endLabel = Context.GetNewLocalLabel();
            label = elseLabel;
        }
        else
        {
            endLabel = Context.GetNewLocalLabel();
            label = endLabel;
        }
        
        if (node.Test is Compare compare)
        {
            GenCompare(compare);
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Emit(Operation.JumpIfNotEqual, label);
                    break;
                case ComparisonOperators.NotEq:
                    Emit(Operation.JumpIfEqual, label);
                    break;
                case ComparisonOperators.Lt:
                    Emit(Operation.JumpIfGreaterOrEqual, label);
                    break;
                case ComparisonOperators.LtE:
                    Emit(Operation.JumpIfGreater, label);
                    break;
                case ComparisonOperators.Gt:
                    Emit(Operation.JumpIfLessOrEqual, label);
                    break;
                case ComparisonOperators.GtE:
                    Emit(Operation.JumpIfLess, label);
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        else
        {
            //TODO TEST:
            var type = node.Test.GetNodeType(Context);
            var reg = Context.GetNewVirtualRegister(type == typeof(float));
            LoadNode(node.Test, reg);
            Emit(Operation.Compare, [reg, 0, typeof(int)]);
            Emit(Operation.JumpIfEqual, label);
        }
        
        if (hasOrElse)
        {
            Build(node.Body);
            Emit(Operation.Jump, endLabel);
            Emit(Operation.Label, elseLabel);
            Build(node.OrElse);
            Emit(Operation.Label, endLabel);
        }
        else
        {
            Build(node.Body);
            Emit(Operation.Label, endLabel);
        }
    }

    //TODO: Handle multiple comparisons
    public void GenCompare(Compare compare)
    {
        var leftType = compare.Left.GetNodeType(Context);
        var leftReg = Context.GetNewVirtualRegister(leftType == typeof(float));
        LoadNode(compare.Left, leftReg);
            
        var rightType = compare.Comparators[0].GetNodeType(Context);
        var rightReg = Context.GetNewVirtualRegister(rightType == typeof(float));
        LoadNode(compare.Comparators[0], rightReg);
            
        if (rightType == typeof(float) && leftType == typeof(int))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(Operation.Convert, [freg, leftReg, typeof(float), typeof(int)]);
            leftReg = freg;
            leftType = typeof(float);
        }
            
        if (leftType == typeof(float) && rightType == typeof(int))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(Operation.Convert, [freg, rightReg, typeof(float), typeof(int)]);
            rightReg = freg;
            rightType = typeof(float);
        }
            
        //TODO: Get type from compare node instead? might be more clear
        // Both left and right types should be the same at this point
        Emit(Operation.Compare, [leftReg, rightReg, leftType]);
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
        var vreg = Context.GetNewVirtualArgRegister(0, type == typeof(float));
        LoadNode(node, vreg);
        // Emit(new IrCall("print", [vreg])
        // {
        //     Type = type
        // });
        var call = new IrCall("print", [vreg]);
        call.Operands.Add(new TypeOperand(type));
        Emit(call);
        // Emit(Operation.Call, ["print", vreg, type]);
    }
    
    public void LoadNode(Node node, VirtualRegister destination)
    {
        var type = node.GetNodeType(Context);
        
        if (node.TryComputeValue(out var value, out _))
        {
            var ir = new IrInstruction(Operation.Load, [destination]);
            if(type == typeof(int)) ir.Operands.Add(new ImmediateOperand<int>((int) value));
            if (type == typeof(float))
            {
                ir.Operands.Add(new ImmediateOperand<float>((float) value));
                // Temp register for float imm
                ir.Operands.Add(new RegisterOperand(Context.GetNewVirtualRegister(true)));
            }

            if (type == typeof(string))
            {
                ir.Operands.Add(new ImmediateOperand<string>((string) value));
            }
            
            if(type == typeof(bool)) ir.Operands.Add(new ImmediateOperand<bool>((bool) value));
            ir.Operands.Add(new TypeOperand(type));
            // Emit(Operation.Load, [destination, value, type]);
            Emit(ir);
            return;
        }
        
        switch (node)
        {
            case Name name:
                var variable = Context.GetVariable(name.Id);
                Emit(Operation.Load, [destination, variable.Name, variable.Type]);
                break;
            case AugAssign augAssign:
                LoadBinOp(augAssign.Operation, augAssign.Target, augAssign.Value, type, destination);
                break;
            case BinOp binOp:
                LoadBinOp(binOp.Operator, binOp.Left, binOp.Right, type, destination);
                break;
            case UnaryOp unaryOp:
                LoadUnaryOp(unaryOp, destination);
                break;
            case BoolOp boolOp:
                LoadBoolOp(boolOp, destination);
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
    
    private void LoadBoolOp(BoolOp boolOp, VirtualRegister register)
    {
        // In the context of Boolean operations, and also when expressions are used by control flow statements,
        // the following values are interpreted as false: False, None, numeric zero of all types, and empty strings
        // and containers (including strings, tuples, lists, dictionaries, sets and frozensets).
        // All other values are interpreted as true.
        var resultType = boolOp.GetNodeType(Context);
        
        LoadNode(boolOp.Values[0], register);
        for (var i = 1; i < boolOp.Values.Count; i++)
        {
            //TODO: Note that neither and nor or restrict the value and type they return to False and True, but rather return the last evaluated argument.
            // https://docs.python.org/3.13/reference/expressions.html#boolean-operations
            // return type
            var reg2 = Context.GetNewVirtualRegister(false);
            LoadNode(boolOp.Values[i], reg2);
            switch (boolOp.Operator)
            {
                case BooleanOperators.And:
                    Emit(Operation.And, [register, reg2, register, resultType]);
                    break;
                case BooleanOperators.Or:
                    Emit(Operation.Or, [register, reg2, register, resultType]);
                    break;
            }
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
                Emit(Operation.Neg, [destination, tempReg, type]);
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
                Emit(Operation.Not, [destination, tempReg]);
                break;
            }
            // ~
            case UnaryOperators.Invert:
                Emit(Operation.Invert, destination);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public void LoadBinOp(BinaryOperator op, Node leftNode, Node rightNode, Type resultType, VirtualRegister register)
    {
        var leftType = leftNode.GetNodeType(Context);
        var rightType = rightNode.GetNodeType(Context);
        var isDiv = op is BinaryOperators.Div;
        
        var leftReg = Context.GetNewVirtualRegister(leftType == typeof(float));
        LoadNode(leftNode, leftReg);
        // For division, we convert any int values to floats
        if ((isDiv && leftType == typeof(int)) || (rightType == typeof(float) && leftType == typeof(int)))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(Operation.Convert, [freg, leftReg, typeof(float), typeof(int)]);
            leftReg = freg;
            leftType = typeof(float);
        }
        var rightReg = Context.GetNewVirtualRegister(rightType == typeof(float));
        LoadNode(rightNode, rightReg);
        if ((isDiv && rightType == typeof(int)) || (leftType == typeof(float) && rightType == typeof(int)))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(Operation.Convert, [freg, rightReg, typeof(float), typeof(int)]);
            rightReg = freg;
            rightType = typeof(float);
        }

        // var resultType = binOp.GetNodeType(Context);

        switch (op)
        {
            case BinaryOperators.Add:
                Emit(Operation.Add, [leftReg, rightReg, register, resultType]);
                break;
            case BinaryOperators.Sub:
                Emit(Operation.Sub, [leftReg, rightReg, register, resultType]);
                break;
            case BinaryOperators.Mult:
                Emit(Operation.Mult, [leftReg, rightReg, register, resultType]);
                break;
            case BinaryOperators.Div:
                Emit(Operation.Div, [leftReg, rightReg, register, resultType]);
                break;
            case BinaryOperators.Mod:
                Emit(Operation.Mod, [leftReg, rightReg, register, resultType]);
                break;
            case BinaryOperators.Pow:
                //TODO: Figure out function implementation
                // var argReg1 = Context.GetNewVirtualArgRegister(0, true);
                // var argReg2 = Context.GetNewVirtualArgRegister(1, true);
                // var retReg = Context.GetVirtualReturnRegister(true);
                // Emit(Operation.Convert, [argReg1, leftReg, typeof(double), leftType]);
                // Emit(Operation.Convert, [argReg2, rightReg, typeof(double), rightType]);
                // Emit(Operation.Call, [Generator.PowLabel.Name, argReg1, argReg2]);
                // Emit(Operation.Convert, [register, retReg, resultType, typeof(double)]);
                break;
            // //TODO: Check
            // case BinaryOperators.FloorDiv:
            //     Emit(new Instructions.Mov(Registers.RAX, leftReg));
            //     Emit(new Instructions.Cdq());
            //     Emit(new Instructions.Idiv(rightReg));
            //     return Registers.RAX;
            // case BinaryOperators.MatMult:
            //     throw new NotImplementedException();
            // &
            case BinaryOperators.BitAnd:
                Emit(Operation.BitAnd, [leftReg, rightReg, register]);
                break;
            // |
            case BinaryOperators.BitOr:
                Emit(Operation.BitOr, [leftReg, rightReg, register]);
                break;
            // ^
            case BinaryOperators.BitXor:
                Emit(Operation.BitXor, [leftReg, rightReg, register]);
                break;
            // <<
            case BinaryOperators.LShift:
                Emit(Operation.LShift, [leftReg, rightReg, register]);
                break;
            // >>
            case BinaryOperators.RShift:
                Emit(Operation.RShift, [leftReg, rightReg, register]);
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public VirtualRegister Load(string name)
    {
        var variable = Context.GetVariable(name);
        var register = Context.GetNewVirtualRegister(variable.Type == typeof(float));
        Emit(Operation.Load, [register, variable.Name, variable.Type]);
        return register;
    }
    
    public IrVariable Store(Node node, string name)
    {
        var type = node.GetNodeType(Context);
        var variable = Context.AddVariable(name, type);
        
        if (node.TryComputeValue(out var value, out _))
        {
            if (type == typeof(float))
            {
                // Storing immediate float value requires a temp register.
                var tempReg = Context.GetNewVirtualRegister(true);
                Emit(Operation.Store, [name, value, type, tempReg]);
            }
            else
            {
                Emit(Operation.Store, [name, value, type]);
            }
        }
        else if(node.TryGetNameValue(out var sourceName))
        {
            var sourceVar = Context.GetVariable(sourceName);
            var destination = Context.GetNewVirtualRegister(type == typeof(float));
            Emit(Operation.Load, [destination, sourceVar.Name, sourceVar.Type]);
            Emit(Operation.Store, [name, destination, sourceVar.Type]);
            //TODO: Handle if type changes
        }
        else
        {
            var destination = Context.GetNewVirtualRegister(type == typeof(float));
            LoadNode(node, destination);
            Emit(Operation.Store, [name, destination, type]);
        }

        return variable;
    }

    public void Emit(IrInstruction instruction)
    {
        IrInstructions.Add(instruction);
    }

    public void Emit(Operation operation, List<Operand> operands)
    {
        var ir = new IrInstruction(operation, operands);
        IrInstructions.Add(ir);
    }
    
    public void Emit(Operation operation, Operand operand)
    {
        var ir = new IrInstruction(operation, [operand]);
        IrInstructions.Add(ir);
    }

    public void Emit(Operation operation, object operand)
    {
        var ir = new IrInstruction(operation, [ConvertObjToOperand(operand)]);
        IrInstructions.Add(ir);
    }
    
    public void Emit(Operation operation, List<object> operands)
    {
        var operandList = new List<Operand>();
        foreach (var item in operands)
        {
            operandList.Add(ConvertObjToOperand(item));
        }
        var ir = new IrInstruction(operation, operandList);
        IrInstructions.Add(ir);
    }
    
    public Operand ConvertObjToOperand(object obj)
    {
        //TODO: Potential problem with imm string, label, and name?
        switch(obj)
        {
            case VirtualRegister vreg:
                return new RegisterOperand(vreg);
            case int intVal:
                return new ImmediateOperand<int>(intVal);
            case float floatVal:
                return new ImmediateOperand<float>(floatVal);
            case bool boolVal:
                return new ImmediateOperand<bool>(boolVal);
            // case string strVal:
            //     return new ImmediateOperand<string>(strVal);
            case string name:
                return new NameOperand(name);
            case Type type:
                return new TypeOperand(type);
            
            default:
                throw new NotImplementedException();
        }
    }
    
    public void PrintInstructions()
    {
        foreach (var instr in IrInstructions)
        {
            Console.WriteLine(instr);
        }
    }
}