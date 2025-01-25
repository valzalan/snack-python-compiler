namespace PythonCompiler.Assembly;

public class Operand
{
    protected Operand(object value)
    {
        Value = value;
    }

    protected object Value;

    public override string ToString()
    {
        return Value.ToString();
    }
    
    public static implicit operator Operand(int value) => new ImmediateOperand(value);
    public static implicit operator Operand(string value) => new LabelOperand(value);
    public static implicit operator Operand(Location value) => new LocationOperand(value);
    public static implicit operator Operand(Register value) => new RegisterOperand(value);
    public static implicit operator Operand(MemoryLocation value) => new MemoryOperand(value);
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

    public static implicit operator LabelOperand(Label label) => new(label.Name);
    public static implicit operator LabelOperand(string name) => new(name);

}

public class LocationOperand : Operand
{
    public LocationOperand(Location location) : base(location)
    {
        LocationValue = location;
    }

    public Location LocationValue;
    
    public static implicit operator LocationOperand(Location value) => new(value);
    public static implicit operator LocationOperand(Register value) => new RegisterOperand(value);
    public static implicit operator LocationOperand(MemoryLocation value) => new MemoryOperand(value);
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