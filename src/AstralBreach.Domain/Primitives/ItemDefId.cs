namespace AstralBreach.Domain.Primitives;

public readonly record struct ItemDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public ItemDefId(string value) => _value = IdValues.RequireName(value, nameof(ItemDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(ItemDefId));

    public override string ToString() => Value;
}
