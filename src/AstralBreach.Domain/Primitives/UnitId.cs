namespace AstralBreach.Domain.Primitives;

public readonly record struct UnitId : IComparable<UnitId>
{
    private readonly int _value;

    /// <exception cref="InvalidIdException">The value is below the first allocated ID.</exception>
    public UnitId(int value) => _value = IdValues.RequireAllocated(value, nameof(UnitId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public int Value => _value >= IdValues.FirstAllocated ? _value : throw IdValues.Uninitialized(nameof(UnitId));

    public int CompareTo(UnitId other) => Value.CompareTo(other.Value);
    public static bool operator <(UnitId left, UnitId right) => left.CompareTo(right) < 0;
    public static bool operator <=(UnitId left, UnitId right) => left.CompareTo(right) <= 0;
    public static bool operator >(UnitId left, UnitId right) => left.CompareTo(right) > 0;
    public static bool operator >=(UnitId left, UnitId right) => left.CompareTo(right) >= 0;
    public override string ToString() => $"Unit#{Value}";
}
