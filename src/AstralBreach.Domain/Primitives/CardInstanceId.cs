namespace AstralBreach.Domain.Primitives;

public readonly record struct CardInstanceId(int Value) : IComparable<CardInstanceId>
{
    public int CompareTo(CardInstanceId other) => Value.CompareTo(other.Value);
    public static bool operator <(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) < 0;
    public static bool operator <=(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) <= 0;
    public static bool operator >(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) > 0;
    public static bool operator >=(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) >= 0;
    public override string ToString() => $"Card#{Value}";
}
