using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>A deck card the armory can replicate, as its tile shows it.</summary>
/// <param name="RunCardId">The card's id in the run, which its REPLICATE button replicates.</param>
/// <param name="Face">The card's cost, badges, name and description.</param>
/// <param name="EnchantmentBadge">The badge of the enchantment the card carries; null when it carries none.</param>
internal sealed record ArmoryDeckCardModel(RunCardId RunCardId, ArmoryCardFaceModel Face, string? EnchantmentBadge);
