namespace CivicConnect.Algorithms.Graphs;

// Provides deterministic BFS traversal for workflow tracking.
public static class GraphTraversal
{
    // Performs breadth-first search traversal from a starting node.
    // Time complexity: O(V + E) where V is vertices and E is edges.
    public static IReadOnlyList<string> BreadthFirst(Graph graph, string start)
    {
        if (graph is null) throw new ArgumentNullException(nameof(graph));
        if (string.IsNullOrWhiteSpace(start)) throw new ArgumentException("Start node required.", nameof(start));

        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var queue = new Queue<string>();
        var route = new List<string>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            route.Add(node);

            if (!graph.Adjacency.TryGetValue(node, out var edges)) continue;

            foreach (var edge in edges.OrderBy(e => e.Weight))
            {
                if (visited.Add(edge.To))
                {
                    queue.Enqueue(edge.To);
                }
            }
        }

        return route;
    }
}
