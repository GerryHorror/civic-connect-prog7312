namespace CivicConnect.Algorithms.Sorting;

public interface IBasicSorter<T>
{
    // Sorts the given linked list in-place using the provided comparison
    void Sort(LinkedList<T> list, Comparison<T> compare);
}