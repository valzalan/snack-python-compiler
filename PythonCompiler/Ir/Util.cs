using PythonCompiler.Assembly;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Ir;

public static class Util
{
    public static Condition ToConditionCode(this ComparisonOperator op, bool isFloat)
    {
        switch (op)
        {
            case ComparisonOperators.Eq:
                return Condition.Equal;
            case ComparisonOperators.NotEq:
                return Condition.NotEqual;
            case ComparisonOperators.Gt:
                return isFloat ? Condition.Above : Condition.Greater;
            case ComparisonOperators.GtE:
                return isFloat ? Condition.AboveOrEqual : Condition.GreaterOrEqual;
            case ComparisonOperators.Lt:
                return isFloat ? Condition.Below : Condition.Less;
            case ComparisonOperators.LtE:
                return isFloat ? Condition.BelowOrEqual : Condition.LessOrEqual;
            default:
                throw new NotImplementedException();
        }
    }
}