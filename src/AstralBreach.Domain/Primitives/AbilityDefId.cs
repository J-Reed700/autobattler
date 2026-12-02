namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct AbilityDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(AbilityDefId));

    public override string ToString() => Value;
}
