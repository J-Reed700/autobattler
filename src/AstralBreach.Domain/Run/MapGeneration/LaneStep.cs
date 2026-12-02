namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>A walk's step from lane <see cref="From"/> on one floor to lane <see cref="To"/> on the next.</summary>
internal readonly record struct LaneStep(int From, int To)
{
    /// <summary>Whether the two steps cross between their floors: each starts on one side of the other and ends on its far side.</summary>
    public bool Crosses(LaneStep other) =>
        (From < other.From && To > other.To) || (From > other.From && To < other.To);
}
