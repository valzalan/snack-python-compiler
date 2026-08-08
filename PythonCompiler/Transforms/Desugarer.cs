using PythonCompiler.Parsing;
using Attribute = PythonCompiler.Parsing.Attribute;

namespace PythonCompiler.Transforms;

public class Desugarer
{
    private List<Node> _nodes = [];
    
    public void Run(Module module)
    {
        VisitNodes(module.Body);
        module.Body = _nodes;
    }
    
    private void VisitNodes(List<Node> nodes)
    {
        foreach (var node in nodes)
        {
            VisitNode(node);
        }
    }

    private void VisitNode(Node node)
    {
        switch (node)
        {
            case Assign assign: 
                VisitAssign(assign);
                break;
            default:
                _nodes.Add(node);
                break;
        }
    }

    private void VisitAssign(Assign assign)
    {
        if (assign.Value is ListComprehension listComp)
        {
            _nodes.AddRange(DesugarListComprehension(assign.Targets[0], listComp));
        }
        else
        {
            _nodes.Add(assign);
        }
    }
    
    // Most common placement of listComps:
    // - RHS of assignment: result = [f(x) for x in items]
    // - Function arguments: sum([...]), max(...), dict(...) etc.
    // - Return statements: return [row for row in rows if row.active]
    // - Inside other collection literals / nested comps: [[...] for ... ] or flattening [x for row in grid for x in row]
    // - Loop iterables and conditions: for item in [x for x in xs if pred(x)]:
    //TODO: List comprehensions can appear anywhere an expression can appear. We have to handle every scenario eventually
    
    //NOTE: Comprehensions have their own scope:
    // - Generally do inline rewrites, and rename the target to something that is not a valid python id (eg.: "._listComp0" or "_comp$0").
    //   This solves the shadowing issue
    // - In class bodies we will have to synthesize a nested function instead, because the comp shouldn't be able to read class variables.
    
    
    private List<Node> DesugarListComprehension(Node target, ListComprehension listComp)
    {
        var result = new List<Node>();
        result.Add(new Assign(target, new ListLiteral()));
        foreach (var generator in listComp.Generators)
        {
            var forBody = new List<Node>();
            var appendStmt = new Call(new Attribute(target, "append"), [listComp.Element]);
            if (generator.Ifs.Count > 0)
            {
                foreach (var test in generator.Ifs)
                {
                    forBody.Add(new If(test, [appendStmt]));
                }
            }
            else
            {
                forBody.Add(appendStmt);
            }
            
            result.Add(new For(generator.Target, generator.Iterable, forBody));
        }
        return result;
    }
}