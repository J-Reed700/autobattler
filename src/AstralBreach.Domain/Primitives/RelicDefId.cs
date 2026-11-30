namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct RelicDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(RelicDefId));

    public override string ToString() => Value;
}
