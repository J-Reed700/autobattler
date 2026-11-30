namespace AstralBreach.Domain.Primitives;

public readonly record struct AugmentDefId(string Value)
{
    public override string ToString() => Value;
}
