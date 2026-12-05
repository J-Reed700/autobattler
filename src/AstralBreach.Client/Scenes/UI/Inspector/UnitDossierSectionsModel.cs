namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>The cards and badges under a unit's stat grid, in the order the dossier lists them.</summary>
/// <param name="Ascension">The unit's ascension card; null when its promotion path says nothing to show.</param>
/// <param name="Active">The unit's active ability; null for a unit without one.</param>
/// <param name="Innates">The unit's innate triggers.</param>
/// <param name="BossPhases">The unit's defined boss phase shifts; empty for units without phases.</param>
/// <param name="Statuses">
/// The unit's status badges, one for each status with stacks left; null for a unit with no statuses, which shows no
/// heading.
/// </param>
/// <param name="Armaments">The unit's attached augments.</param>
/// <param name="Gear">The unit's equipped items.</param>
internal sealed record UnitDossierSectionsModel(
    DossierSubCardModel? Ascension,
    DossierSubCardModel? Active,
    IReadOnlyList<DossierSubCardModel> Innates,
    IReadOnlyList<DossierSubCardModel> BossPhases,
    IReadOnlyList<DossierBadgeModel>? Statuses,
    IReadOnlyList<ArmamentCardModel> Armaments,
    IReadOnlyList<DossierSubCardModel> Gear);
