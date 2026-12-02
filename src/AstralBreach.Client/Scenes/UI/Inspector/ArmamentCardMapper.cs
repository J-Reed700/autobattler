using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>Turns an augment attached to a unit into its card, as the catalog defines the augment.</summary>
internal static class ArmamentCardMapper
{
    /// <summary>The card of the augment <paramref name="augmentId"/>, which <paramref name="catalog"/> must define.</summary>
    public static ArmamentCardModel Map(AugmentDefId augmentId, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        TriggerDefinition augment = catalog.GetAugment(augmentId);

        // An augment's slot category (WEAPON/ARMOR/AURA) names its slot, unless the category is blank.
        TriggerAttachment attachment = augment.Attachment;
        string slot = string.IsNullOrWhiteSpace(attachment.SlotCategory)
            ? CardFaceText.TypeTag(CardType.Augment)
            : attachment.SlotCategory.Trim().ToUpperInvariant();
        Color accent = AstralPalette.ForArmamentCategory(attachment.SlotCategory);
        return new ArmamentCardModel(
            DossierBadges.Badge(DossierText.SlotBadge(slot), accent, DossierGlossaryIds.Slot(slot)),
            augment.Name.ToUpperInvariant(),
            AttachmentBonusText.For(attachment),
            string.IsNullOrWhiteSpace(augment.Description) ? null : augment.Description,
            accent);
    }
}
