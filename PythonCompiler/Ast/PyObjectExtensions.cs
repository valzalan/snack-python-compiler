using Python.Runtime;

namespace PythonCompiler.Ast;

public static class PyObjectExtensions
{
    public static List<T> ToNodeList<T>(this PyObject obj) where T : Node
    {
        return obj.ToNodeList().Cast<T>().ToList();
    }

    public static List<Node> ToNodeList(this PyObject obj)
    {
        var result = new List<Node>();
        for (var i = 0; i < obj.Length(); i++)
        {
            var pyItem = obj.GetItem(i);
            result.Add(pyItem.ToNode());
        }
        return result;
    }

    public static T ToNode<T>(this PyObject obj) where T : Node
    {
        return (T) obj.ToNode();
    }

    public static Node ToNode(this PyObject pyObject)
    {
        var typeName = pyObject.GetPythonType().Name;
        switch (typeName)
        {
            // RootNodes
            case "Module":
                return new Module(pyObject);

            // LiteralNodes
            case "Constant":
                return new Constant(pyObject);
            case "int":
                return new IntConstant(pyObject);
            case "float":
                return new FloatConstant(pyObject);
            case "str":
                return new StringConstant(pyObject);
            case "bool":
                return new BoolConstant(pyObject);
            case "NoneType":
                return new NoneConstant();
            case "List":
                return new List(pyObject);
            case "Tuple":
                return new Tuple(pyObject);
            case "Dict":
                return new Dict(pyObject);
            case "Set":
                return new Set(pyObject);

            // VariableNodes
            case "Name":
                return new Name(pyObject);

            case "Store":
                return new Store();
            case "Load":
                return new Load();
            case "Del":
                return new Del();

            // ExpressionNodes
            case "Expr":
                return new Expr(pyObject);
            case "Call":
                return new Call(pyObject);
            case "Attribute":
                return new Attribute(pyObject);
            case "UnaryOp":
                return new UnaryOp(pyObject);
            case "UAdd":
                return new UnaryOperators.UAdd();
            case "USub":
                return new UnaryOperators.USub();
            case "Not":
                return new UnaryOperators.Not();
            case "Invert":
                return new UnaryOperators.Invert();

            case "BinOp":
                return new BinOp(pyObject);
            case "Add":
                return new BinaryOperators.Add();
            case "Sub":
                return new BinaryOperators.Sub();
            case "Div":
                return new BinaryOperators.Div();
            case "Mult":
                return new BinaryOperators.Mult();
            case "Mod":
                return new BinaryOperators.Mod();
            case "Pow":
                return new BinaryOperators.Pow();
            case "FloorDiv":
                return new BinaryOperators.FloorDiv();
            case "MatMult":
                return new BinaryOperators.MatMult();
            case "BitAnd":
                return new BinaryOperators.BitAnd();
            case "BitOr":
                return new BinaryOperators.BitOr();
            case "BitXor":
                return new BinaryOperators.BitXor();
            case "LShift":
                return new BinaryOperators.LShift();
            case "RShift":
                return new BinaryOperators.RShift();

            case "BoolOp":
                return new BoolOp(pyObject);
            case "And":
                return new BooleanOperators.And();
            case "Or":
                return new BooleanOperators.Or();

            case "Compare":
                return new Compare(pyObject);
            case "Eq":
                return new ComparisonOperators.Eq();
            case "NotEq":
                return new ComparisonOperators.NotEq();
            case "Lt":
                return new ComparisonOperators.Lt();
            case "LtE":
                return new ComparisonOperators.LtE();
            case "Gt":
                return new ComparisonOperators.Gt();
            case "GtE":
                return new ComparisonOperators.GtE();
            case "In":
                return new ComparisonOperators.In();
            case "NotIn":
                return new ComparisonOperators.NotIn();

            // SubscriptNodes
            case "Subscript":
                return new Subscript(pyObject);
            case "Slice":
                return new Slice(pyObject);

            // ComprehensionNodes

            // StatementNodes
            case "Assign":
                return new Assign(pyObject);
            case "AugAssign":
                return new AugAssign(pyObject);
            case "Return":
                return new Return(pyObject);
            case "Break":
                return new Break();
            case "Continue":
                return new Continue();
            case "Pass":
                return new Pass();
            case "Global":
                return new Global(pyObject);
            case "Nonlocal":
                return new Nonlocal(pyObject);

            // ImportNodes

            // ControlFlowNodes
            case "If":
                return new If(pyObject);
            case "For":
                return new For(pyObject);
            case "While":
                return new While(pyObject);

            // PatternMatchingNodes

            // TypeParameterNodes

            // DefinitionNodes
            case "FunctionDef":
                return new FunctionDef(pyObject);
            case "arguments":
                return new Arguments(pyObject);
            case "arg":
                return new Arg(pyObject);
            case "keyword":
                return new Keyword(pyObject);
            case "ClassDef":
                return new ClassDef(pyObject);

            default:
                throw new NotImplementedException();
        }
    }
}