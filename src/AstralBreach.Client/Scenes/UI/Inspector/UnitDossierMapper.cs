using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>Turns a unit's snapshot and its definition into the unit's dossier.</summary>
internal static class UnitDossierMapper
{
    /// <summary>
    /// The dossier of <paramref name="unit"/>, whose definition is <paramref name="definition"/> and whose augments and
    /// items <paramref name="catalog"/> must define.
    /// </summary>
    public static UnitDossierModel Map(UnitSnapshot unit, UnitDefinition definition, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(definition);
        Color accent = unit.Faction == Faction.Player ? AstralPalette.PlayerAccent : AstralPalette.EnemyAccent;
        return new UnitDossierModel(
            Header(unit, accent),
            Tags(unit, definition),
            DossierBadges.Traits(unit.Profile.Traits),
            UnitDossierText.Targeting(unit.Profile.TargetingPriority),
            Vitals(unit),
            UnitStatGridMapper.Map(unit),
            UnitDossierSectionsMapper.Map(unit, definition, catalog));
    }

    private static UnitDossierHeaderModel Header(UnitSnapshot unit, Color accent)
    {
        string side = unit.Profile.UnitClass == UnitClass.Boss
            ? UnitDossierText.BossSide
            : unit.Faction == Faction.Player ? UnitDossierText.AllySide : UnitDossierText.HostileSide;
        int displayTier = Math.Max(unit.Loadout.Tier, unit.Loadout.VisualStage.Stars());
        return new UnitDossierHeaderModel(
            accent,
            UnitDossierText.Eyebrow(side, displayTier, unit.Profile.MovementArchetype),
            accent.Lerp(AstralPalette.TextSecondary, 0.35f),
            unit.Profile.Name,
            unit.Profile.DefId,
            unit.Loadout.VisualStage);
    }

    private static DossierTagRowModel Tags(UnitSnapshot unit, UnitDefinition definition)
    {
        List<DossierBadgeModel> leading = [];
        if (unit.Profile.IsLegendaryHero)
        {
            leading.Add(DossierBadges.Badge(UnitDossierText.Hero, AstralPalette.AccentBrass, DossierGlossaryIds.LegendaryHero));
        }

        leading.Add(TierBadge(unit.Loadout.VisualStage));

        MovementArchetype archetype = unit.Profile.MovementArchetype;
        List<DossierBadgeModel> trailing =
        [
            DossierBadges.Badge(UnitDossierText.ArchetypeTag(archetype), AstralPalette.PlayerAccent, DossierGlossaryIds.Archetype(archetype))
        ];
        if (definition.Reforming)
        {
            trailing.Add(DossierBadges.Badge(CardFaceText.Reforming, AstralPalette.HpGreen, DossierGlossaryIds.Reforming));
        }

        if (unit.Stats.ThornsDamage > 0)
        {
            trailing.Add(DossierBadges.Badge(UnitDossierText.Thorns(unit.Stats.ThornsDamage), AstralPalette.FluxViolet, DossierGlossaryIds.Thorns));
        }

        if (unit.Condition.IsFrozen)
        {
            trailing.Add(DossierBadges.Badge(UnitDossierText.Frozen, AstralPalette.ShieldCyan, DossierGlossaryIds.Freeze));
        }

        return new DossierTagRowModel(leading, BadgeText.For(unit.Profile.UnitClass), trailing);
    }

    private static DossierBadgeModel TierBadge(PromotionStage stage) => stage switch
    {
        PromotionStage.Apex or PromotionStage.PastApex => DossierBadges.Badge(UnitDossierText.ApexTier, AstralPalette.TierApexGold, DossierGlossaryIds.Ascension),
        PromotionStage.Veteran => DossierBadges.Badge(UnitDossierText.VeteranTier, AstralPalette.ForgeMoltenGold, DossierGlossaryIds.Ascension),
        PromotionStage.Base => DossierBadges.Badge(UnitDossierText.FirstTier, AstralPalette.TextSecondary, DossierGlossaryIds.Ascension),
        _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "Undefined promotion stage.")
    };

    private static UnitVitalsModel Vitals(UnitSnapshot unit)
    {
        UnitConditionSnapshot condition = unit.Condition;
        UnitStatsSnapshot stats = unit.Stats;
        VitalBarModel hp = Bar(
            UnitDossierText.Hp, UnitDossierText.Readout(condition.CurrentHp, stats.MaxHp), condition.CurrentHp, stats.MaxHp, AstralPalette.HpGreen);
        VitalBarModel? shield = condition.Shield > 0
            ? Bar(UnitDossierText.Shield, condition.Shield.ToString(CultureInfo.InvariantCulture), condition.Shield, Math.Max(stats.MaxHp, condition.Shield), AstralPalette.ShieldCyan)
            : null;
        VitalBarModel? mana = stats.MaxMana > 0
            ? Bar(UnitDossierText.Mana, UnitDossierText.ManaReadout(condition.Mana, stats.MaxMana), condition.Mana, stats.MaxMana, AstralPalette.ManaBlue)
            : null;
        return new UnitVitalsModel(hp, shield, mana);
    }

    // A bar spans at least 1, so it never divides by nothing, and its fill stays inside its span.
    private static VitalBarModel Bar(string caption, string readout, double value, double max, Color fill)
    {
        double span = Math.Max(1.0, max);
        return new VitalBarModel(caption, readout, Math.Clamp(value, 0.0, span), span, fill);
    }
}
