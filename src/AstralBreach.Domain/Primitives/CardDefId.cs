namespace AstralBreach.Domain.Primitives;

public readonly record struct CardDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public CardDefId(string value) => _value = IdValues.RequireName(value, nameof(CardDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(CardDefId));

    public override string ToString() => Value;
}
