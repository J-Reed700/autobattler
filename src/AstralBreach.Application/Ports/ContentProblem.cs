using System.Globalization;

namespace AstralBreach.Application.Ports;

/// <summary>
/// One content defect. <paramref name="Location"/> names the file and the path to the field in the catalog model,
/// e.g. <c>cards.json: Cards[card_x].OrderEffects[0].Targets.Radius</c> (see <see cref="ContentLocation"/>);
/// <paramref name="Value"/> is the offending value, kind, field name, ID or amount (for a list too short, its count
/// and the minimum), empty when something required is absent.
/// </summary>
public sealed record ContentProblem(ContentProblemKind Kind, string Location, string Value)
{
    /// <summary>The list at <paramref name="location"/> holds <paramref name="count"/> entries, under <paramref name="minimum"/>.</summary>
    public static ContentProblem TooFewEntries(string location, int count, int minimum) =>
        new(ContentProblemKind.TooFewEntries, location,
            string.Create(CultureInfo.InvariantCulture, $"{count}, under the minimum of {minimum}"));

    public override string ToString() => Value.Length == 0
        ? $"{Kind} at {Location}"
        : $"{Kind} at {Location}: '{Value}'";
}
