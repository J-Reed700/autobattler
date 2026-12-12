namespace AstralBreach.Gate.Ab;

/// <summary>A category a mode, act and tier had fights in at the base and has none of at the tip.</summary>
internal sealed record VanishedCategory(SpreadGroup Group, string Label, int BaseCount)
{
    public override string ToString() => $"{Group} has no {Label} fight left (the base had {BaseCount})";
}
