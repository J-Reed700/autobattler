using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>What the market tells its screen, as the screen's public events do.</summary>
/// <param name="BuyCard">The player pressed ACQUIRE on the schematic offer with this index.</param>
/// <param name="BuyItem">The player pressed ACQUIRE on the gear offer with this index.</param>
/// <param name="BuyRelic">The player pressed ACQUIRE on the relic offer with this index.</param>
/// <param name="RemoveCard">The player picked the deck card with this run card id to purge.</param>
/// <param name="Reroll">The player pressed the restock.</param>
/// <param name="Leave">The player pressed LEAVE MARKET.</param>
internal sealed record VoidMarketSignals(
    Action<int> BuyCard,
    Action<int> BuyItem,
    Action<int> BuyRelic,
    Action<RunCardId> RemoveCard,
    Action Reroll,
    Action Leave);
