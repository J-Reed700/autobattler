namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct CommanderDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(CommanderDefId));

    public override string ToString() => Value;
}
