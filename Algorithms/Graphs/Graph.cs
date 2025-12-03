namespace CivicConnect.Algorithms.Graphs;

// Simple undirected weighted graph used to model request workflows.
public sealed class Graph
{
    private readonly Dictionary<string, List<Edge>> _adjacency = new(StringComparer.OrdinalIgnoreCase);

    // Adds an undirected weighted edge between two nodes.
    // Creates both directions for bidirectional traversal. Time complexity: O(1).
    public void AddEdge(string from, string to, int weight)
    {
        if (string.IsNullOrWhiteSpace(from)) throw new ArgumentException("From node required.", nameof(from));
        if (string.IsNullOrWhiteSpace(to)) throw new ArgumentException("To node required.", nameof(to));
        if (weight < 0) throw new ArgumentOutOfRangeException(nameof(weight));

        AddDirectedEdge(from, to, weight);
        AddDirectedEdge(to, from, weight);
    }

    private void AddDirectedEdge(string from, string to, int weight)
    {
        if (!_adjacency.TryGetValue(from, out var edges))
        {
            edges = new List<Edge>();
            _adjacency[from] = edges;
        }
        edges.Add(new Edge(to, weight));
    }

    // Gets the adjacency list representation of the graph.
    public IReadOnlyDictionary<string, List<Edge>> Adjacency => _adjacency;

    public readonly record struct Edge(string To, int Weight);
}
