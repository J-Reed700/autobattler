using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>
/// Turns a unit into the cards and badges under its stat grid: its ascension, its kit, its statuses, its attached
/// augments and its equipped items.
/// </summary>
internal static class UnitDossierSectionsMapper
{
    /// <summary>
    /// The sections of <paramref name="unit"/>'s dossier, whose definition is <paramref name="definition"/> and whose
    /// augments and items <paramref name="catalog"/> must define.
    /// </summary>
    public static UnitDossierSectionsModel Map(UnitSnapshot unit, UnitDefinition definition, IContentCatalog catalog)
    {
        UnitKit kit = definition.Kit;
        AbilityDefinition? active = ActiveAbilityOf(unit, kit);
        return new UnitDossierSectionsModel(
            AscensionCardMapper.Map(unit.Loadout, definition.Promotion),
            active is null ? null : DossierSubCardModel.Titled(UnitDossierText.Active(active.Name), active.Description, AstralPalette.ManaBlue),
            [.. kit.InnateTriggers.Select(innate =>
                DossierSubCardModel.Titled(UnitDossierText.Innate(innate.Name), innate.Description, AstralPalette.AccentBrass))],
            BossPhaseCardMapper.Map(unit, definition),
            DossierBadges.Statuses(unit.Condition.Statuses),
            [.. unit.Loadout.AttachedAugments.Select(augmentId => ArmamentCardMapper.Map(augmentId, catalog))],
            DossierGearMapper.Map(unit.Loadout.EquippedItemIds, catalog));
    }

    private static AbilityDefinition? ActiveAbilityOf(UnitSnapshot unit, UnitKit kit)
    {
        int phaseIndex = (unit.Condition.BossPhase?.PhaseNumber ?? 1) - 2;
        if (phaseIndex >= 0 && phaseIndex < kit.Phases.Count && kit.Phases[phaseIndex].PhaseAbility is { } phaseAbility)
        {
            return phaseAbility;
        }

        return kit.ActiveAbility;
    }
}
