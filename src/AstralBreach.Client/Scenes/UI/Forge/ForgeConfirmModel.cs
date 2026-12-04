namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>What a forge tab's confirm bar shows for the picks so far.</summary>
/// <param name="Ready">Whether the picks are complete, which enables the bar's button and brightens its summary.</param>
/// <param name="Summary">What the bar says is ready, or still missing.</param>
internal sealed record ForgeConfirmModel(bool Ready, string Summary);
