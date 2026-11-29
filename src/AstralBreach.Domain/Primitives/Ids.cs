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

public readonly record struct CardInstanceId(int Value) : IComparable<CardInstanceId>
{
    public int CompareTo(CardInstanceId other) => Value.CompareTo(other.Value);
    public static bool operator <(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) < 0;
    public static bool operator <=(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) <= 0;
    public static bool operator >(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) > 0;
    public static bool operator >=(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) >= 0;
    public override string ToString() => $"Card#{Value}";
}

public readonly record struct MapNodeId(int Value) : IComparable<MapNodeId>
{
    public int CompareTo(MapNodeId other) => Value.CompareTo(other.Value);
    public static bool operator <(MapNodeId left, MapNodeId right) => left.CompareTo(right) < 0;
    public static bool operator <=(MapNodeId left, MapNodeId right) => left.CompareTo(right) <= 0;
    public static bool operator >(MapNodeId left, MapNodeId right) => left.CompareTo(right) > 0;
    public static bool operator >=(MapNodeId left, MapNodeId right) => left.CompareTo(right) >= 0;
    public override string ToString() => $"Node#{Value}";
}

public readonly record struct UnitDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct CardDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct AbilityDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct AugmentDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct RelicDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct EncounterDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct EnchantmentDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct CommanderDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct AnomalyEventDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct ItemDefId(string Value)
{
    public override string ToString() => Value;
}

public readonly record struct CosmeticDefId(string Value)
{
    public override string ToString() => Value;
}
