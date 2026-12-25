namespace AstralBreach.Domain.Primitives;

public readonly record struct RelicDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public RelicDefId(string value) => _value = IdValues.RequireName(value, nameof(RelicDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(RelicDefId));

    public override string ToString() => Value;
}
