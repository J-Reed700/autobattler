using PixelForge.Rendering;

/// <summary>
/// One ladder row: a design spec's standard, elite and champion, with one camera fitted to all three, so the tiers stand
/// on one ground line at one pixel scale and the champion's extra size shows.
/// </summary>
public sealed record LadderRow(string Unit, IReadOnlyList<Source> Tiers, OrthoCamera Camera)
{
    /// <summary>The empty pixels kept round a fitted figure, on the ladder and on the board alike.</summary>
    public static readonly FrameMargins Margins = new(Left: 6, Top: 6, Right: 6, Bottom: 6);

    /// <summary>The standard, elite and champion sources of <paramref name="spec"/> ("u:goblin:Sword_Idle:0.3"), in tier order.</summary>
    public static IReadOnlyList<Source> TiersOf(string spec)
    {
        string[] p = spec.Split(':');
        return new[] { "", "@elite", "@champion" }.Select(t => Source.Parse(string.Join(':', p.Select((s, i) => i == 1 ? s + t : s)))).ToList();
    }

    /// <summary>The row for <paramref name="spec"/>, fitted to a square <paramref name="size"/> pixels across.</summary>
    public static LadderRow Of(string spec, int size)
    {
        IReadOnlyList<Source> tiers = TiersOf(spec);
        var cam = MeshProto.Fit(MeshProto.Points(tiers.SelectMany(t => t.Pose(t.Phase)).ToList()), size, size, Margins);
        return new LadderRow(spec.Split(':')[1], tiers, cam);
    }
}
