namespace AstralBreach.Domain.Primitives;

public readonly record struct UnitDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public UnitDefId(string value) => _value = IdValues.RequireName(value, nameof(UnitDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(UnitDefId));

    public override string ToString() => Value;
}
