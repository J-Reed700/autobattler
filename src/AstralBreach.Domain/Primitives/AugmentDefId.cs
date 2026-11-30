namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct AugmentDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(AugmentDefId));

    public override string ToString() => Value;
}
