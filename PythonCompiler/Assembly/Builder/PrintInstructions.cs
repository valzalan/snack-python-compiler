using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class InstructionBuilder
{
    public void Print(string value)
    {
        var address = Generator.AddStringConstant(value).Address;
        
        // caller - save register
        Instructions.Add(new Instructions.Push(Registers.Return_RAX));
        // caller - save register
        Instructions.Add(new Instructions.Push(Registers.RCX));
        // set 1st parameter (format)
        Instructions.Add(new Instructions.Lea(Registers.RDI, address));
        // zero rax before call to printf
        Instructions.Add(new Instructions.Xor(Registers.Return_RAX, Registers.Return_RAX));
        // align stack pointer
        Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, 8));
        // printf(format, value)
        Instructions.Add(new Instructions.Call("_printf"));
        Instructions.Add(new Instructions.Add(Registers.StackPointer_RSP, 8));
        // restore caller-saved register
        Instructions.Add(new Instructions.Pop(Registers.RCX));
        // restore caller-saved register
        Instructions.Add(new Instructions.Pop(Registers.Return_RAX));
    }
    
    public void Print(int value)
    {
        // caller - save register
        Instructions.Add(new Instructions.Push(Registers.Return_RAX));
        // caller - save register
        Instructions.Add(new Instructions.Push(Registers.RCX));
        // set 1st parameter (format)
        Instructions.Add(new Instructions.Lea(Registers.RDI, Generator.PrintfIntFormat.Address));
        // set 2nd parameter (value to print)
        Instructions.Add(new Instructions.Mov(Registers.RSI, value));
        // zero rax before call to printf
        Instructions.Add(new Instructions.Xor(Registers.Return_RAX, Registers.Return_RAX));
        // align stack pointer
        Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, 8));
        // printf(format, value)
        Instructions.Add(new Instructions.Call("_printf"));
        Instructions.Add(new Instructions.Add(Registers.StackPointer_RSP, 8));
        // restore caller-saved register
        Instructions.Add(new Instructions.Pop(Registers.RCX));
        // restore caller-saved register
        Instructions.Add(new Instructions.Pop(Registers.Return_RAX));
    }
    
    //TODO: Handle other variable types
    public void Print(Variable variable)
    {
        // caller - save register
        Instructions.Add(new Instructions.Push(Registers.Return_RAX));
        // caller - save register
        Instructions.Add(new Instructions.Push(Registers.RCX));
        if (variable.Type == typeof(int) || variable.Type == typeof(bool))
        {
            // set 1st parameter (format)
            Instructions.Add(new Instructions.Lea(Registers.RDI, Generator.PrintfIntFormat.Address));
            // set 2nd parameter (value to print)
            Instructions.Add(new Instructions.Mov(Registers.RSI, variable.Address));
        }
        //TODO:
        // else if (variable.Type == typeof(bool))
        // {
        //     
        //     // Instructions.Add(new Instructions.Compare(variable.Address, 0));
        //     // Instructions.Add(Assembly.Instructions.JumpIfEqual);
        // }
        else
        {
            Instructions.Add(new Instructions.Lea(Registers.RDI, variable.Address));
        }
        
        // zero rax before call to printf
        Instructions.Add(new Instructions.Xor(Registers.Return_RAX, Registers.Return_RAX));
        // align stack pointer
        Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, 8));
        // printf(format, value)
        Instructions.Add(new Instructions.Call("_printf"));
        Instructions.Add(new Instructions.Add(Registers.StackPointer_RSP, 8));
        // restore caller-saved register
        Instructions.Add(new Instructions.Pop(Registers.RCX));
        // restore caller-saved register
        Instructions.Add(new Instructions.Pop(Registers.Return_RAX));
    }

    public void Print(Call callNode)
    {
        var printArgNode = callNode.Args[0];
        if (printArgNode is Constant constNode)
        {
            if (constNode.Value is PythonAst.StringConstant strConst)
            {
                Print(strConst.StringValue);
            }
            else if (constNode.Value is IntConstant intConst)
            {
                Print(intConst.IntValue);
            }
        }
        else if (printArgNode is Name argName)
        {
            var variable = Scope.GetVariable(argName.Id);
            Print(variable);
        }
        else if (printArgNode is Subscript subscript)
        {
            if (subscript.Value.TryGetNameValue(out var listName) && subscript.Slice.TryGetIntValue(out var index))
            {
                var addr = Scope.GetListItem(listName, index);
                Print(addr);
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else if (printArgNode is BinOp binOp)
        {
            throw new NotImplementedException();
        }
        else
        {
            throw new NotImplementedException();
        }
    }
}