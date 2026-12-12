using System.Collections.Frozen;

namespace AstralBreach.Gate.Ab;

/// <summary>
/// The report's columns that name a row (who fought what, which card, which unit), by which rows are matched across
/// the two reports whatever order they print in, and the columns that rate a row, whose change is a flip.
/// </summary>
internal static class ReportColumns
{
    public static readonly FrozenSet<string> Keys =
        new[] { "Commander", "Mode", "Act", "Encounter", "Tier", "CardId", "UnitDefId" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);

    public static readonly FrozenSet<string> Ratings = new[] { "Status", "Parity Status", "Flag" }.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
}
