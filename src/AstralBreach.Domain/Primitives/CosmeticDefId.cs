namespace AstralBreach.Domain.Primitives;

/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct CosmeticDefId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(CosmeticDefId));

    public override string ToString() => Value;
}
