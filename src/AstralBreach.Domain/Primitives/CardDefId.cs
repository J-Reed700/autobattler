namespace AstralBreach.Domain.Primitives;

public readonly record struct CardDefId(string Value)
{
    public override string ToString() => Value;
}
