namespace AstralBreach.Domain.Primitives;

public readonly record struct UnitId(int Value) : IComparable<UnitId>
{
    public int CompareTo(UnitId other) => Value.CompareTo(other.Value);
    public static bool operator <(UnitId left, UnitId right) => left.CompareTo(right) < 0;
    public static bool operator <=(UnitId left, UnitId right) => left.CompareTo(right) <= 0;
    public static bool operator >(UnitId left, UnitId right) => left.CompareTo(right) > 0;
    public static bool operator >=(UnitId left, UnitId right) => left.CompareTo(right) >= 0;
    public override string ToString() => $"Unit#{Value}";
}
