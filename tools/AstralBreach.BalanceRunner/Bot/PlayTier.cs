namespace AstralBreach.BalanceRunner.Bot;

/// <summary>The broad stage of a command phase a card belongs to; the bot plays lower tiers first.</summary>
internal enum PlayTier
{
    /// <summary>Free economy, a polarity flip the bot wants, and the first Forge Colossus.</summary>
    Immediate = 0,

    /// <summary>Units and banners.</summary>
    Deploy = 1,

    /// <summary>Augments, and orders that build on deployed units: Conduit, promotions, later forging.</summary>
    Setup = 2,

    /// <summary>Every other order.</summary>
    Standard = 3,

    /// <summary>A polarity flip away from the polarity the bot wants.</summary>
    Deferred = 4,
}
