using CivicConnect.DataStructures;

namespace CivicConnect.Algorithms.Sorting;

// Implements bubble sort algorithm for sorting a linked list
public sealed class BubbleSorter<T> : IBasicSorter<T>
{
    // Sorts the linked list by comparing adjacent elements and swapping them if needed
    public void Sort(LinkedList<T> list, Comparison<T> compare)
    {
        // Empty list doesn't need sorting
        if (list.First is null) return;

        bool swapped;
        do
        {
            swapped = false;
            // Go through the list one element at a time
            for (var node = list.First; node?.Next is not null; node = node.Next)
            {
                // If current value is bigger than next value, swap them
                if (compare(node.Value, node.Next.Value) > 0)
                {
                    LinkedListHelpers.SwapValues(node, node.Next);
                    swapped = true;
                }
            }
        } while (swapped); // Keep going until no more swaps are needed
    }
}