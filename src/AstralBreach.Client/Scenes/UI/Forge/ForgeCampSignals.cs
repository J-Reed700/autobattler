using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>What the forge tells its screen, as the screen's public events do.</summary>
/// <param name="Rest">The player pressed REPAIR HULL.</param>
/// <param name="UpgradeCard">The player confirmed the upgrade of the deck card with this run card id.</param>
/// <param name="EnchantCard">The player confirmed binding the enchantment to the deck card with this run card id.</param>
/// <param name="AscendCard">The player confirmed permanently ascending the unit card with the chosen tribute payment.</param>
internal sealed record ForgeCampSignals(
    Action Rest,
    Action<RunCardId> UpgradeCard,
    Action<RunCardId, EnchantmentDefId> EnchantCard,
    Action<RunCardId, ForgeAscensionPayment> AscendCard);
