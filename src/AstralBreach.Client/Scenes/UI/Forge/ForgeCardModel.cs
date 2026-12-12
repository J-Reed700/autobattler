using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>A deck card as the forge's upgrade tiles and enchant rows both show it.</summary>
/// <param name="RunCardId">The card's id in the run, which its SELECT button picks.</param>
/// <param name="Type">The card's type, which colors its accents.</param>
/// <param name="TypeBadge">The card's type badge, with the stars of a promoted starting tier, e.g. "UNIT · ★★".</param>
/// <param name="Portrait">What the card's portrait is resolved from.</param>
/// <param name="Description">The card's description, with its glossary terms.</param>
/// <param name="EnchantmentBadge">The badge of the enchantment the card carries; null when it carries none.</param>
internal sealed record ForgeCardModel(
    RunCardId RunCardId,
    CardType Type,
    string TypeBadge,
    CardArtSubject Portrait,
    string Description,
    string? EnchantmentBadge);
