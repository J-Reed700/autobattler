namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's header row.</summary>
/// <param name="Cost">The Energy gem.</param>
/// <param name="EmberCost">The Ember cost pill, or null for a card that costs no Embers.</param>
/// <param name="TypeTag">The type tag in the top-right corner.</param>
internal sealed record CardHeaderLook(CardCostGem Cost, CardEmberCost? EmberCost, CardLine TypeTag);
