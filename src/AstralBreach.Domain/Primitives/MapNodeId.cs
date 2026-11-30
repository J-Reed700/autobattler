namespace AstralBreach.Domain.Primitives;

public readonly record struct MapNodeId(int Value) : IComparable<MapNodeId>
{
    public int CompareTo(MapNodeId other) => Value.CompareTo(other.Value);
    public static bool operator <(MapNodeId left, MapNodeId right) => left.CompareTo(right) < 0;
    public static bool operator <=(MapNodeId left, MapNodeId right) => left.CompareTo(right) <= 0;
    public static bool operator >(MapNodeId left, MapNodeId right) => left.CompareTo(right) > 0;
    public static bool operator >=(MapNodeId left, MapNodeId right) => left.CompareTo(right) >= 0;
    public override string ToString() => $"Node#{Value}";
}
