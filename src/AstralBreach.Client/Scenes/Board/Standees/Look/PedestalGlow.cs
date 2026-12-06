using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// The glow of a standee's pedestal rim: its rim color, drawn toward apex gold for an apex unit, brighter for a veteran
/// and brighter still for an apex unit. While its unit wears a frame cosmetic it glows at one brightness, just under the
/// apex's, whatever its tier.
/// </summary>
internal readonly record struct PedestalGlow(Color Color, float Energy)
{
    public static PedestalGlow Of(Color rim, StandeeRank rank, bool framed)
    {
        Color color = rank.Apex ? rim.Lerp(AstralPalette.TierApexGold, 0.55f) : rim;
        float energy = framed ? 1.85f : rank.Apex ? 1.90f : rank.Veteran ? 1.55f : 1.35f;
        return new PedestalGlow(color, energy);
    }
}
