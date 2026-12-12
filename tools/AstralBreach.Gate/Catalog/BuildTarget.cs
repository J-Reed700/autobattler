namespace AstralBreach.Gate.Catalog;

/// <summary>A project built in one configuration.</summary>
internal sealed record BuildTarget(string Project, string Configuration)
{
    public override string ToString() => $"{Project} ({Configuration})";
}
