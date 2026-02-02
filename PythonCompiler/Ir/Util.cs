using PythonCompiler.Assembly;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Ir;

public static class Util
{
    public static Condition ToConditionCode(this ComparisonOperator op, bool isFloat, bool invert)
    {
        switch (op)
        {
            case ComparisonOperators.Eq:
                return invert ? Condition.NotEqual : Condition.Equal;
            case ComparisonOperators.NotEq:
                return invert ? Condition.Equal : Condition.NotEqual;
            case ComparisonOperators.Gt:
                if (invert)
                {
                    return isFloat ? Condition.BelowOrEqual : Condition.LessOrEqual;
                }
                else
                {
                    return isFloat ? Condition.Above : Condition.Greater;
                }
            case ComparisonOperators.GtE:
                if (invert)
                {
                    return isFloat ? Condition.Below : Condition.Less;
                }
                else
                {
                    return isFloat ? Condition.AboveOrEqual : Condition.GreaterOrEqual;
                }
            case ComparisonOperators.Lt:
                if (invert)
                {
                    return isFloat ? Condition.AboveOrEqual : Condition.GreaterOrEqual;
                }
                else
                {
                    return isFloat ? Condition.Below : Condition.Less;
                }
            case ComparisonOperators.LtE:
                if (invert)
                {
                    return isFloat ? Condition.Above : Condition.Greater;
                }
                else
                {
                    return isFloat ? Condition.BelowOrEqual : Condition.LessOrEqual;
                }
            default:
                throw new NotImplementedException();
        }
    }
}