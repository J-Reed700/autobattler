namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct CardDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(CardDefId));

    public override string ToString() => Value;
}
