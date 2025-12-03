namespace CivicConnect.Algorithms.Sorting;

// Implements insertion sort for a linked list
public class InsertionSorter<T> : IBasicSorter<T>
{
    // Sorts the linked list in-place using insertion sort
    public void Sort(LinkedList<T> list, Comparison<T> compare)
    {
        // If list is empty or has one item, nothing to do
        if (list.First?.Next is null) return;

        // Start from the second node and work forward
        for (var cur = list.First.Next; cur is not null; cur = cur.Next)
        {
            var key = cur.Value;
            var prev = cur.Previous;

            // Move values forward until the correct slot for 'key' appears
            while (prev is not null && compare(prev.Value, key) > 0)
            {
                prev.Next!.Value = prev.Value; // shift value forward
                prev = prev.Previous;
            }

            // Place 'key' in its correct spot
            if (prev is null)
                list.First!.Value = key;
            else
                prev.Next!.Value = key;
        }
    }
}
