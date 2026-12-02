namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A card's dossier, top to bottom.</summary>
/// <param name="Header">The header: costs, eyebrow, name and the deployed unit's portrait.</param>
/// <param name="Tags">The tag row: hero, slot and Stars badges, the card's target rule, and whether it is fractured.</param>
/// <param name="Traits">The trait badges of the unit the card deploys; empty when there are none, which shows no trait row.</param>
/// <param name="Enchantment">The card's enchantment; null for a card without one.</param>
/// <param name="Description">The card's text, whose keywords open the Codex.</param>
/// <param name="Gear">The items the card carries.</param>
/// <param name="Keywords">
/// The badges of the keywords the card's text names; null when it names none, which shows no keyword section.
/// </param>
internal sealed record CardDossierModel(
    CardDossierHeaderModel Header,
    DossierTagRowModel Tags,
    IReadOnlyList<DossierBadgeModel> Traits,
    DossierSubCardModel? Enchantment,
    string Description,
    IReadOnlyList<DossierSubCardModel> Gear,
    IReadOnlyList<DossierBadgeModel>? Keywords);
