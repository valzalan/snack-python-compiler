namespace PythonCompiler.Assembly;

public class Operand
{
    public Operand(object value)
    {
        Value = value;
    }

    public object Value;

    public override string ToString()
    {
        return Value.ToString();
    }
}

public class ImmediateOperand : Operand
{
    public ImmediateOperand(int immediateValue) : base(immediateValue)
    {
        ImmediateValue = immediateValue;
    }

    public int ImmediateValue;
}

public class LabelOperand : Operand
{
    public LabelOperand(string value) : base(value)
    {
    }
}

public class LocationOperand : Operand
{
    public LocationOperand(Location location) : base(location)
    {
        LocationValue = location;
    }

    public Location LocationValue;
}

public class RegisterOperand : LocationOperand
{
    public RegisterOperand(Register register) : base(register)
    {
        RegisterValue = register;
    }

    public Register RegisterValue;
}

public class MemoryOperand : LocationOperand
{
    public MemoryOperand(MemoryLocation address) : base(address)
    {
        AddressValue = address;
    }

    public MemoryLocation AddressValue;
}