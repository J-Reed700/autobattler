namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// Everything one checkpoint compares. <see cref="Blocks"/> are the subject's state in tree order. <see cref="Resources"/>
/// are the resources those blocks refer to, keyed by their own content, so one key always carries the same text.
/// </summary>
internal sealed record GoldenState(IReadOnlyList<GoldenBlock> Blocks, IReadOnlyList<GoldenBlock> Resources)
{
    /// <summary>This state followed by <paramref name="blocks"/>, which the subject adds after its node tree.</summary>
    public GoldenState Append(IEnumerable<GoldenBlock> blocks) => this with { Blocks = [.. Blocks, .. blocks] };
}
