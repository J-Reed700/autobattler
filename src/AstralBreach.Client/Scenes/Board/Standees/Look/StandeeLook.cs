using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// How a standee shows a snapshot of its unit: its size, its pedestal's glow, whether the apex halo rings it, the light
/// it casts, its card's paint and the promotion stage whose portrait the card shows.
/// </summary>
internal sealed record StandeeLook(StandeeSize Size, PedestalGlow Pedestal, bool Apex, AuraGlow Aura, CardPaint Card, PromotionStage Stage)
{
    /// <summary>
    /// The look of <paramref name="unit"/>, which wears a frame cosmetic of <paramref name="frame"/>'s color when it has
    /// one. Only the player's commander is dressed in cosmetics, so a frame colors its rim and gives its card a hero's
    /// foil, along with the framed pedestal glow.
    /// </summary>
    public static StandeeLook Of(UnitSnapshot unit, Color? frame)
    {
        StandeeRank rank = StandeeRank.Of(unit);
        Color rim = frame ?? StandeeRimPalette.Of(unit);
        return new StandeeLook(
            StandeeSize.Of(rank),
            PedestalGlow.Of(rim, rank, frame.HasValue),
            rank.Apex,
            AuraGlow.Of(rank, rim),
            CardPaint.Of(unit, rim, rank.Hero || frame.HasValue),
            rank.Stage);
    }
}
