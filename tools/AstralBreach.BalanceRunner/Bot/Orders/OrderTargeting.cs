using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// Where the bot plays an Order card: never when the health it costs the commander is more than the bot will pay, else
/// as the tactic chain for the order's target rule decides.
/// </summary>
internal sealed class OrderTargeting(IContentCatalog catalog, UnitBaseStats baseStats, DeployHexChoice deployHexes)
{
    private readonly TacticChain _untargeted = OrderTactics.Untargeted(catalog);
    private readonly TacticChain _againstEnemies = OrderTactics.AgainstEnemies(baseStats);
    private readonly TacticChain _forAllies = OrderTactics.ForAllies(baseStats);
    private readonly TacticChain _onAnyUnit = OrderTactics.OnAnyUnit();
    private readonly TacticChain _onHexes = OrderTactics.OnHexes(deployHexes);
    private readonly TacticChain _commanderEscapes = OrderTactics.CommanderEscapes();

    /// <exception cref="InvalidOperationException">
    /// The order's target rule is one no order uses today (a deploy hex), so the bot has no tactic for it.
    /// </exception>
    public TargetChoice Choose(CardSnapshot card, BoardView view)
    {
        CardDefinition order = catalog.GetCard(card.DefId);
        int selfDamage = order.Play.CommanderHealthCost();
        if (selfDamage > 0 && !SelfDamagePolicy.Allows(card, order, selfDamage, view.Snapshot))
        {
            return TargetChoice.Skip;
        }

        var play = new OrderPlay(card, order, view);
        return order.Play.TargetRule switch
        {
            CardTargetRule.None => _untargeted.Choose(play),
            CardTargetRule.AnyEnemy => view.Enemies.IsEmpty ? TargetChoice.Skip : _againstEnemies.Choose(play),
            CardTargetRule.AnyAlly => _forAllies.Choose(play),
            CardTargetRule.AnyUnit => _onAnyUnit.Choose(play),
            CardTargetRule.AnyHex => _onHexes.Choose(play),
            CardTargetRule.OpenHexForCommander => _commanderEscapes.Choose(play),
            _ => throw new InvalidOperationException($"Order {order.Id} has target rule {order.Play.TargetRule}, which the bot has no tactic for."),
        };
    }
}
