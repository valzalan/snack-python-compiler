using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public static class GeneratorExtensions
{
    public static List<Instruction> GenerateInstructions(this Assign assignNode, Scope scope)
    {
        //TODO: Handle multiple targets
        var targetName = assignNode.Targets[0] as Name;
            
        if (assignNode.Value is Constant constant)
        {
            //TODO: Other value types
            var valueNode = constant.Value as IntConstant;
            return Generator.StoreLocalIntVariable(scope, targetName.Id, valueNode.IntValue);
        }
        
        if (assignNode.Value is Name srcName)
        {
            var srcVariable = scope.LocalVariables[srcName.Id];
            return Generator.StoreLocalIntVariable(scope, targetName.Id, srcVariable.Value);
        }
        
        throw new NotImplementedException();
    }

    public static List<Instruction> GenerateInstructions(this Call callNode)
    {
        var result = new List<Instruction>();
        // Needed?: mov     eax, 0
        if (callNode.Func is Name name)
        {
            result.Add(new Instructions.Call(name.Id));
        }
        else
        {
            throw new NotImplementedException();
        }
        return result;
    }

    //TODO:
    public static List<Instruction> GenerateInstructions(this BinOp binOpNode, Scope scope)
    {
        var result = new List<Instruction>();
        if (binOpNode.Operator is Add)
        {
            var leftName = binOpNode.Left as Name;
            var dest = scope.LocalVariables[leftName.Id].Location;
            if (binOpNode.Right is Name rightName)
            {
                var src = scope.LocalVariables[rightName.Id].Location;
                result.Add(new Instructions.Add(dest, src));
            }
            else if (binOpNode.Right is IntConstant rightConstant)
            {
                result.Add(new Instructions.Add(dest, rightConstant.IntValue));
            }
        }
        return result;
    }

    public static List<Instruction> GenerateInstructions(this Return returnNode)
    {
        var result = new List<Instruction>();
        if (returnNode.Value is IntConstant intConstant)
        {
            result.Add(new Instructions.Mov(Registers.Return_RAX, intConstant.IntValue));
        }
        else
        {
            throw new NotImplementedException();
        }
        result.Add(new Instructions.Ret());
        return result;
    }
}