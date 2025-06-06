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
                Emit(new IrJump(Context.CurrentLoopEndLabel));
                break;
            case Continue _:
                Emit(new IrJump(Context.CurrentNextLoopLabel));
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
        
        Emit(new IrJump(loopTestLabel));
        
        Emit(loopBodyLabel);
        Build(whileNode.Body);
        
        Emit(loopTestLabel);

        if (whileNode.Test is Compare compare)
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
                Emit(new IrConvert(freg, leftReg, typeof(float), typeof(int)));
                leftReg = freg;
                leftType = typeof(float);
            }
            
            if (leftType == typeof(float) && rightType == typeof(int))
            {
                var freg = Context.GetNewVirtualRegister(true);
                Emit(new IrConvert(freg, rightReg, typeof(float), typeof(int)));
                rightReg = freg;
                rightType = typeof(float);
            }
            
            //TODO: Get type from compare node instead? might be more clear
            // Both left and right types should be the same at this point
            Emit(new IrCompare(leftReg, rightReg, leftType));
        
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Emit(new IrJumpIfEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.NotEq:
                    Emit(new IrJumpIfNotEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.Lt:
                    Emit(new IrJumpIfLess(loopBodyLabel));
                    break;
                case ComparisonOperators.LtE:
                    Emit(new IrJumpIfLessOrEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.Gt:
                    Emit(new IrJumpIfGreater(loopBodyLabel));
                    break;
                case ComparisonOperators.GtE:
                    Emit(new IrJumpIfGreaterOrEqual(loopBodyLabel));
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
            Emit(new IrCompare(reg, 1));
            Emit(new IrJumpIfEqual(loopBodyLabel));
        }
        
        Emit(loopEndLabel);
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
        
        Emit(new IrJump(loopTestLabel));
        
        Emit(loopBodyLabel);
        
        Build(body);
        
        Emit(nextLoopLabel);
        // update loop counter
        Emit(new IrAdd(loopReg, incReg, loopReg, typeof(int)));
        Emit(new IrStore(loopVarName, loopReg, typeof(int)));
        
        Emit(loopTestLabel);
        
        var decreasingLabel = Context.GetNewLocalLabel();

        Emit(new IrCompare(incReg, 0));
        Emit(new IrJumpIfLess(decreasingLabel));
        
        Emit(new IrCompare(loopReg, endReg, typeof(int)));
        Emit(new IrJumpIfLess(loopBodyLabel));
        
        Emit(new IrJump(loopEndLabel));
        
        Emit(decreasingLabel);
        Emit(new IrCompare(loopReg, endReg, typeof(int)));
        Emit(new IrJumpIfGreater(loopBodyLabel));
        
        Emit(loopEndLabel);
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

        IrLabel label, endLabel, elseLabel = null;
            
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
        
        //TODO: Handle multiple comparisons
        if (node.Test is Compare compare)
        {
            //TODO: Implicit conversions!
            var leftType = compare.Left.GetNodeType(Context);
            var leftReg = Context.GetNewVirtualRegister(leftType == typeof(float));
            LoadNode(compare.Left, leftReg);
            
            var rightType = compare.Comparators[0].GetNodeType(Context);
            var rightReg = Context.GetNewVirtualRegister(rightType == typeof(float));
            LoadNode(compare.Comparators[0], rightReg);
            
            if (rightType == typeof(float) && leftType == typeof(int))
            {
                var freg = Context.GetNewVirtualRegister(true);
                Emit(new IrConvert(freg, leftReg, typeof(float), typeof(int)));
                leftReg = freg;
                leftType = typeof(float);
            }
            
            if (leftType == typeof(float) && rightType == typeof(int))
            {
                var freg = Context.GetNewVirtualRegister(true);
                Emit(new IrConvert(freg, rightReg, typeof(float), typeof(int)));
                rightReg = freg;
                rightType = typeof(float);
            }
            
            //TODO: Get type from compare node instead? might be more clear
            // Both left and right types should be the same at this point
            Emit(new IrCompare(leftReg, rightReg, leftType));
            
            
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Emit(new IrJumpIfNotEqual(label));
                    break;
                case ComparisonOperators.NotEq:
                    Emit(new IrJumpIfEqual(label));
                    break;
                case ComparisonOperators.Lt:
                    Emit(new IrJumpIfGreaterOrEqual(label));
                    break;
                case ComparisonOperators.LtE:
                    Emit(new IrJumpIfGreater(label));
                    break;
                case ComparisonOperators.Gt:
                    Emit(new IrJumpIfLessOrEqual(label));
                    break;
                case ComparisonOperators.GtE:
                    Emit(new IrJumpIfLess(label));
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
            Emit(new IrCompare(reg, 0));
            Emit(new IrJumpIfEqual(label));
        }
        
        if (hasOrElse)
        {
            Build(node.Body);
            Emit(new IrJump(endLabel));
            Emit(elseLabel);
            Build(node.OrElse);
            Emit(endLabel);
        }
        else
        {
            Build(node.Body);
            Emit(endLabel);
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
        var vreg = Context.GetNewVirtualArgRegister(0, type == typeof(float));
        LoadNode(node, vreg);
        Emit(new IrCall("print", [vreg])
        {
            Type = type
        });
    }
    
    public void LoadNode(Node node, VirtualRegister destination)
    {
        var type = node.GetNodeType(Context);
        
        if (node.TryComputeValue(out var value, out _))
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
                    Emit(new IrAnd(register, reg2, register, resultType));
                    break;
                case BooleanOperators.Or:
                    Emit(new IrOr(register, reg2, register, resultType));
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
                Emit(new IrNeg(destination, tempReg){Type = type});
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
                Emit(new IrNot(destination, tempReg));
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
            Emit(new IrConvert(freg, leftReg, typeof(float), typeof(int)));
            leftReg = freg;
            leftType = typeof(float);
        }
        var rightReg = Context.GetNewVirtualRegister(rightType == typeof(float));
        LoadNode(rightNode, rightReg);
        if ((isDiv && rightType == typeof(int)) || (leftType == typeof(float) && rightType == typeof(int)))
        {
            var freg = Context.GetNewVirtualRegister(true);
            Emit(new IrConvert(freg, rightReg, typeof(float), typeof(int)));
            rightReg = freg;
            rightType = typeof(float);
        }

        // var resultType = binOp.GetNodeType(Context);

        switch (op)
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
            case BinaryOperators.Pow:
                //TODO: Figure out function implementation
                var argReg1 = Context.GetNewVirtualArgRegister(0, true);
                var argReg2 = Context.GetNewVirtualArgRegister(1, true);
                var retReg = Context.GetVirtualReturnRegister(true);
                Emit(new IrConvert(argReg1, leftReg, typeof(double), leftType));
                Emit(new IrConvert(argReg2, rightReg, typeof(double), rightType));
                Emit(new IrCall(Generator.PowLabel.Name, [argReg1, argReg2]));
                Emit(new IrConvert(register, retReg, resultType, typeof(double)));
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
                Emit(new IrBitAnd(leftReg, rightReg, register));
                break;
            // |
            case BinaryOperators.BitOr:
                Emit(new IrBitOr(leftReg, rightReg, register));
                break;
            // ^
            case BinaryOperators.BitXor:
                Emit(new IrBitXor(leftReg, rightReg, register));
                break;
            // <<
            case BinaryOperators.LShift:
                Emit(new IrLshift(leftReg, rightReg, register));
                break;
            // >>
            case BinaryOperators.RShift:
                Emit(new IrRshift(leftReg, rightReg, register));
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    public VirtualRegister Load(string name)
    {
        var variable = Context.GetVariable(name);
        var register = Context.GetNewVirtualRegister(variable.Type == typeof(float));
        Emit(new IrLoad(register, variable.Name, variable.Type));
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

        return variable;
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