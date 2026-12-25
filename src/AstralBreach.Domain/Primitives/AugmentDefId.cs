namespace AstralBreach.Domain.Primitives;

public readonly record struct AugmentDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public AugmentDefId(string value) => _value = IdValues.RequireName(value, nameof(AugmentDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(AugmentDefId));

    public override string ToString() => Value;
}
