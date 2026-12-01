namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>The market panel's header.</summary>
/// <param name="CipherShown">Whether the Merchant's Cipher badge shows, as it does while the player holds the relic.</param>
/// <param name="Salvage">The Salvage readout, e.g. "80 ◈".</param>
internal sealed record VoidMarketHeaderModel(bool CipherShown, string Salvage);
