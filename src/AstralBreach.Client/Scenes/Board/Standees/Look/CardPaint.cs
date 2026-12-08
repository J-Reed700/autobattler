using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// What a standee's card shows of its unit beside the portrait: its rim color, its statuses, its tier's foil from 0 to
/// 1, its shield as a share of its max HP, 1 for a large unit or 0 for any other, whether the portrait is mirrored, and
/// its cosmetic frame shader parameters.
/// </summary>
internal sealed record CardPaint(
    Color Rim,
    CardStatuses Statuses,
    float TierGlow,
    float Shield,
    float Commander,
    bool Mirrored,
    CardFramePaint Frame)
{
    // The least foil a foiled card shows, whatever its tier.
    private const float FoilGlow = 0.90f;

    /// <summary>
    /// The paint of <paramref name="unit"/>'s card with <paramref name="rim"/> and <paramref name="frame"/>; a
    /// <paramref name="foiled"/> card shines at least as a hero's does.
    /// </summary>
    public static CardPaint Of(UnitSnapshot unit, Color rim, bool foiled, CardFramePaint frame)
    {
        StandeeRank rank = StandeeRank.Of(unit);
        return new CardPaint(
            rim,
            CardStatuses.Of(unit.Condition),
            foiled ? Mathf.Max(GlowOf(rank), FoilGlow) : GlowOf(rank),
            UnitVitals.ShieldRatio(unit),
            rank.Large ? 1.0f : 0.0f,
            unit.Faction != Faction.Enemy,
            frame);
    }

    /// <summary>The card's inner glow: its rim color, part see-through.</summary>
    public Color InnerGlow => new(Rim.R, Rim.G, Rim.B, 0.45f);

    // The foil a card shows for its unit's rank: full for an apex unit and part for a veteran.
    private static float GlowOf(StandeeRank rank) => rank.Apex ? 1.0f : rank.Veteran ? 0.58f : 0.0f;
}
