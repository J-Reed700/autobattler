using PixelForge.Rendering;

/// <summary>
/// The face check behind <c>scripts/look.sh</c>: for one design spec, how many of each face mark's ink pixels land, on each
/// tier as the ladder frames it and on the standard as the board frames it. The three tiers of one face should match,
/// and every ink pixel should land.
/// </summary>
public static class FaceCheck
{
    /// <summary>
    /// One line: the unit, then each mark on the standard, elite, champion and board as "landed/inks@x,y,wxh", the box
    /// the stamp is laid on in render pixels, followed by "~x,y;x,y" naming the ink pixels that do not land, if any.
    /// </summary>
    public static string Line(string spec, int ladder, int board)
    {
        var row = LadderRow.Of(spec, ladder);
        Source standard = row.Tiers[0];
        var boardCam = MeshProto.Fit(MeshProto.Points(standard.Pose(standard.Phase)), board, board, LadderRow.Margins);
        IEnumerable<string> cells = row.Tiers.Select(src => Cell(src, row.Camera)).Append(Cell(standard, boardCam));
        return $"{row.Unit}: {string.Join(" | ", cells)}";
    }

    /// <summary>One render's marks, or "-" for a unit with no face.</summary>
    private static string Cell(Source src, OrthoCamera cam)
    {
        var landings = MeshProto.Faces(src.Pose(src.Phase), cam, src.Look, src.Marks(src.Phase));
        return landings.Count == 0 ? "-" : string.Join(' ', landings.Select(Format));
    }

    /// <summary>One mark as the line prints it.</summary>
    private static string Format(FaceLanding l)
    {
        string dropped = l.Dropped.Count == 0 ? "" : "~" + string.Join(';', l.Dropped.Select(p => $"{p.X},{p.Y}"));
        return $"{l.Landed}/{l.Inks}@{l.X},{l.Y},{l.Width}x{l.Height}{dropped}";
    }
}
