// using PythonCompiler.PythonAst;
//
// namespace PythonCompiler.Assembly;
//
// public partial class Builder
// {
//     public void GenIf(If ifNode)
//     {
//         var hasOrElse = ifNode.OrElse.Any();
//         
//         Label label, endLabel, elseLabel = null;
//             
//         if (hasOrElse)
//         {
//             elseLabel = GetNewLocalLabel();
//             endLabel = GetNewLocalLabel();
//             label = elseLabel;
//         }
//         else
//         {
//             endLabel = GetNewLocalLabel();
//             label = endLabel;
//         }
//         
//         if (ifNode.Test is Compare compare)
//         {
//             var reg1 = Context.ReserveNextRegister();
//             LoadNode(compare.Left, reg1);
//             var reg2 = Context.ReserveNextRegister();
//             LoadNode(compare.Comparators[0], reg2);
//             Emit(new Instructions.Cmp(reg1, reg2));
//             Context.FreeRegister(reg1);
//             Context.FreeRegister(reg2);
//             //TODO: Handle multiple operators
//             switch (compare.Operators[0])
//             {
//                 case ComparisonOperators.Eq:
//                     Emit(new Instructions.JumpIfNotEqual(label));
//                     break;
//                 case ComparisonOperators.NotEq:
//                     Emit(new Instructions.JumpIfEqual(label));
//                     break;
//                 case ComparisonOperators.Lt:
//                     Emit(new Instructions.JumpIfGreaterOrEqual(label));
//                     break;
//                 case ComparisonOperators.LtE:
//                     Emit(new Instructions.JumpIfGreater(label));
//                     break;
//                 case ComparisonOperators.Gt:
//                     Emit(new Instructions.JumpIfLessOrEqual(label));
//                     break;
//                 case ComparisonOperators.GtE:
//                     Emit(new Instructions.JumpIfLess(label));
//                     break;
//                 default:
//                     throw new NotImplementedException();
//             }
//         }
//         else
//         {
//             //TODO TEST:
//             var reg = Context.ReserveNextRegister();
//             LoadNode(ifNode.Test, reg);
//             Emit(new Instructions.Cmp(reg, 0));
//             Emit(new Instructions.JumpIfEqual(label));
//             Context.FreeRegister(reg);
//         }
//         
//         if (hasOrElse)
//         {
//             Generate(ifNode.Body);
//             Emit(new Instructions.Jump(endLabel));
//             Emit(elseLabel);
//             Generate(ifNode.OrElse);
//             Emit(endLabel);
//         }
//         else
//         {
//             Generate(ifNode.Body);
//             Emit(endLabel);
//         }
//     }
// }