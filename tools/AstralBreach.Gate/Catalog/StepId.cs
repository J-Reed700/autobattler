using System.Text.RegularExpressions;

namespace AstralBreach.Gate.Catalog;

/// <summary>A step's name: what the report prints and the pass cache files it under, so it is a plain folder name.</summary>
internal sealed partial record StepId
{
    public StepId(string value)
    {
        Value = Plain().IsMatch(value) ? value : throw new ArgumentException($"'{value}' is not a step name: letters, digits and '-' only.", nameof(value));
    }

    public string Value { get; }

    public override string ToString() => Value;

    [GeneratedRegex("^[A-Za-z0-9][A-Za-z0-9-]*$")]
    private static partial Regex Plain();
}
