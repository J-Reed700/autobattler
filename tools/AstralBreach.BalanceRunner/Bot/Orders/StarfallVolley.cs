using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order whose hit grows with the stars left after it is paid for (Starfall Barrage): the bot fires it with stars
/// banked and several enemies to hit, with plenty of stars, or when it would kill every enemy.
/// </summary>
internal sealed class StarfallVolley : IOrderTactic
{
    /// <summary>The stars from which several enemies are worth a volley.</summary>
    public const int StarsForSeveralEnemies = 3;

    /// <summary>How many enemies count as several.</summary>
    public const int SeveralEnemies = 2;

    /// <summary>The stars from which the bot fires whatever the board.</summary>
    public const int StarsToFireAnyway = 5;

    public bool Takes(CardDefinition order) => CardEffects.HasDamagePerStar(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        if (view.Enemies.IsEmpty)
        {
            return TargetChoice.Skip;
        }

        int stars = view.Snapshot.Resources.Embers;
        (int baseDamage, double fluxRatio, int perStar) = CardEffects.DamagePerStar(play.Order);
        double apexMultiplier = view.Commander.Loadout.UnlockedTierBonuses.Apex?.AbilityMultiplier ?? 1.0;
        int projectedDamage = OrderAmountPreview.FluxScaledPlusPerEmber(
            baseDamage,
            view.Commander.Stats.Flux,
            fluxRatio,
            apexMultiplier,
            Math.Max(0, stars - play.Card.Cost.EmberCost),
            perStar);
        bool killsEveryEnemy = view.Enemies.All(e => e.Condition.CurrentHp + e.Condition.Shield <= projectedDamage);

        return (stars >= StarsForSeveralEnemies && view.Enemies.Length >= SeveralEnemies) || killsEveryEnemy || stars >= StarsToFireAnyway
            ? TargetChoice.Untargeted
            : TargetChoice.Skip;
    }
}
