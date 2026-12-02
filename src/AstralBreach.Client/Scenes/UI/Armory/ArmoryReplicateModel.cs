namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>The replicate tab: every deck card, and whether they can be replicated.</summary>
/// <param name="Deck">The deck's cards, in the deck's order.</param>
/// <param name="Enabled">Whether the REPLICATE buttons can be pressed, as they can while the run has an armory open.</param>
internal sealed record ArmoryReplicateModel(IReadOnlyList<ArmoryDeckCardModel> Deck, bool Enabled);
