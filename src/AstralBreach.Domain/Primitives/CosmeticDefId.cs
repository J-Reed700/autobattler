namespace AstralBreach.Domain.Primitives;

public readonly record struct CosmeticDefId(string Value)
{
    public override string ToString() => Value;
}
