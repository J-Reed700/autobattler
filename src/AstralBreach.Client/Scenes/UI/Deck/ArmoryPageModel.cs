namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The armory tab: the commander's gear, the stash, and the gear slots of the cards that can carry gear.</summary>
/// <param name="Commander">The commander's panel.</param>
/// <param name="Stash">The stash's modules.</param>
/// <param name="Deployables">The deck's cards that can carry gear; null when it has none.</param>
internal sealed record ArmoryPageModel(ArmoryCommanderModel Commander, ArmoryStashModel Stash, ArmoryDeployablesModel? Deployables);
