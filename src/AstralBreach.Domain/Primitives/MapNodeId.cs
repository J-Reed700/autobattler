namespace AstralBreach.Domain.Primitives;

public readonly record struct MapNodeId : IComparable<MapNodeId>
{
    private readonly int _value;

    /// <exception cref="InvalidIdException">The value is below the first allocated ID.</exception>
    public MapNodeId(int value) => _value = IdValues.RequireAllocated(value, nameof(MapNodeId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public int Value => _value >= IdValues.FirstAllocated ? _value : throw IdValues.Uninitialized(nameof(MapNodeId));

    public int CompareTo(MapNodeId other) => Value.CompareTo(other.Value);
    public static bool operator <(MapNodeId left, MapNodeId right) => left.CompareTo(right) < 0;
    public static bool operator <=(MapNodeId left, MapNodeId right) => left.CompareTo(right) <= 0;
    public static bool operator >(MapNodeId left, MapNodeId right) => left.CompareTo(right) > 0;
    public static bool operator >=(MapNodeId left, MapNodeId right) => left.CompareTo(right) >= 0;
    public override string ToString() => $"Node#{Value}";
}
