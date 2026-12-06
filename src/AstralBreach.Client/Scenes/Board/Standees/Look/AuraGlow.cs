using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// The light a standee's pedestal casts, which only large units, legendary heroes and apex units have. A large unit's is
/// its rim color. Any other apex unit casts apex gold and any other hero gold, both brighter, the apex gold most. The
/// light of a unit that casts none is its rim color at a large unit's brightness, unseen.
/// </summary>
internal readonly record struct AuraGlow(bool Visible, Color Color, float Energy)
{
    // How bright a light in the rim color is.
    private const float RimEnergy = 0.85f;

    public static AuraGlow Of(StandeeRank rank, Color rim) =>
        rank.Large ? new AuraGlow(true, rim, RimEnergy)
        : rank.Apex ? new AuraGlow(true, AstralPalette.TierApexGold, 1.15f)
        : rank.Hero ? new AuraGlow(true, AstralPalette.Gold, 1.05f)
        : new AuraGlow(false, rim, RimEnergy);
}
