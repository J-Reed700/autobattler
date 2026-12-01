using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>
/// Turns a unit into its stat grid: its HP and shield, then its attack, flux, armor, range and haste, each tinted when
/// it is raised above the unit's tier.
/// </summary>
internal static class UnitStatGridMapper
{
    /// <summary>How far above the tier's haste a haste must be to count as raised.</summary>
    private const double HasteTolerance = 1e-6;

    /// <summary>The stat grid of <paramref name="unit"/>, whose definition is <paramref name="definition"/>, in reading order.</summary>
    public static IReadOnlyList<StatCellModel> Map(UnitSnapshot unit, UnitDefinition definition, IContentCatalog? catalog)
    {
        // Uses live ATK, FLX, ARM from UnitSnapshot so Armament/Forge/Kinetic buffs show immediately; RNG and HST
        // are the tier's stats with each attached armament's bonuses added, as the battle adds them.
        UnitStats baseline = TierStats(definition.BaseStats, unit.Loadout.Tier);
        UnitStats armed = Armed(baseline, unit.Loadout.AttachedAugments, catalog);
        int shield = unit.Condition.Shield;
        UnitStatsSnapshot live = unit.Stats;
        return
        [
            new StatCellModel(UnitDossierText.Hp, Figure(unit.Condition.CurrentHp), AstralPalette.HpGreen),
            new StatCellModel(UnitDossierText.Shield, Figure(shield), shield > 0 ? AstralPalette.ShieldCyan : AstralPalette.TextDim),
            new StatCellModel(
                UnitDossierText.Attack,
                Figure(live.Attack),
                live.Attack > baseline.Offense.Attack ? AstralPalette.ForgeMoltenGold : AstralPalette.TextPrimary),
            new StatCellModel(
                UnitDossierText.Flux,
                Figure(live.Flux),
                live.Flux > baseline.Offense.Flux ? AstralPalette.EclipseViolet : AstralPalette.FluxViolet),
            new StatCellModel(
                UnitDossierText.Armor,
                Figure(live.Armor),
                live.Armor > baseline.Armor ? AstralPalette.ArmamentArmor : AstralPalette.AccentBrass),
            new StatCellModel(
                UnitDossierText.Range,
                Figure(armed.Range),
                armed.Range > baseline.Range ? AstralPalette.ForgeMoltenGold : AstralPalette.TextPrimary),
            new StatCellModel(
                UnitDossierText.Haste,
                armed.Offense.Haste.ToString("0.0#", CultureInfo.InvariantCulture),
                armed.Offense.Haste > baseline.Offense.Haste + HasteTolerance ? AstralPalette.ForgeMoltenGold : AstralPalette.PlayerAccent),
        ];
    }

    private static UnitStats TierStats(UnitStats baseStats, int tier)
    {
        UnitStats current = baseStats;
        for (int t = 1; t < tier; t++)
        {
            current = current.WithPromotionBonus();
        }

        return current;
    }

    private static UnitStats Armed(UnitStats baseline, IReadOnlyList<AugmentDefId> augments, IContentCatalog? catalog)
    {
        UnitStats armed = baseline;
        if (catalog is not null)
        {
            foreach (AugmentDefId augmentId in augments)
            {
                if (catalog.Augments.TryGetValue(augmentId, out TriggerDefinition? augment))
                {
                    armed = armed.With(augment.Attachment.StatBonuses);
                }
            }
        }

        return armed;
    }

    private static string Figure(int value) => value.ToString(CultureInfo.InvariantCulture);
}
