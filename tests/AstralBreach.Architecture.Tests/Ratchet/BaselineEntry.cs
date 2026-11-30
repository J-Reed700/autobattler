using System.Globalization;
using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Ratchet;

/// <summary>
/// One parsed baseline line: the violation <see cref="Key"/> (<c>rule | path | member</c>) it allows plus,
/// for size rules (<see cref="RuleNames.SizeRules"/>), the measure recorded when it was baselined. Matching
/// against current violations uses only <see cref="Key"/>; the measure is the exact current value, so growth
/// fails and a shrink must be locked in by regenerating. Parsing is lenient so a malformed line still
/// matches its key; <see cref="IsWellFormed"/> is what the format check enforces.
/// </summary>
/// <param name="Line">The raw line, for the order and duplicate checks.</param>
/// <param name="Rule">First column.</param>
/// <param name="Key">First three columns, exactly as <see cref="Violation.Key"/> renders them.</param>
/// <param name="Columns">Number of columns found (a fifth or later column is folded into the fourth).</param>
/// <param name="MeasureText">Raw fourth column, or <c>null</c> when the line has three columns.</param>
internal sealed record BaselineEntry(string Line, string Rule, string Key, int Columns, string? MeasureText)
{
    public const string Separator = " | ";
    private const int KeyColumns = 3;

    /// <summary>The recorded measure when the fourth column is a non-negative integer.</summary>
    public int? Measure =>
        int.TryParse(MeasureText, NumberStyles.None, CultureInfo.InvariantCulture, out int measure) ? measure : null;

    /// <summary>Known rule, three key columns, and a measure exactly when the rule is a size rule.</summary>
    public bool IsWellFormed =>
        Columns >= KeyColumns
        && RuleNames.All.Contains(Rule)
        && (RuleNames.SizeRules.Contains(Rule) ? Measure is not null : MeasureText is null);

    public static BaselineEntry Parse(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        string[] columns = line.Split(Separator, KeyColumns + 1);
        string key = string.Join(Separator, columns.Take(KeyColumns));
        string? measure = columns.Length > KeyColumns ? columns[KeyColumns] : null;
        return new BaselineEntry(line, columns[0], key, columns.Length, measure);
    }

    /// <summary>The baseline line for <paramref name="violation"/>: its key, plus its measure for size rules.</summary>
    public static string Format(Violation violation)
    {
        ArgumentNullException.ThrowIfNull(violation);
        return RuleNames.SizeRules.Contains(violation.Rule)
            ? string.Create(CultureInfo.InvariantCulture, $"{violation.Key}{Separator}{violation.Measure}")
            : violation.Key;
    }
}
