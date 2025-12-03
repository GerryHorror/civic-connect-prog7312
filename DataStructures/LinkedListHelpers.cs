namespace CivicConnect.DataStructures;

// Helper methods for working with linked lists
public static class LinkedListHelpers
{
    // Swaps the values of two linked list nodes
    public static void SwapValues<T>(LinkedListNode<T> a, LinkedListNode<T> b)
    {
        (a.Value, b.Value) = (b.Value, a.Value);
    }
}