namespace AstralBreach.Gate.Ab;

/// <summary>A cell whose value differs between the base and the tip; a change of a rating column is a flip.</summary>
internal sealed record CellChange(string Column, string Base, string Tip)
{
    public bool IsFlip => ReportColumns.Ratings.Contains(Column);

    public override string ToString() => $"{Column} {Base} -> {Tip}";
}
