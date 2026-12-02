namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct EncounterDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(EncounterDefId));

    public override string ToString() => Value;
}
