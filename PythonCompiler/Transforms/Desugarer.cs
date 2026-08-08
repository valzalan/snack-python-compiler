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
    
    //TODO: We shouldn't pass down the actual target.
    // We should synthesize a temp and when it's an assign, just assign the temp to the actual target?
    private List<Node> DesugarListComprehension(Node target, ListComprehension listComp)
    {
        Node body = new Call(new Attribute(target, "append"), [listComp.Element]);
        
        for (var i = listComp.Generators.Count - 1; i >= 0; i--)
        {
            var generator = listComp.Generators[i];
            for (var j = generator.Ifs.Count - 1; j >= 0; j--)
            {
                body = new If(generator.Ifs[j], [body]);
            }
            body = new For(generator.Target, generator.Iterable, [body]);
        }

        return
        [
            new Assign(target, new ListLiteral()),
            body,
        ];
    }
}