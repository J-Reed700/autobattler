namespace AstralBreach.Domain.Primitives;

public readonly record struct EnchantmentDefId(string Value)
{
    public override string ToString() => Value;
}
