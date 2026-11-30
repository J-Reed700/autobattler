namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct DoctrineDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(DoctrineDefId));

    public override string ToString() => Value;
}
