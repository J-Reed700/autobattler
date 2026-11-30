namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct AnomalyEventDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(AnomalyEventDefId));

    public override string ToString() => Value;
}
