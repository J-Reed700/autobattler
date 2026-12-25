namespace AstralBreach.Domain.Primitives;

public readonly record struct CardInstanceId : IComparable<CardInstanceId>
{
    private readonly int _value;

    /// <exception cref="InvalidIdException">The value is below the first allocated ID.</exception>
    public CardInstanceId(int value) => _value = IdValues.RequireAllocated(value, nameof(CardInstanceId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public int Value => _value >= IdValues.FirstAllocated ? _value : throw IdValues.Uninitialized(nameof(CardInstanceId));

    public int CompareTo(CardInstanceId other) => Value.CompareTo(other.Value);
    public static bool operator <(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) < 0;
    public static bool operator <=(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) <= 0;
    public static bool operator >(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) > 0;
    public static bool operator >=(CardInstanceId left, CardInstanceId right) => left.CompareTo(right) >= 0;
    public override string ToString() => $"Card#{Value}";
}
