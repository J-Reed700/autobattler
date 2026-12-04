namespace AstralBreach.Domain.Primitives;

/// <summary>The ID a run is known by; see <see cref="Run.RunIds"/> for how one is made.</summary>
/// <exception cref="InvalidIdException">The value is blank.</exception>
public readonly record struct RunId(string Value)
{
    public string Value { get; } = IdValues.RequireName(Value, nameof(RunId));

    public override string ToString() => Value;
}
