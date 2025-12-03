namespace CivicConnect.Models.Domain;

// Value object representing priority on a simple 1-9 scale
// Implements comparisons to demonstrate operator overloading

public readonly record struct IssuePriority(int Value) : IComparable<IssuePriority>, IComparable
{
    public static readonly IssuePriority Low = new(1);
    public static readonly IssuePriority Medium = new(5);
    public static readonly IssuePriority High = new(9);
    
    public int CompareTo(IssuePriority other) => Value.CompareTo(other.Value);
    
    int IComparable.CompareTo(object? obj) => 
    obj is IssuePriority p ? CompareTo(p) : 
    throw new ArgumentException("Object is not an IssuePrioriy.", nameof(obj));
    
    public static bool operator >(IssuePriority left, IssuePriority right) => left.Value > right.Value;
    public static bool operator <(IssuePriority left, IssuePriority right) => left.Value < right.Value;
    public static bool operator >=(IssuePriority left, IssuePriority right) => left.Value >= right.Value;
    public static bool operator <=(IssuePriority left, IssuePriority right) => left.Value <= right.Value;

    public override string ToString() => Value switch
    {
        <= 2 => "Low",
        <= 6 => "Medium",
        _ => "High"
    };
}