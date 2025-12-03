namespace CivicConnect.Algorithms.Heaps;

// Min-heap implementation for prioritising service requests by urgency score.
public sealed class BinaryHeap<T>
{
    private readonly List<T> _items = new();
    private readonly Comparison<T> _comparison;

    public BinaryHeap(Comparison<T> comparison)
    {
        _comparison = comparison ?? throw new ArgumentNullException(nameof(comparison));
    }

    public int Count => _items.Count;

    // Inserts an item into the heap and maintains the heap property.
    // Time complexity: O(log n).
    public void Insert(T item)
    {
        _items.Add(item);
        HeapifyUp(_items.Count - 1);
    }

    // Extracts and removes the minimum item from the heap.
    // Time complexity: O(log n).
    public T ExtractMin()
    {
        if (_items.Count == 0) throw new InvalidOperationException("Heap is empty.");
        var min = _items[0];
        _items[0] = _items[^1];
        _items.RemoveAt(_items.Count - 1);
        HeapifyDown(0);
        return min;
    }

    // Extracts all items in sorted order without modifying the original heap.
    // Time complexity: O(n log n).
    public IEnumerable<T> DrainInOrder()
    {
        var snapshot = new BinaryHeap<T>(_comparison);
        snapshot._items.AddRange(_items);

        while (snapshot.Count > 0)
        {
            yield return snapshot.ExtractMin();
        }
    }

    // Rebuilds the heap in-place after bulk updates to the underlying list.
    public void Reheapify()
    {
        for (var i = (_items.Count / 2) - 1; i >= 0; i--)
        {
            HeapifyDown(i);
        }
    }

    // Restores heap property by moving an item upwards toward the root.
    // Used after inserting a new item at the end of the heap.
    // Parent index formula: (index - 1) / 2 gives the parent of a node in a zero-indexed array.
    // For example, children at indices 1 and 2 both have parent at (1-1)/2 = 0 and (2-1)/2 = 0.
    // Continues swapping with parent until heap property is satisfied or root is reached.
    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            var parent = (index - 1) / 2;
            if (_comparison(_items[index], _items[parent]) >= 0)
                break;
            (_items[index], _items[parent]) = (_items[parent], _items[index]);
            index = parent;
        }
    }

    // Restores heap property by moving an item downwards toward the leaves.
    // Used after removing the root and replacing it with the last item.
    // Left child formula: 2 * index + 1 (e.g., parent 0 has left child at 1, parent 1 has left child at 3)
    // Right child formula: 2 * index + 2 (e.g., parent 0 has right child at 2, parent 1 has right child at 4)
    // These formulas map a complete binary tree to a contiguous array representation.
    // Continues swapping with the smallest child until heap property is satisfied or a leaf is reached.
    private void HeapifyDown(int index)
    {
        while (true)
        {
            int left = 2 * index + 1;
            int right = 2 * index + 2;
            int smallest = index;

            if (left < _items.Count && _comparison(_items[left], _items[smallest]) < 0)
                smallest = left;
            if (right < _items.Count && _comparison(_items[right], _items[smallest]) < 0)
                smallest = right;

            if (smallest == index) break;

            (_items[index], _items[smallest]) = (_items[smallest], _items[index]);
            index = smallest;
        }
    }
}
