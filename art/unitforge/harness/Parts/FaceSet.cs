/// <summary>
/// A named set of hand-drawn face marks, drawn once for one head part. Any unit wearing that head pins the same set to its
/// own seat, so the face moves and scales with the head.
/// </summary>
public sealed record FaceSet(IReadOnlyList<FaceMark> Marks) : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public void Attach(UnitBuild u)
    {
        foreach (FaceMark m in Marks)
        {
            if (m.Paired) Seat.FacePair(u, m);
            else Seat.Face(u, m);
        }
    }
}
