using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>Turns an augment attached to a unit into its card, as the catalog defines the augment.</summary>
internal static class ArmamentCardMapper
{
    /// <summary>The card of the augment <paramref name="augmentId"/>.</summary>
    public static ArmamentCardModel Map(AugmentDefId augmentId, IContentCatalog? catalog)
    {
        if (catalog is not null && catalog.Augments.TryGetValue(augmentId, out TriggerDefinition? augment))
        {
            return Attached(augment);
        }

        return Card(
            CardFaceText.TypeTag(CardType.Augment),
            DossierText.IdAsTitle(augmentId.Value),
            bonuses: null,
            DossierText.AugmentFallback,
            AstralPalette.ForCardType(CardType.Augment));
    }

    // An augment's slot category (WEAPON/ARMOR/AURA) names its slot, unless the category is blank.
    private static ArmamentCardModel Attached(TriggerDefinition augment)
    {
        TriggerAttachment attachment = augment.Attachment;
        string slot = string.IsNullOrWhiteSpace(attachment.SlotCategory)
            ? CardFaceText.TypeTag(CardType.Augment)
            : attachment.SlotCategory.Trim().ToUpperInvariant();
        return Card(
            slot,
            augment.Name,
            AttachmentBonusText.For(attachment),
            augment.Description,
            AstralPalette.ForArmamentCategory(attachment.SlotCategory));
    }

    private static ArmamentCardModel Card(string slot, string name, string? bonuses, string description, Color accent) => new(
        DossierBadges.Badge(DossierText.SlotBadge(slot), accent, DossierGlossaryIds.Slot(slot)),
        name.ToUpperInvariant(),
        bonuses,
        string.IsNullOrWhiteSpace(description) ? null : description,
        accent);
}
