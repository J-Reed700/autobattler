namespace AstralBreach.Domain.Primitives;

public readonly record struct CommanderDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public CommanderDefId(string value) => _value = IdValues.RequireName(value, nameof(CommanderDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(CommanderDefId));

    public override string ToString() => Value;
}
