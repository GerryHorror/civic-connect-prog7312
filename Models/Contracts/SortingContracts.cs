namespace CivicConnect.Models.Contracts;

// Supported sorting algorithms for issues
public enum SortAlgorithm
{
    Bubble = 1,    // Bubble sort
    Insertion = 2, // Insertion sort
    Selection = 3  // Selection sort
}

// Keys you can sort issues by
public enum SortKey
{
    CreatedAt = 1, // Sort by creation date
    Priority = 2,  // Sort by priority
    Category = 3   // Sort by category
}

// Options for sorting issues (algorithm, key, direction)
public sealed class SortOptions
{
    // Which sorting algorithm to use
    public SortAlgorithm Algorithm { get; init; } = SortAlgorithm.Bubble;

    // Which property to sort by
    public SortKey Key { get; init; } = SortKey.CreatedAt;

    // True for descending order, false for ascending
    public bool Descending { get; init; } = false;
}