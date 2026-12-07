using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// How a standee shows a snapshot of its unit: its size, its pedestal's glow, whether the apex halo rings it, the light
/// it casts, its card's paint and the promotion stage whose portrait the card shows.
/// </summary>
internal sealed record StandeeLook(StandeeSize Size, PedestalGlow Pedestal, bool Apex, AuraGlow Aura, CardPaint Card, PromotionStage Stage)
{
    private const float EchoCardBlend = 0.42f;
    private const float EchoBannerPedestalBlend = 0.45f;
    private const float EchoUnitPedestalBlend = 0.28f;

    /// <summary>
    /// The look of <paramref name="unit"/>, wearing <paramref name="frame"/> and <paramref name="setResonance"/> on
    /// the player's commander or echoing <paramref name="echo"/> onto allied player units and banners.
    /// </summary>
    public static StandeeLook Of(
        UnitSnapshot unit,
        FrameCosmeticLook? frame,
        float setResonance,
        CommanderFrameEcho? echo)
    {
        StandeeRank rank = StandeeRank.Of(unit);
        Color baseRim = StandeeRimPalette.Of(unit);
        (Color cardRim, Color pedestalRim) = ResolveRims(unit, baseRim, frame, echo);
        Color auraColor = frame is { } f ? f.Primary.Lerp(f.Secondary, 0.35f) : cardRim;
        AuraGlow aura = AuraGlow.Of(rank, auraColor);
        if (frame.HasValue && setResonance > 0.0f && aura.Visible)
        {
            aura = aura with { Energy = aura.Energy + (setResonance * 0.25f) };
        }

        return new StandeeLook(
            StandeeSize.Of(rank),
            PedestalGlow.Of(pedestalRim, rank, frame.HasValue),
            rank.Apex,
            aura,
            CardPaint.Of(unit, cardRim, rank.Hero || frame.HasValue, CardFramePaint.Of(frame, setResonance)),
            rank.Stage);
    }

    private static (Color CardRim, Color PedestalRim) ResolveRims(
        UnitSnapshot unit,
        Color baseRim,
        FrameCosmeticLook? frame,
        CommanderFrameEcho? echo)
    {
        if (frame is { } f)
        {
            return (f.Primary, f.Primary);
        }

        if (echo is { } e && unit.Faction == Faction.Player && unit.Profile.UnitClass != UnitClass.Commander)
        {
            return unit.Profile.UnitClass == UnitClass.Banner
                ? (baseRim.Lerp(e.Secondary, EchoCardBlend), baseRim.Lerp(e.Primary, EchoBannerPedestalBlend))
                : (baseRim, baseRim.Lerp(e.Primary, EchoUnitPedestalBlend));
        }

        return (baseRim, baseRim);
    }
}
