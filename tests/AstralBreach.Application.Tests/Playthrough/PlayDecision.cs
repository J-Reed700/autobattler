using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>Whether the test player plays a card, and the hex it aims the card at, if it needs one.</summary>
internal readonly record struct PlayDecision(bool ShouldPlay, HexCoord? Target)
{
    /// <summary>Leaves the card in hand.</summary>
    public static PlayDecision Skip => new(ShouldPlay: false, Target: null);

    /// <summary>Plays a card that has no target.</summary>
    public static PlayDecision Untargeted => new(ShouldPlay: true, Target: null);

    public static PlayDecision At(HexCoord target) => new(ShouldPlay: true, target);

    /// <summary>Plays at <paramref name="unit"/>'s hex, or leaves the card in hand when there is no such unit.</summary>
    public static PlayDecision AtUnit(UnitSnapshot? unit) => unit is null ? Skip : At(unit.Position);
}
