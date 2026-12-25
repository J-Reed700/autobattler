namespace AstralBreach.Domain.Primitives;

public readonly record struct AnomalyEventDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public AnomalyEventDefId(string value) => _value = IdValues.RequireName(value, nameof(AnomalyEventDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(AnomalyEventDefId));

    public override string ToString() => Value;
}
