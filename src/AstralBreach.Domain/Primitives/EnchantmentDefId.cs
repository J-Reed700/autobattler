namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct EnchantmentDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(EnchantmentDefId));

    public override string ToString() => Value;
}
