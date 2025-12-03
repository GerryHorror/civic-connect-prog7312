namespace CivicConnect.Algorithms.Graphs;

// Kruskal-based MST for showing workflow optimisation.
public static class MinimumSpanningTree
{
    // Computes MST using Kruskal's algorithm with Union-Find for cycle detection.
    // Time complexity: O(E log E) for edge sorting.
    public static IReadOnlyList<(string From, string To, int Weight)> Kruskal(Graph graph)
    {
        var edges = new List<(string From, string To, int Weight)>();
        foreach (var (from, adjacency) in graph.Adjacency)
        {
            foreach (var edge in adjacency)
            {
                if (string.CompareOrdinal(from, edge.To) < 0)
                {
                    edges.Add((from, edge.To, edge.Weight));
                }
            }
        }

        edges.Sort((a, b) => a.Weight.CompareTo(b.Weight));

        var ds = new DisjointSet();
        foreach (var node in graph.Adjacency.Keys)
            ds.MakeSet(node);

        var mst = new List<(string From, string To, int Weight)>();
        foreach (var edge in edges)
        {
            if (ds.Find(edge.From) != ds.Find(edge.To))
            {
                mst.Add(edge);
                ds.Union(edge.From, edge.To);
            }
        }

        return mst;
    }

    // Union-Find data structure with path compression and union by rank for cycle detection.
    private sealed class DisjointSet
    {
        private readonly Dictionary<string, string> _parent = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _rank = new(StringComparer.OrdinalIgnoreCase);

        // Creates a new set containing a single item.
        public void MakeSet(string item)
        {
            _parent[item] = item;
            _rank[item] = 0;
        }

        // Finds the root of the set containing the item using path compression optimisation.
        // Path compression flattens the tree structure by making each node point directly to the root.
        // This is achieved by recursively finding the root, then updating the parent pointer on the way back.
        // For example, if we have a chain A→B→C→Root, after Find(A), all nodes point directly to Root.
        // This optimisation ensures nearly constant-time operations for future queries.
        // Time complexity: O(α(n)) where α is the inverse Ackermann function (effectively constant for practical inputs).
        public string Find(string item)
        {
            if (_parent[item] != item)
                _parent[item] = Find(_parent[item]);
            return _parent[item];
        }

        // Unites the sets containing items a and b using union by rank optimisation.
        // Union by rank always attaches the shorter tree under the root of the taller tree.
        // Rank is an upper bound on the tree height and only increases when two trees of equal rank merge.
        // This prevents the tree from becoming unbalanced and degrading to linear chains.
        // For example, merging a rank-2 tree with a rank-1 tree keeps the rank-2 tree as root (no rank change).
        // Only when two rank-2 trees merge does the resulting tree become rank-3.
        // Combined with path compression, this achieves O(α(n)) amortised time complexity.
        // Time complexity: O(α(n)) where α is the inverse Ackermann function.
        public void Union(string a, string b)
        {
            var rootA = Find(a);
            var rootB = Find(b);
            if (rootA == rootB) return;

            // Attach the smaller rank tree under the larger rank tree
            if (_rank[rootA] < _rank[rootB])
            {
                _parent[rootA] = rootB;
            }
            else if (_rank[rootA] > _rank[rootB])
            {
                _parent[rootB] = rootA;
            }
            else
            {
                // Equal ranks: arbitrarily choose rootA as new root and increment its rank
                _parent[rootB] = rootA;
                _rank[rootA]++;
            }
        }
    }
}
