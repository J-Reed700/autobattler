namespace AstralBreach.Domain.Primitives;

public readonly record struct AbilityDefId(string Value)
{
    public override string ToString() => Value;
}
