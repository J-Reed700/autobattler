namespace AstralBreach.Domain.Primitives;

/// <summary>
/// The ID a card has in a run's deck: counted up from <see cref="First"/> as cards join, and never given back, so each
/// card in a run keeps an ID of its own.
/// </summary>
public readonly record struct RunCardId : IComparable<RunCardId>
{
    private readonly int _value;

    /// <summary>The ID the first card to join a run's deck takes.</summary>
    public static RunCardId First { get; } = new(IdValues.FirstAllocated);

    /// <exception cref="InvalidIdException">The value is below the first allocated ID.</exception>
    public RunCardId(int value) => _value = IdValues.RequireAllocated(value, nameof(RunCardId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public int Value => _value >= IdValues.FirstAllocated ? _value : throw IdValues.Uninitialized(nameof(RunCardId));

    /// <summary>The ID the card to join after this one takes.</summary>
    public RunCardId Next() => new(Value + 1);

    public int CompareTo(RunCardId other) => Value.CompareTo(other.Value);
    public static bool operator <(RunCardId left, RunCardId right) => left.CompareTo(right) < 0;
    public static bool operator <=(RunCardId left, RunCardId right) => left.CompareTo(right) <= 0;
    public static bool operator >(RunCardId left, RunCardId right) => left.CompareTo(right) > 0;
    public static bool operator >=(RunCardId left, RunCardId right) => left.CompareTo(right) >= 0;
    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
