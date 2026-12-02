namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The card's header row.</summary>
/// <param name="Cost">The Energy gem.</param>
/// <param name="StarCost">The Star cost pill, or null for a card that costs no Stars.</param>
/// <param name="TypeTag">The type tag in the top-right corner.</param>
internal sealed record CardHeaderLook(CardCostGem Cost, CardStarCost? StarCost, CardLine TypeTag);
