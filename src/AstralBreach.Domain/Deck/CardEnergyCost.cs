namespace AstralBreach.Domain.Deck;

/// <summary>
/// The Energy a card costs to play at its upgrade level: a fixed <paramref name="EffectiveCost"/>, or for an X-cost card
/// every whole Energy the player has, cast as X plus <paramref name="XBonus"/>. A <see cref="CardInstance"/> gives its
/// own; a caller that holds only a snapshot of the card builds one from the same three values.
/// </summary>
public readonly record struct CardEnergyCost(int EffectiveCost, bool IsXCost, int XBonus);
