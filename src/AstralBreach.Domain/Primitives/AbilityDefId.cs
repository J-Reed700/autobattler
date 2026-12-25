namespace AstralBreach.Domain.Primitives;

public readonly record struct AbilityDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public AbilityDefId(string value) => _value = IdValues.RequireName(value, nameof(AbilityDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(AbilityDefId));

    public override string ToString() => Value;
}
