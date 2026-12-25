using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// When the bot pays the commander's health for an order: only while the commander is healthy enough to survive it with
/// room to spare, and only when the hand holds another card worth the energy the order may bring.
/// </summary>
internal static class SelfDamagePolicy
{
    /// <summary>The commander health at or below which the bot never pays health.</summary>
    public const int MinCommanderHealth = 25;

    /// <summary>The energy cost from which a card in hand counts as worth paying health for, whatever the bot can afford.</summary>
    public const int ExpensiveCardCost = 2;

    /// <summary>The energy the bot counts on the order bringing, whatever its steps grant.</summary>
    public const int MinEnergyGained = 1;

    /// <summary>
    /// Whether the bot plays <paramref name="card"/>, an order that costs the commander health, in
    /// <paramref name="snapshot"/>: the game must let the commander pay it, and the bot keeps a margin on top.
    /// </summary>
    public static bool Allows(CardSnapshot card, CardDefinition order, BattleSnapshot snapshot)
    {
        if (snapshot.Commander.CurrentHp <= MinCommanderHealth || !card.Cost.CanPayHealthCost)
        {
            return false;
        }

        double energyAfterGain = snapshot.Resources.Energy + Math.Max(MinEnergyGained, CardEffects.EnergyGranted(order));
        return snapshot.Deck.Hand.Any(other =>
            other.InstanceId != card.InstanceId &&
            (other.Cost.Energy.IsXCost ||
             other.Cost.Energy.EffectiveCost >= ExpensiveCardCost ||
             CanAfford(other, energyAfterGain, snapshot.Resources.Embers)));
    }

    private static bool CanAfford(CardSnapshot card, double energy, int stars)
    {
        if (!EmberAffordability.Covers(stars, card.Cost.EmberCost))
        {
            return false;
        }

        EnergyCostSnapshot cost = card.Cost.Energy;
        return EnergyAffordability.CanPayFor(energy, new CardEnergyCost(cost.EffectiveCost, cost.IsXCost, cost.XBonus));
    }
}
