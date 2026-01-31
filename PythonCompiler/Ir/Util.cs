using PythonCompiler.Assembly;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Ir;

public static class Util
{
    public static Condition ToConditionCode(this ComparisonOperator op)
    {
        switch (op)
        {
            case ComparisonOperators.Eq:
                return Condition.Equal;
            case ComparisonOperators.NotEq:
                return Condition.NotEqual;
            case ComparisonOperators.Gt:
                return Condition.Greater;
            case ComparisonOperators.GtE:
                return Condition.GreaterOrEqual;
            case ComparisonOperators.Lt:
                return Condition.Less;
            case ComparisonOperators.LtE:
                return Condition.LessOrEqual;
            default:
                throw new NotImplementedException();
        }
    }
}