namespace AstralBreach.Domain.Primitives;

public readonly record struct EnchantmentDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public EnchantmentDefId(string value) => _value = IdValues.RequireName(value, nameof(EnchantmentDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(EnchantmentDefId));

    public override string ToString() => Value;
}
