using CivicConnect.DataStructures;

namespace CivicConnect.Algorithms.Sorting;

// Implements selection sort for a linked list
public sealed class SelectionSorter<T> : IBasicSorter<T>
{
    // Sorts the linked list in-place using selection sort
    public void Sort(LinkedList<T> list, Comparison<T> compare)
    {
        // Go through each node in the list
        for (var i = list.First; i is not null; i = i.Next)
        {
            var min = i;
            // Find the node with the smallest value in the unsorted part
            for (var j = i.Next; j is not null; j = j.Next)
            {
                if (compare(j.Value, min.Value) < 0)
                    min = j;
            }
            // Swap current node with the smallest found, if needed
            if (!ReferenceEquals(min, i))
                LinkedListHelpers.SwapValues(i, min);
        }
    }
}