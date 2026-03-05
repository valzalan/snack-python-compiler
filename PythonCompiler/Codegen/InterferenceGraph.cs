namespace PythonCompiler.Codegen;

//TODO: Update to handle real registers as well?
public class InterferenceGraph
{
    Dictionary<int, HashSet<int>> _edges = new();

    public void AddNode(int n)
    {
        if (_edges.TryAdd(n, []) && MaxDegree == 0)
        {
            MaxDegreeNodes.Add(n);
        }
    }

    public void AddEdge(int a, int b)
    {
        if (a == b) return;
        _edges[a].Add(b);
        _edges[b].Add(a);

        CalculateMaxDegree();
    }

    public bool TryGetNode(int maxDegree, out int node)
    {
        foreach (var pair in _edges)
        {
            if (pair.Value.Count <= maxDegree)
            {
                node = pair.Key;
                return true;
            }
        }

        node = -1;
        return false;
    }

    private void CalculateMaxDegree()
    {
        var maxDegree = 0;
        var nodes = new HashSet<int>();

        foreach (var pair in _edges)
        {
            var degree = pair.Value.Count;
            if (degree > maxDegree)
            {
                maxDegree = degree;
                nodes.Clear();
                nodes.Add(pair.Key);
            }
            if (degree == maxDegree)
            {
                nodes.Add(pair.Key);
            }
        }

        MaxDegree = maxDegree;
        MaxDegreeNodes = nodes.ToList();
    }

    public bool ContainsNode(int n) => _edges.ContainsKey(n);

    public HashSet<int> Neighbors(int n) => _edges[n];

    public bool IsEmpty => _edges.Count == 0;

    public void RemoveNode(int n)
    {
        if (!_edges.ContainsKey(n))
        {
            return;
        }

        foreach (var neighbor in Neighbors(n))
        {
            _edges[neighbor].Remove(n);
        }

        _edges.Remove(n);

        CalculateMaxDegree();
    }

    public int MaxDegree { get; private set; }
    public List<int> MaxDegreeNodes { get; private set; } = [];

    public InterferenceGraph Copy()
    {
        var copy = new InterferenceGraph();
        foreach (var node in _edges.Keys)
        {
            copy.AddNode(node);
        }
        foreach (var pair in _edges)
        {
            foreach (var edge in pair.Value)
            {
                copy.AddEdge(pair.Key, edge);
            }
        }
        return copy;
    }
}