namespace AstralBreach.Domain.Primitives;

public readonly record struct CommanderDefId(string Value)
{
    public override string ToString() => Value;
}
