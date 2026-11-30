namespace AstralBreach.Domain.Primitives;

public readonly record struct ItemDefId(string Value)
{
    public override string ToString() => Value;
}
