namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct UnitDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(UnitDefId));

    public override string ToString() => Value;
}
