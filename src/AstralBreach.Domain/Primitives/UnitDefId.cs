namespace AstralBreach.Domain.Primitives;

public readonly record struct UnitDefId(string Value)
{
    public override string ToString() => Value;
}
