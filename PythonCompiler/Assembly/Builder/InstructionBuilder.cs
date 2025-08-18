// using PythonCompiler.PythonAst;
// using Tuple = PythonCompiler.PythonAst.Tuple;
//
// namespace PythonCompiler.Assembly;
//
// public partial class Builder
// {
//     public Builder(Label label, Context? context = null)
//     {
//         Label = label;
//         Context = context ?? new Context();
//     }
//
//     public Builder(string name, Context? context = null)
//     {
//         Label = new Label(name);
//         Context = context ?? new Context();
//     }
//     
//     public Label Label;
//     
//     public List<Subroutine> Subroutines = [];
//
//     public List<Subroutine> ConvertToSubroutines()
//     {
//         var result = new List<Subroutine>();
//         result.Add(new Subroutine(Label, Lines));
//         result.AddRange(Subroutines);
//         return result;
//     }
//
//     public void Emit(Instruction instruction)
//     {
//         Lines.Add(instruction.ToString());
//     }
//
//     public void Emit(Label label)
//     {
//         Lines.Add(label.ToString());
//     }
//     
//     public Context Context;
//     
//     public List<string> Lines = [];
//     
//     private int _generatedLocalLabelCounter;
//
//     public Label GetNewLocalLabel()
//     {
//         return new Label($".L{_generatedLocalLabelCounter++}");
//     }
//
//     //TODO: Rename GenStatementList?
//     public void Generate(List<Node> nodes)
//     {
//         nodes.Where(node => node is not FunctionDef).ToList().ForEach(Generate);
//         nodes.Where(node => node is FunctionDef).ToList().ForEach(Generate);
//     }
//
//     //TODO: Rename GenStatement?
//     public void Generate(Node node)
//     {
//         var target = node;
//         if (node is Expr expr) target = expr.Value;
//         
//         switch (target)
//         {
//             case Call call:
//                 GenCall(call);
//                 break;
//             case Assign assign:
//                 GenAssignment(assign);
//                 break;
//             case AugAssign augAssign:
//                 GenAugAssignment(augAssign);
//                 break;
//             case If ifNode:
//                 GenIf(ifNode);
//                 break;
//             case For forNode:
//                 GenForLoop(forNode);
//                 break;
//             case While whileNode:
//                 GenWhileLoop(whileNode);
//                 break;
//             case Return ret:
//                 LoadNode(ret.Value, Registers.RAX);
//                 break;
//             case Break _:
//                 Emit(new Instructions.Jump(CurrentLoopEndLabel));
//                 break;
//             case Continue _:
//                 Emit(new Instructions.Jump(CurrentNextLoopLabel));
//                 break;
//             case FunctionDef functionDef:
//                 GenFunction(functionDef);
//                 break;
//             default:
//                 throw new NotImplementedException();
//         }
//     }
//     
//     public void GenFunction(FunctionDef functionDef)
//     {
//         var builder = new Builder(functionDef.Name);
//         var argCount = functionDef.Args.Args.Count;
//         //TODO: Arg types!
//         for (var i = 0; i < Math.Min(argCount, 6); i++)
//         {
//             var arg = functionDef.Args.Args[i];
//             var variable = builder.Context.SetVariable(typeof(int), arg.Name);
//             var reg = Registers.GetArgRegister(i, false);
//             builder.Emit(new Instructions.Mov(variable.Address, reg));
//         }
//         
//         for (var i = argCount - 1; i >= 6; i--)
//         {
//             var arg = functionDef.Args.Args[i];
//             var size = Context.OffsetSize.Bytes;
//             // Take RBP being pushed to stack also into account
//             var offset = size + size * (argCount - i);
//             var srcAddr = new MemoryLocation(Registers.FramePointer_RBP, offset);
//             builder.Context.AddVariable(arg.Name, typeof(int), srcAddr);
//         }
//         
//         builder.Generate(functionDef.Body);
//         builder.PrependPrologue();
//         builder.EndStackFrame();
//         Subroutines.AddRange(builder.ConvertToSubroutines());
//     }
//
//     public void AssignListItem(Node node, string listName, int index)
//     {
//         var type = node.GetNodeType(Context);
//         var reg = Context.ReserveNextRegister();
//         LoadNode(node, reg);
//         if (index == 0)
//         {
//             var addr = Context.SetVariable(type, listName, true).Address;
//             Emit(new Instructions.Mov(addr, reg));
//         }
//         else
//         {
//             //TODO: Overwrites
//             var baseVar = Context.GetVariable(listName);
//             var offset = baseVar.Address.Offset - Context.OffsetSize.Bytes * index;
//             var addr = new MemoryLocation(baseVar.Address.Base, offset);
//             
//             Context.AddVariable($"{listName}[{index}]", type, addr);
//             Context.CurrentOffset -= Context.OffsetSize.Bytes;
//             Emit(new Instructions.Mov(addr, reg));
//         }
//         Context.FreeRegister(reg);
//     }
//     
//     public void GenAssignment(Assign node)
//     {
//         //TODO: Is there a case when targets has more items instead of a tuple?
//         var targetNode = node.Targets[0];
//         if (targetNode is Name nameNode)
//         {
//             if (node.Value is List list)
//             {
//                 for (var i = 0; i < list.Elements.Count; i++)
//                 {
//                     var item = list.Elements[i];
//                     AssignListItem(item, nameNode.Id, i);
//                 }
//             }
//             else
//             {
//                 StoreValue(node.Value, nameNode.Id);
//             }
//         }
//         else if (targetNode.TryGetNameAndIndex(out var listName, out var index))
//         {
//             AssignListItem(node.Value, listName, index);
//         }
//         else if(targetNode is Tuple targetTuple)
//         {
//             if (node.Value is Tuple valueTuple)
//             {
//                 for (var i = 0; i < targetTuple.Elements.Count; i++)
//                 {
//                     var targetName = targetTuple.Elements[i] as Name;
//                     StoreValue(valueTuple.Elements[i], targetName.Id);
//                 }
//             }
//             else
//             {
//                 foreach (var item in targetTuple.Elements)
//                 {
//                     var targetItem = item as Name;
//                     StoreValue(node.Value, targetItem.Id);
//                 }
//             }
//         }
//     }
//     
//     //TODO: Use variables instead of registers?
//     public Register GenBinOp(BinaryOperator binop, Register leftReg, Register rightReg, Type leftType, Type rightType)
//     {
//         switch (binop)
//         {
//             case BinaryOperators.Add:
//                 if (leftType == typeof(int) && rightType == typeof(int))
//                 {
//                     Emit(new Instructions.Add(leftReg, rightReg));
//                 }
//                 if (leftType == typeof(float) && rightType == typeof(float))
//                 {
//                     Emit(new Instructions.Addss(leftReg, rightReg));
//                 }
//                 return leftReg;
//             case BinaryOperators.Sub:
//                 if (leftType == typeof(int) && rightType == typeof(int))
//                 {
//                     Emit(new Instructions.Sub(leftReg, rightReg));
//                 }
//                 if (leftType == typeof(float) && rightType == typeof(float))
//                 {
//                     Emit(new Instructions.Subss(leftReg, rightReg));
//                 }
//                 return leftReg;
//             case BinaryOperators.Mult:
//                 if (leftType == typeof(int) && rightType == typeof(int))
//                 {
//                     Emit(new Instructions.Imul(leftReg, rightReg));
//                 }
//                 if (leftType == typeof(float) && rightType == typeof(float))
//                 {
//                     Emit(new Instructions.Mulss(leftReg, rightReg));
//                 }
//                 return leftReg;
//             case BinaryOperators.Div:
//                 if (leftType == typeof(int) && rightType == typeof(int))
//                 {
//                     Emit(new Instructions.Mov(Registers.RAX, leftReg));
//                     Emit(new Instructions.Cdq());
//                     Emit(new Instructions.Idiv(rightReg));
//                     return Registers.RAX;
//                 }
//                 if (leftType == typeof(float) && rightType == typeof(float))
//                 {
//                     Emit(new Instructions.Divss(leftReg, rightReg));
//                 }
//                 return leftReg;
//             case BinaryOperators.Mod:
//                 if (leftType == typeof(int) && rightType == typeof(int))
//                 {
//                     Emit(new Instructions.Mov(Registers.RAX, leftReg));
//                     Emit(new Instructions.Cdq());
//                     Emit(new Instructions.Idiv(rightReg));
//                     return Registers.RDX;
//                 }
//                 if (leftType == typeof(float) && rightType == typeof(float))
//                 {
//                     // TODO: Need to know memory location instead of register here
//                     // fld DWORD [rbp-16]
//                     // fld DWORD [rbp-8]
//                     // fprem
//                     // fstp DWORD [rbp-24]
//                 }
//                 return leftReg;
//             case BinaryOperators.Pow:
//                 Emit(new Instructions.Mov(Registers.RDI, leftReg));
//                 Emit(new Instructions.Mov(Registers.RSI, rightReg));
//                 // Emit(new Instructions.Call(Generator.IntPowLabel));
//                 return Registers.RAX;
//             //TODO: Check
//             case BinaryOperators.FloorDiv:
//                 Emit(new Instructions.Mov(Registers.RAX, leftReg));
//                 Emit(new Instructions.Cdq());
//                 Emit(new Instructions.Idiv(rightReg));
//                 return Registers.RAX;
//             case BinaryOperators.MatMult:
//                 throw new NotImplementedException();
//             // &
//             case BinaryOperators.BitAnd:
//                 Emit(new Instructions.And(leftReg, rightReg));
//                 return leftReg;
//             // |
//             case BinaryOperators.BitOr:
//                 Emit(new Instructions.Or(leftReg, rightReg));
//                 return leftReg;
//             // ^
//             case BinaryOperators.BitXor:
//                 Emit(new Instructions.Xor(leftReg, rightReg));
//                 return leftReg;
//             // <<
//             case BinaryOperators.LShift:
//                 Emit(new Instructions.Mov(Registers.RCX, rightReg));
//                 Emit(new Instructions.Sal(leftReg));
//                 Emit(new Instructions.Mov(rightReg, leftReg));
//                 return rightReg;
//             // >>
//             case BinaryOperators.RShift:
//                 Emit(new Instructions.Mov(Registers.RCX, rightReg));
//                 Emit(new Instructions.Sar(leftReg));
//                 Emit(new Instructions.Mov(rightReg, leftReg));
//                 return rightReg;
//             default:
//                 throw new NotImplementedException();
//         }
//     }
//     
//     public void GenAugAssignment(AugAssign node)
//     {
//         //TODO: !!
//         var type = node.GetNodeType(Context);
//         var targetNode = node.Target;
//         var op = node.Operation;
//         
//         if (targetNode is Name nameNode)
//         {
//             var leftReg = Context.ReserveNextRegister();
//             var variable = Context.GetVariable(nameNode.Id);
//             //TODO: Handle loading floats
//             Emit(new Instructions.Mov(leftReg, variable.Address));
//             
//             var rightReg = Context.ReserveNextRegister();
//             LoadNode(node.Value, rightReg);
//             var resultReg = GenBinOp(op, leftReg, rightReg, variable.Type, type);
//             SetVariable(resultReg, type, nameNode.Id);
//             
//             Context.FreeRegister(leftReg);
//             Context.FreeRegister(rightReg);
//         }
//         else if (targetNode.TryGetNameAndIndex(out var listName, out var index))
//         {
//             var leftReg = Context.ReserveNextRegister();
//             var itemVar = Context.GetListItem(listName, index);
//             Emit(new Instructions.Mov(leftReg, itemVar.Address));
//             
//             var rightReg = Context.ReserveNextRegister();
//             LoadNode(node.Value, rightReg);
//             var resultReg = GenBinOp(op, leftReg, rightReg, itemVar.Type, type);
//             SetVariable(resultReg, type, itemVar.Name);
//             
//             Context.FreeRegister(leftReg);
//             Context.FreeRegister(rightReg);
//         }
//         else
//         {
//             throw new NotImplementedException();
//         }
//     }
//     
//     public void LoadBoolOp(BoolOp boolOp, Register register)
//     {
//         LoadNode(boolOp.Values[0], register);
//         for (var i = 1; i < boolOp.Values.Count; i++)
//         {
//             var reg2 = Context.ReserveNextRegister();
//             LoadNode(boolOp.Values[i], reg2);
//             switch (boolOp.Operator)
//             {
//                 case BooleanOperators.And:
//                     Emit(new Instructions.And(register, reg2));
//                     break;
//                 case BooleanOperators.Or:
//                     Emit(new Instructions.Or(register, reg2));
//                     break;
//             }
//             Context.FreeRegister(reg2);
//         }
//     }
//     
//     public void LoadUnaryOp(UnaryOp unaryOp, Register register)
//     {
//         LoadNode(unaryOp.Operand, register);
//         
//         switch (unaryOp.Operator)
//         {
//             case UnaryOperators.USub:
//                 Emit(new Instructions.Neg(register));
//                 break;
//             case UnaryOperators.UAdd:
//                 var tempReg = Context.ReserveNextRegister();
//                 Emit(new Instructions.Mov(tempReg, register));
//                 Emit(new Instructions.Neg(tempReg));
//                 Emit(new Instructions.Cmovns(register, tempReg));
//                 Context.FreeRegister(tempReg);
//                 break;
//             case UnaryOperators.Not:
//                 Emit(new Instructions.Not(register));
//                 break;
//             case UnaryOperators.Invert:
//                 Emit(new Instructions.Not(register));
//                 break;
//             default:
//                 throw new NotImplementedException();
//         }
//     }
//
//     //TODO: Implicit conversions
//     public void LoadBinOp(BinOp binOp, Register register)
//     {
//         var leftType = binOp.Left.GetNodeType(Context);
//         LoadNode(binOp.Left, register);
//         var rightType = binOp.Right.GetNodeType(Context);
//         var rightReg = Context.ReserveNextRegister(rightType == typeof(float));
//         LoadNode(binOp.Right, rightReg);
//         
//         var resultType = binOp.GetNodeType(Context);
//         var resultReg = GenBinOp(binOp.Operator, register, rightReg, leftType, rightType);
//         
//         if (resultType == typeof(float) && !resultReg.IsXmmRegister)
//         {
//             Emit(new Instructions.Pxor(register, register));
//             Emit(new Instructions.Cvtsi2ss(register, resultReg));
//             Context.FreeRegister(resultReg);
//         }
//         else if (leftType == typeof(int) && rightType == typeof(int) && !resultReg.Equals(register))
//         {
//             Emit(new Instructions.Mov(register, resultReg));
//             Context.FreeRegister(resultReg);
//         }
//         
//         Context.FreeRegister(rightReg);
//     }
//     
//     //TODO: Rename to LoadExpression?
//     //TODO: Add StoreExpression method?
//     //TODO: Do we really need a register arg for this?
//     public void LoadNode(Node node, Register register)
//     {
//         var type = node.GetNodeType(Context);
//         switch (node)
//         {
//             case Name name:
//                 var variable = Context.GetVariable(name.Id);
//                 if (type == typeof(float))
//                 {
//                     Emit(new Instructions.Pxor(register, register));
//                     Emit(new Instructions.Movss(register, variable.Address));
//                 }
//                 else
//                 {
//                     Emit(new Instructions.Mov(register, variable.Address));
//                 }
//                 break;
//             case Constant constant:
//                 if (constant.TryGetIntValue(out int intVal))
//                 {
//                     Emit(new Instructions.Mov(register, intVal));
//                 }
//                 else if (constant.TryGetFloatValue(out float floatVal))
//                 {
//                     var dataAddr = StoreFloat(floatVal);
//                     Emit(new Instructions.Pxor(register, register));
//                     Emit(new Instructions.Movss(register, dataAddr));
//                 }
//                 else if (constant.TryGetStringValue(out string str))
//                 {
//                     var strAddr = StoreString(str);
//                     Emit(new Instructions.Lea(register, strAddr));
//                 }
//                 else if (constant.TryGetBoolValue(out bool boolVal))
//                 {
//                     Emit(new Instructions.Mov(register, boolVal ? 1 : 0));
//                 }
//                 else
//                 {
//                     throw new NotImplementedException();
//                 }
//                 break;
//             case BinOp binOp:
//                 if (binOp.TryGetIntValue(out var intVar))
//                 {
//                     Emit(new Instructions.Mov(register, intVar));
//                 }
//                 else if (binOp.TryGetFloatValue(out var floatVal))
//                 {
//                     var dataAddr = StoreFloat(floatVal);
//                     Emit(new Instructions.Pxor(register, register));
//                     Emit(new Instructions.Movss(register, dataAddr));
//                 }
//                 else
//                 {
//                     LoadBinOp(binOp, register);
//                 }
//                 break;
//             case BoolOp boolOp:
//                 LoadBoolOp(boolOp, register);
//                 break;
//             case UnaryOp unaryOp:
//                 LoadUnaryOp(unaryOp, register);
//                 break;
//             case Subscript subscript:
//                 if (subscript.TryGetNameAndIndex(out var listName, out var index))
//                 {
//                     var item = Context.GetListItem(listName, index);
//                     Emit(new Instructions.Mov(register, item.Address));
//                 }
//                 else
//                 {
//                     subscript.Value.TryGetNameValue(out var listName2);
//                     var baseVar = Context.GetVariable(listName2);
//                     var baseAddr = baseVar.Address;
//                     var indexReg = Context.ReserveNextRegister();
//                     LoadNode(subscript.Slice, indexReg);
//                     Emit(new Instructions.Neg(indexReg));
//                     // [base + index * scale + displacement]
//                     var addr = new MemoryLocation(baseAddr.Base, indexReg, Instructions.Sizes.QWord, baseAddr.Offset);
//                     Emit(new Instructions.Mov(register, addr));
//                     Context.FreeRegister(indexReg);
//                 }
//                 break;
//             case Call call:
//                 GenCall(call);
//                 if(!register.Equals(Registers.RAX)) Emit(new Instructions.Mov(register, Registers.RAX));
//                 break;
//             default:
//                 throw new NotImplementedException();
//         }
//     }
//     
//     public void GenCall(Call callNode)
//     {
//         if (callNode.Func is Name name)
//         {
//             switch (name.Id)
//             {
//                 case "print":
//                 {
//                     GenPrint(callNode.Args);
//                     break;
//                 }
//                 default:
//                     for (var i = 0; i < callNode.Args.Count; i++)
//                     {
//                         //TODO: Pass type info to func def
//                         if (i < 6)
//                         {
//                             var reg = Registers.GetArgRegister(i, false);
//                             LoadNode(callNode.Args[i], reg);
//                         }
//                         else
//                         {
//                             var reg = Context.ReserveNextRegister();
//                             LoadNode(callNode.Args[i], reg);
//                             Emit(new Instructions.Push(reg));
//                             Context.FreeRegister(reg);
//                         }
//                     }
//                     Emit(new Instructions.Call(name.Id));
//                     break;
//             }
//         }
//         else
//         {
//             throw new NotImplementedException();
//         }
//     }
//     
//     public void GenPrint(List<Node> argNodes)
//     {
//         for (var i = 0; i < argNodes.Count; i++)
//         {
//             var node = argNodes[i];
//             var type = node.GetNodeType(Context);
//         
//             var printLabel = Generator.PrintLabel;
//             var reg = Registers.RDI;
//         
//             if (type == typeof(int))
//             {
//                 printLabel = Generator.PrintIntLabel;
//             }
//             else if(type == typeof(bool))
//             {
//                 printLabel = Generator.PrintBoolLabel;
//             }
//             else if (type == typeof(float))
//             {
//                 reg = Registers.Xmm0;
//                 printLabel = Generator.PrintFloatLabel;
//             }
//         
//             LoadNode(node, reg);
//         
//             Emit(new Instructions.Call(printLabel));
//
//             //TODO: custom separator argument
//             if (argNodes.Count > 1 && i != argNodes.Count - 1)
//             {
//                 // NOTE: Print space between arguments
//                 Emit(new Instructions.Mov(Registers.RDI, 32));
//                 Emit(new Instructions.Call(Generator.PrintCharLabel));
//             }
//         }
//         // NOTE: Print newline
//         Emit(new Instructions.Mov(Registers.RDI, 10));
//         Emit(new Instructions.Call(Generator.PrintCharLabel));
//     }
//     
//     // NOTE: Call after everything else has been generated to get accurate stack offset
//     //TODO:?
//     public void PrependPrologue()
//     {
//         // Save the old base pointer
//         Lines.Insert(0, new Instructions.Push(Registers.FramePointer_RBP).ToString());
//         // Set the new base pointer
//         Lines.Insert(1, new Instructions.Mov(Registers.FramePointer_RBP, Registers.StackPointer_RSP).ToString());
//         Lines.Insert(2, new Instructions.Sub(Registers.StackPointer_RSP, Math.Abs(Context.CurrentOffset)).ToString());
//     }
//
//     public void EndStackFrame()
//     {
//         // Clean up local variables
//         Emit(new Instructions.Mov(Registers.StackPointer_RSP, Registers.FramePointer_RBP));
//         // Restore the old base pointer
//         Emit(new Instructions.Pop(Registers.FramePointer_RBP));
//         // Return
//         Emit(new Instructions.Ret());
//     }
//     
//     public void GenExit()
//     {
//         //TODO: This approach seems safer, though check later
//         Emit(new Instructions.Mov(Registers.RAX, 0));
//         // Emit(new Instructions.Leave());
//         Emit(new Instructions.Ret());
//         
//         // // System call for exit
//         // Emit(new Instructions.Mov(Registers.RAX,0x2000001));
//         // // Exit code 0
//         // Emit(new Instructions.Xor(Registers.RDI, Registers.RDI));
//         // // Invoke operating system to exit
//         // Emit(new Instructions.SysCall());
//     }
//     
//     public MemoryLocation SetVariable(object source, Type type, string? name = null)
//     {
//         var address = Context.SetVariable(type, name).Address;
//         if (source is Register reg)
//         {
//             Emit(new Instructions.Mov(address, reg));
//         }
//         else
//         {
//             Emit(new Instructions.Mov(address, ConvertValueToInt(source, type)));
//         }
//         return address;
//     }
//     
//     public void StoreValue(Node node, string name)
//     {
//         var type = node.GetNodeType(Context);
//         
//         if (node.TryComputeValue(out var value, out var computedType))
//         {
//             if (computedType == typeof(float))
//             {
//                 var dataAddr = StoreFloat((float) value);
//                 var register = Context.ReserveNextRegister(true);
//                 Emit(new Instructions.Pxor(register, register));
//                 Emit(new Instructions.Movss(register, dataAddr));
//                 var addr = Context.SetVariable(computedType, name).Address;
//                 Emit(new Instructions.Movss(addr, register));
//                 Context.FreeRegister(register);
//             }
//             else
//             {
//                 var addr = Context.SetVariable(computedType, name).Address;
//                 Emit(new Instructions.Mov(addr, ConvertValueToInt(value, computedType)));
//             }
//         }
//         else
//         {
//             var byRef = node is Name n && Context.GetVariable(n.Id).IsList;
//             if (byRef)
//             {
//                 var nameNode = (Name) node;
//                 var srcVar = Context.GetVariable(nameNode.Id);
//                 Context.AddVariable(name, srcVar.Type, srcVar.Address);
//             }
//             else
//             {
//                 var reg = Context.ReserveNextRegister(type == typeof(float));
//                 LoadNode(node, reg);
//                 var addr = Context.SetVariable(type, name).Address;
//                 if (type == typeof(float))
//                 {
//                     Emit(new Instructions.Movss(addr, reg));
//                 }
//                 else
//                 {
//                     Emit(new Instructions.Mov(addr, reg));
//                 }
//                 Context.FreeRegister(reg);
//             }
//         }
//     }
//     
//     public MemoryLocation StoreString(string str, string? name = null)
//     {
//         var strConst = Generator.AddStringData(str, name);
//         Context.AddVariable(strConst.Name, typeof(string), strConst.Address);
//         return strConst.Address;
//     }
//     
//     public MemoryLocation StoreFloat(float value, string? name = null)
//     {
//         var strConst = Generator.AddFloatData(value, name);
//         return strConst.Address;
//     }
//     
//     public int ConvertValueToInt(object value, Type type)
//     {
//         if (type == typeof(bool)) return (bool) value ? 1 : 0;
//         return (int)value;
//     }
// }