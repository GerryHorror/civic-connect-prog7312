namespace CivicConnect.Algorithms.Trees;

// AVL tree implementation for self-balancing binary search tree operations
// Maintains O(log n) height through rotation operations after insertions
// Each node stores height for balance factor calculation
public sealed class AvlTree<T> where T : IComparable<T>
{
    private AvlNode? _root;

    // Insert value whilst maintaining AVL balance property
    // Returns true if inserted, false if duplicate
    public bool Insert(T value)
    {
        var (newRoot, inserted) = InsertRecursive(_root, value);
        _root = newRoot;
        return inserted;
    }

    // Recursive insert with rebalancing on the way up
    private (AvlNode node, bool inserted) InsertRecursive(AvlNode? node, T value)
    {
        // Base case: insert new node here
        if (node is null)
        {
            return (new AvlNode(value), true);
        }

        var comparison = value.CompareTo(node.Value);

        if (comparison < 0)
        {
            var (newLeft, inserted) = InsertRecursive(node.Left, value);
            node.Left = newLeft;
            if (!inserted) return (node, false);
        }
        else if (comparison > 0)
        {
            var (newRight, inserted) = InsertRecursive(node.Right, value);
            node.Right = newRight;
            if (!inserted) return (node, false);
        }
        else
        {
            // Duplicate value, do not insert
            return (node, false);
        }

        // Update height after insertion
        node.UpdateHeight();

        // Rebalance if necessary
        return (Rebalance(node), true);
    }

    // In-order traversal yields sorted sequence
    public IEnumerable<T> InOrderTraversal()
    {
        return InOrderRecursive(_root);
    }

    private IEnumerable<T> InOrderRecursive(AvlNode? node)
    {
        if (node is null) yield break;

        foreach (var value in InOrderRecursive(node.Left))
        {
            yield return value;
        }

        yield return node.Value;

        foreach (var value in InOrderRecursive(node.Right))
        {
            yield return value;
        }
    }

    // Pre-order traversal for structural inspection
    public IEnumerable<T> PreOrderTraversal()
    {
        return PreOrderRecursive(_root);
    }

    private IEnumerable<T> PreOrderRecursive(AvlNode? node)
    {
        if (node is null) yield break;

        yield return node.Value;

        foreach (var value in PreOrderRecursive(node.Left))
        {
            yield return value;
        }

        foreach (var value in PreOrderRecursive(node.Right))
        {
            yield return value;
        }
    }

    // Post-order traversal for cleanup operations
    public IEnumerable<T> PostOrderTraversal()
    {
        return PostOrderRecursive(_root);
    }

    private IEnumerable<T> PostOrderRecursive(AvlNode? node)
    {
        if (node is null) yield break;

        foreach (var value in PostOrderRecursive(node.Left))
        {
            yield return value;
        }

        foreach (var value in PostOrderRecursive(node.Right))
        {
            yield return value;
        }

        yield return node.Value;
    }

    // Rebalance node if balance factor exceeds AVL threshold of ±1.
    // Balance factor is calculated as (left subtree height) - (right subtree height).
    // A balance factor > 1 indicates the left subtree is too tall (left-heavy).
    // A balance factor < -1 indicates the right subtree is too tall (right-heavy).
    // AVL trees maintain O(log n) operations by keeping the tree height-balanced through rotations.
    private AvlNode Rebalance(AvlNode node)
    {
        var balance = node.BalanceFactor;

        // Left-heavy subtree (balance factor > 1 means left height exceeds right by more than 1)
        if (balance > 1)
        {
            // Left-Right case: left child is right-heavy (negative balance factor)
            // This creates a "kink" that must be straightened with a double rotation.
            // First rotate the left child left to convert to Left-Left case.
            if (node.Left!.BalanceFactor < 0)
            {
                node.Left = RotateLeft(node.Left);
            }
            // Left-Left case: left child is left-heavy or balanced
            // A single right rotation around the current node restores balance.
            return RotateRight(node);
        }

        // Right-heavy subtree (balance factor < -1 means right height exceeds left by more than 1)
        if (balance < -1)
        {
            // Right-Left case: right child is left-heavy (positive balance factor)
            // This creates a "kink" requiring a double rotation.
            // First rotate the right child right to convert to Right-Right case.
            if (node.Right!.BalanceFactor > 0)
            {
                node.Right = RotateRight(node.Right);
            }
            // Right-Right case: right child is right-heavy or balanced
            // A single left rotation around the current node restores balance.
            return RotateLeft(node);
        }

        // Balance factor is within [-1, 1], tree is already balanced
        return node;
    }

    // Right rotation for left-heavy trees
    private AvlNode RotateRight(AvlNode node)
    {
        var newRoot = node.Left!;
        node.Left = newRoot.Right;
        newRoot.Right = node;

        // Update heights bottom-up
        node.UpdateHeight();
        newRoot.UpdateHeight();

        return newRoot;
    }

    // Left rotation for right-heavy trees
    private AvlNode RotateLeft(AvlNode node)
    {
        var newRoot = node.Right!;
        node.Right = newRoot.Left;
        newRoot.Left = node;

        // Update heights bottom-up
        node.UpdateHeight();
        newRoot.UpdateHeight();

        return newRoot;
    }

    // Get tree height (O(1) from cached root height)
    public int Height => _root?.Height ?? 0;

    // Check if tree is empty
    public bool IsEmpty => _root is null;

    // Count total nodes in tree
    public int Count => CountNodes(_root);

    private int CountNodes(AvlNode? node)
    {
        if (node is null) return 0;
        return 1 + CountNodes(node.Left) + CountNodes(node.Right);
    }

    // AVL tree node with height tracking
    private sealed class AvlNode
    {
        public T Value { get; }
        public AvlNode? Left { get; set; }
        public AvlNode? Right { get; set; }
        public int Height { get; private set; }

        public AvlNode(T value)
        {
            Value = value;
            Height = 1; // Leaf nodes have height 1
        }

        // Update height based on children heights
        public void UpdateHeight()
        {
            var leftHeight = Left?.Height ?? 0;
            var rightHeight = Right?.Height ?? 0;
            Height = 1 + Math.Max(leftHeight, rightHeight);
        }

        // Balance factor = left height - right height
        // Positive means left-heavy, negative means right-heavy
        public int BalanceFactor
        {
            get
            {
                var leftHeight = Left?.Height ?? 0;
                var rightHeight = Right?.Height ?? 0;
                return leftHeight - rightHeight;
            }
        }
    }
}
