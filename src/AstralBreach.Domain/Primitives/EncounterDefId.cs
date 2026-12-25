namespace AstralBreach.Domain.Primitives;

public readonly record struct EncounterDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public EncounterDefId(string value) => _value = IdValues.RequireName(value, nameof(EncounterDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(EncounterDefId));

    public override string ToString() => Value;
}
