namespace AstralBreach.Domain.Primitives;

public readonly record struct DoctrineDefId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public DoctrineDefId(string value) => _value = IdValues.RequireName(value, nameof(DoctrineDefId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(DoctrineDefId));

    public override string ToString() => Value;
}
