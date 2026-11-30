namespace AstralBreach.Domain.Primitives;

public readonly record struct RelicDefId(string Value)
{
    public override string ToString() => Value;
}
