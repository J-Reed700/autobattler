using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>
/// Turns a unit into its stat grid: its HP and shield, then its attack, flux, armor, range and haste, each tinted when
/// it is raised above what the unit's tier gives it.
/// </summary>
internal static class UnitStatGridMapper
{
    /// <summary>How far above the tier's haste a haste must be to count as raised.</summary>
    private const double HasteTolerance = 1e-6;

    /// <summary>The stat grid of <paramref name="unit"/>, in reading order.</summary>
    public static IReadOnlyList<StatCellModel> Map(UnitSnapshot unit)
    {
        // Uses live ATK, FLX, ARM, RNG and HST from UnitSnapshot so Armament/Forge/Kinetic buffs show immediately, each
        // tinted against the stats the unit's tier gives it.
        UnitTierBaselineSnapshot baseline = unit.Loadout.TierBaseline;
        int shield = unit.Condition.Shield;
        UnitStatsSnapshot live = unit.Stats;
        UnitStrikeSnapshot strike = live.Strike;
        return
        [
            new StatCellModel(UnitDossierText.Hp, Figure(unit.Condition.CurrentHp), AstralPalette.HpGreen),
            new StatCellModel(UnitDossierText.Shield, Figure(shield), shield > 0 ? AstralPalette.ShieldCyan : AstralPalette.TextDim),
            new StatCellModel(
                UnitDossierText.Attack,
                Figure(live.Attack),
                live.Attack > baseline.Attack ? AstralPalette.ForgeMoltenGold : AstralPalette.TextPrimary),
            new StatCellModel(
                UnitDossierText.Flux,
                Figure(live.Flux),
                live.Flux > baseline.Flux ? AstralPalette.EclipseViolet : AstralPalette.FluxViolet),
            new StatCellModel(
                UnitDossierText.Armor,
                Figure(live.Armor),
                live.Armor > baseline.Armor ? AstralPalette.ArmamentArmor : AstralPalette.AccentBrass),
            new StatCellModel(
                UnitDossierText.Range,
                Figure(strike.Range),
                strike.Range > baseline.Range ? AstralPalette.ForgeMoltenGold : AstralPalette.TextPrimary),
            new StatCellModel(
                UnitDossierText.Haste,
                strike.Haste.ToString("0.0#", CultureInfo.InvariantCulture),
                strike.Haste > baseline.Haste + HasteTolerance ? AstralPalette.ForgeMoltenGold : AstralPalette.PlayerAccent),
        ];
    }

    private static string Figure(int value) => value.ToString(CultureInfo.InvariantCulture);
}
