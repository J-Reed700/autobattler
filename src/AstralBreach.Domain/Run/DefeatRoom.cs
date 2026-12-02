using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The run is lost. <see cref="LastEventSummary"/> tells what the shrine choice that lost it did; a lost battle
/// leaves none.
/// </summary>
internal sealed record DefeatRoom(string? LastEventSummary) : RunRoom
{
    public override RunPhase Phase => RunPhase.Defeat;
}
