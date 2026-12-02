namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>What a node's dossier previews of it.</summary>
/// <param name="Headline">What waits there: the encounter and its waves, the event, or the room.</param>
/// <param name="Detail">More of it: the hostiles, threat and sector modifier of a battle, or what the room offers.</param>
internal sealed record SectorPreview(string Headline, string Detail);
