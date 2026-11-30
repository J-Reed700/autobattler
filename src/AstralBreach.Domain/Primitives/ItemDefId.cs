namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct ItemDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(ItemDefId));

    public override string ToString() => Value;
}
