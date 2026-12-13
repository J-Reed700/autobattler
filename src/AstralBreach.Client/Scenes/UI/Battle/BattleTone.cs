namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>
/// The shared colors the battle screen's view models ask for by name, so the decisions stay free of Godot; the
/// screen's palette turns each into its <see cref="Presentation.AstralPalette"/> color.
/// </summary>
internal enum BattleTone
{
    TextPrimary,
    TextSecondary,
    TextDim,
    AccentBrass,
    AccentBrassBright,
    EnemyAccent,
    HpGreen,
    PlayerAccent,
    FluxViolet,
    ForgeMoltenGold,
    SolarAmber,
    UmbralViolet,
    TierApexGold,
    KineticCrimson,
    ShieldCyan
}
