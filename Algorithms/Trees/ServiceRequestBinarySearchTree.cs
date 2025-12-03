using CivicConnect.Models.Domain;

namespace CivicConnect.Algorithms.Trees;

// Basic binary search tree keyed by request creation date for efficient lookup/sorting demos.
public sealed class ServiceRequestBinarySearchTree
{
    private TreeNode? _root;

    private sealed class TreeNode
    {
        public ServiceRequest Value { get; }
        public TreeNode? Left { get; set; }
        public TreeNode? Right { get; set; }

        public TreeNode(ServiceRequest value) => Value = value;
    }

    // Inserts a service request into the tree using creation date as the key.
    // Average O(log n), worst-case O(n) for unbalanced trees.
    public void Insert(ServiceRequest request)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));
        _root = Insert(_root, request);
    }

    private static TreeNode Insert(TreeNode? node, ServiceRequest request)
    {
        if (node is null) return new TreeNode(request);

        if (request.DateCreated <= node.Value.DateCreated)
        {
            node.Left = Insert(node.Left, request);
        }
        else
        {
            node.Right = Insert(node.Right, request);
        }

        return node;
    }

    // Performs iterative in-order traversal to produce chronologically sorted service requests.
    // Uses an explicit stack instead of recursion to avoid call stack overhead.
    // Algorithm:
    // 1. Push all left descendants onto the stack (going as far left as possible)
    // 2. Pop a node from the stack and yield its value (this is the next in sorted order)
    // 3. Move to the right child and repeat from step 1
    // This produces ascending order because: left subtree < node < right subtree.
    // The outer loop continues whilst there are either nodes on the stack (pending processing)
    // or we have a current node to explore (haven't finished walking left descendants).
    // Time complexity: O(n) - each node is pushed and popped exactly once.
    public IEnumerable<ServiceRequest> InOrderTraversal()
    {
        var stack = new Stack<TreeNode>();
        var current = _root;

        while (stack.Count > 0 || current is not null)
        {
            // Walk to the leftmost node, pushing all nodes encountered onto the stack
            while (current is not null)
            {
                stack.Push(current);
                current = current.Left;
            }

            // Pop the next node in sorted order (leftmost unprocessed node)
            current = stack.Pop();
            yield return current.Value;
            // Move to right subtree to continue traversal
            current = current.Right;
        }
    }
}
