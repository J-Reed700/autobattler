using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Judges whether the player can pay a card's costs, returning the first refusal in precedence order:
/// Energy (or X-cost minimum), Embers, then Commander health for Orders.
/// </summary>
public static class CardCostJudge
{
    /// <summary>Checks only Energy and Embers, for callers that judge targeting before Commander health.</summary>
    public static BattleCommandError ResourceRefusalFor(CardInstance card, BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(battle);

        if (!EnergyAffordability.CanPayFor(battle.Energy, card.EnergyCost))
        {
            return card.Definition.Cost.IsXCost ? BattleCommandError.XCostNeedsEnergy : BattleCommandError.NotEnoughEnergy;
        }

        if (!EmberAffordability.CanPayFor(battle.Embers, card))
        {
            return BattleCommandError.NotEnoughEmber;
        }

        return BattleCommandError.None;
    }

    /// <summary>Checks Energy, Embers, and Commander health (for Orders); returns <see cref="BattleCommandError.None"/> when payable.</summary>
    public static BattleCommandError RefusalFor(CardInstance card, BattleAggregate battle)
    {
        BattleCommandError resourceRefusal = ResourceRefusalFor(card, battle);
        if (resourceRefusal != BattleCommandError.None)
        {
            return resourceRefusal;
        }

        return card.Definition.Play.CardType == CardType.Order &&
               !HealthAffordability.CanPayFor(battle.PlayerCommander.CurrentHp, card)
            ? BattleCommandError.CommanderHpTooLow
            : BattleCommandError.None;
    }
}
