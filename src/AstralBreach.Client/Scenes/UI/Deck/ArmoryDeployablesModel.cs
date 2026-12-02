namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The deck's cards that can carry gear, as the armory tab lists them.</summary>
/// <param name="Title">The list's heading, with its count.</param>
/// <param name="Rows">The cards' rows, in the deck's order.</param>
internal sealed record ArmoryDeployablesModel(string Title, IReadOnlyList<ArmoryTargetRowModel> Rows);
