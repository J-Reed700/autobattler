using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>What the forge shows for one refresh.</summary>
/// <param name="Header">The header's hull and Salvage readouts.</param>
/// <param name="Rest">The rest tab's wording.</param>
/// <param name="UpgradeTiles">The deck cards that can still take an upgrade, in deck order.</param>
/// <param name="EnchantCards">The deck's Unit and Banner cards, in deck order, which an enchantment can bind to.</param>
/// <param name="Enchantments">Every Forge Enchantment, by name.</param>
/// <param name="Ascension">The Forge Camp's rolled Ascension tribute and ascendable units; null outside an open Forge Camp.</param>
internal sealed record ForgeCampModel(
    HullSalvageModel Header,
    ForgeRestModel Rest,
    IReadOnlyList<ForgeUpgradeTileModel> UpgradeTiles,
    IReadOnlyList<ForgeEnchantCardModel> EnchantCards,
    IReadOnlyList<ForgeEnchantmentModel> Enchantments,
    ForgeAscensionModel? Ascension = null);
