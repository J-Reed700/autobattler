namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>The row of tags under a dossier's title: badges, one plain micro tag, and the badges after it.</summary>
/// <param name="Leading">The badges before the micro tag.</param>
/// <param name="MicroTag">The plain tag, which opens nothing: the unit's class, or the card's target rule.</param>
/// <param name="Trailing">The badges after the micro tag.</param>
internal sealed record DossierTagRowModel(
    IReadOnlyList<DossierBadgeModel> Leading,
    string MicroTag,
    IReadOnlyList<DossierBadgeModel> Trailing);
