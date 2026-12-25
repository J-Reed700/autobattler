namespace AstralBreach.Domain.Primitives;

/// <summary>The ID a run is known by; constructed by RunIds in the Run module.</summary>
public readonly record struct RunId
{
    private readonly string? _value;

    /// <exception cref="InvalidIdException">The value is blank.</exception>
    public RunId(string value) => _value = IdValues.RequireName(value, nameof(RunId));

    /// <exception cref="InvalidOperationException">This is <c>default</c>, not a constructed ID.</exception>
    public string Value => _value ?? throw IdValues.Uninitialized(nameof(RunId));

    public override string ToString() => Value;
}
