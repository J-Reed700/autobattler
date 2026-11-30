namespace AstralBreach.Domain.Primitives;

public readonly record struct AnomalyEventDefId(string Value)
{
    public override string ToString() => Value;
}
