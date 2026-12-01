namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>Whether an offer can be bought, which styles its tile, price and button.</summary>
internal enum MarketOfferState
{
    /// <summary>On sale, and the player has the Salvage for it.</summary>
    Available,

    /// <summary>On sale, but the player lacks the Salvage for it.</summary>
    OutOfReach,

    /// <summary>Bought already.</summary>
    Sold,
}
