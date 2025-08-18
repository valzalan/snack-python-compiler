// using PythonCompiler.PythonAst;
//
// namespace PythonCompiler.Assembly;
//
// public partial class Builder
// {
//     public Label CurrentLoopEndLabel;
//     public Label CurrentNextLoopLabel;
//     
//     public void GenLoop(List<Node> body, string loopVarName, RangeValues range)
//     {
//         var loopTestLabel = GetNewLocalLabel();
//         var loopBodyLabel = GetNewLocalLabel();
//         var loopEndLabel = GetNewLocalLabel();
//         var nextLoopLabel = GetNewLocalLabel();
//         
//         CurrentLoopEndLabel = loopEndLabel;
//         CurrentNextLoopLabel = nextLoopLabel;
//         
//         var reg = Context.ReserveNextRegister();
//         var startType = range.Start.GetNodeType(Context);
//         
//         LoadNode(range.Start, reg);
//         var loopVarAddr = SetVariable(reg, startType, loopVarName);
//
//         var endType = range.End.GetNodeType(Context);
//         LoadNode(range.End, reg);
//         var loopEndVarAddr = SetVariable(reg, endType, "~loopEndVar");
//
//         var incrType = range.Increment.GetNodeType(Context);
//         LoadNode(range.Increment, reg);
//         var loopIncAddr = SetVariable(reg, incrType, "~loopIncVar");
//         
//         Context.FreeRegister(reg);
//         
//         Emit(new Instructions.Jump(loopTestLabel));
//         
//         Emit(loopBodyLabel);
//         
//         Generate(body);
//         
//         Emit(nextLoopLabel);
//         // update loop counter
//         var incReg = Context.ReserveNextRegister();
//         Emit(new Instructions.Mov(incReg, loopIncAddr));
//         Emit(new Instructions.Add(loopVarAddr, incReg));
//         
//         Emit(loopTestLabel);
//         
//         var decreasingLabel = GetNewLocalLabel();
//
//         Emit(new Instructions.Cmp(incReg, 0));
//         Emit(new Instructions.JumpIfLess(decreasingLabel));
//         
//         Context.FreeRegister(incReg);
//         
//         var endReg = Context.ReserveNextRegister();
//         Emit(new Instructions.Mov(endReg, loopEndVarAddr));
//         Emit(new Instructions.Cmp(loopVarAddr, endReg));
//         Context.FreeRegister(endReg);
//
//         Emit(new Instructions.JumpIfLess(loopBodyLabel));
//         Emit(new Instructions.Jump(loopEndLabel));
//         
//         Emit(decreasingLabel);
//         
//         var endReg2 = Context.ReserveNextRegister();
//         Emit(new Instructions.Mov(endReg2, loopEndVarAddr));
//         Emit(new Instructions.Cmp(loopVarAddr, endReg2));
//         Context.FreeRegister(endReg2);
//         
//         Emit(new Instructions.JumpIfGreater(loopBodyLabel));
//         
//         Emit(loopEndLabel);
//     }
//     
//     //TODO: List arguments
//     public void GenForLoop(For forNode)
//     {
//         //TODO: Load iter node instead?
//         if (forNode.Iter is Call call)
//         {
//             if (call.Func is Name funcName)
//             {
//                 if (funcName.Id == "range")
//                 {
//                     var range = GetRangeValues(call);
//                     if (forNode.Target is Name name)
//                     {
//                         GenLoop(forNode.Body, name.Id, range);
//                     }
//                 }
//             }
//             else
//             {
//                 throw new NotImplementedException();
//             }
//         }
//         else
//         {
//             throw new NotImplementedException();
//         }
//     }
//     
//     public void GenWhileLoop(While whileNode)
//     {
//         var loopTestLabel = GetNewLocalLabel();
//         var loopBodyLabel = GetNewLocalLabel();
//         var loopEndLabel = GetNewLocalLabel();
//         CurrentLoopEndLabel = loopEndLabel;
//         CurrentNextLoopLabel = loopTestLabel;
//         
//         Emit(new Instructions.Jump(loopTestLabel));
//         
//         Emit(loopBodyLabel);
//         Generate(whileNode.Body);
//         
//         Emit(loopTestLabel);
//
//         if (whileNode.Test is Compare compare)
//         {
//             var reg1 = Context.ReserveNextRegister();
//             LoadNode(compare.Left, reg1);
//             var reg2 = Context.ReserveNextRegister();
//             LoadNode(compare.Comparators[0], reg2);
//             Emit(new Instructions.Cmp(reg1, reg2));
//             Context.FreeRegister(reg1);
//             Context.FreeRegister(reg2);
//         
//             switch (compare.Operators[0])
//             {
//                 case ComparisonOperators.Eq:
//                     Emit(new Instructions.JumpIfEqual(loopBodyLabel));
//                     break;
//                 case ComparisonOperators.NotEq:
//                     Emit(new Instructions.JumpIfNotEqual(loopBodyLabel));
//                     break;
//                 case ComparisonOperators.Lt:
//                     Emit(new Instructions.JumpIfLess(loopBodyLabel));
//                     break;
//                 case ComparisonOperators.LtE:
//                     Emit(new Instructions.JumpIfLessOrEqual(loopBodyLabel));
//                     break;
//                 case ComparisonOperators.Gt:
//                     Emit(new Instructions.JumpIfGreater(loopBodyLabel));
//                     break;
//                 case ComparisonOperators.GtE:
//                     Emit(new Instructions.JumpIfGreaterOrEqual(loopBodyLabel));
//                     break;
//                 default:
//                     throw new NotImplementedException();
//             }
//         }
//         else
//         {
//             //TODO TEST:
//             var reg = Context.ReserveNextRegister();
//             LoadNode(whileNode.Test, reg);
//             Emit(new Instructions.Cmp(reg, 1));
//             Emit(new Instructions.JumpIfEqual(loopBodyLabel));
//             Context.FreeRegister(reg);
//         }
//         
//         Emit(loopEndLabel);
//     }
//     
//     public RangeValues GetRangeValues(Call rangeCallNode)
//     {
//         var args = rangeCallNode.Args;
//
//         var result = new RangeValues();
//         
//         if (args.Count == 1)
//         {
//             result.End = args[0];
//             return result;
//         }
//
//         if (args.Count == 2)
//         {
//             result.Start = args[0];
//             result.End = args[1];
//             return result;
//         }
//
//         if (args.Count == 3)
//         {
//             result.Start = args[0];
//             result.End = args[1];
//             result.Increment = args[2];
//             return result;
//         }
//
//         throw new NotImplementedException();
//     }
// }
//
// public class RangeValues
// {
//     public Node Start = new Constant(0);
//     public Node End;
//     public Node Increment = new Constant(1);
// }