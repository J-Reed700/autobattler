namespace AstralBreach.Domain.Primitives;

public readonly record struct CosmeticDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public CosmeticDefId(string value) => _value = IdValues.RequireName(value, nameof(CosmeticDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(CosmeticDefId));

    public override string ToString() => Value;
}
