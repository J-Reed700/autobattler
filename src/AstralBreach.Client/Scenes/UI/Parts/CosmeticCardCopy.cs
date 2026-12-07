namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>Player-facing text on a cosmetic card: its title, set tag, and description or unlock condition.</summary>
internal sealed record CosmeticCardCopy(string Title, string SetLabel, string Description);
