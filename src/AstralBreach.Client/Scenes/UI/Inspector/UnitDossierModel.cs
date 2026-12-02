namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A unit's dossier, top to bottom.</summary>
/// <param name="Header">The header: eyebrow, name and portrait.</param>
/// <param name="Tags">The tag row: hero and tier badges, the unit's class, its archetype and its special flags.</param>
/// <param name="Traits">The unit's trait badges; empty for a unit with none, which shows no trait row.</param>
/// <param name="Targeting">The line naming whom the unit attacks.</param>
/// <param name="Vitals">The unit's vital bars.</param>
/// <param name="Stats">The stat grid's cells, in reading order.</param>
/// <param name="Sections">The cards and badges under the stat grid.</param>
internal sealed record UnitDossierModel(
    UnitDossierHeaderModel Header,
    DossierTagRowModel Tags,
    IReadOnlyList<DossierBadgeModel> Traits,
    string Targeting,
    UnitVitalsModel Vitals,
    IReadOnlyList<StatCellModel> Stats,
    UnitDossierSectionsModel Sections);
