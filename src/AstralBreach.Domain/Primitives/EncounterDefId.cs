namespace AstralBreach.Domain.Primitives;

public readonly record struct EncounterDefId(string Value)
{
    public override string ToString() => Value;
}
