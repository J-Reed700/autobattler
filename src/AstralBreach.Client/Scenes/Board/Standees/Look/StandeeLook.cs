using AstralBreach.Application.Snapshots;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// How a standee shows a snapshot of its unit: its size, its pedestal's glow, whether the apex halo rings it, the light
/// it casts and its card's paint.
/// </summary>
internal sealed record StandeeLook(StandeeSize Size, PedestalGlow Pedestal, bool Apex, AuraGlow Aura, CardPaint Card, int Tier)
{
    /// <summary>
    /// The look of <paramref name="unit"/>, which wears a frame cosmetic of <paramref name="frame"/>'s color when it has
    /// one. The frame colors a player commander's rim and gives its card a hero's foil; any unit wearing one has the
    /// framed pedestal glow.
    /// </summary>
    public static StandeeLook Of(UnitSnapshot unit, Color? frame)
    {
        StandeeRank rank = StandeeRank.Of(unit);
        bool framedCommander = frame.HasValue && PlayerCommander.Is(unit);
        Color rim = frame is { } framing && framedCommander ? framing : StandeeRimPalette.Of(unit);
        return new StandeeLook(
            StandeeSize.Of(rank),
            PedestalGlow.Of(rim, rank, frame.HasValue),
            rank.Apex,
            AuraGlow.Of(rank, rim),
            CardPaint.Of(unit, rim, rank.Hero || framedCommander),
            rank.Tier);
    }
}
