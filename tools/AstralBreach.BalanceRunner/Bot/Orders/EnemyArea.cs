using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>An order that hits enemies in an area: the bot aims it where it catches the most enemies, and holds it with none.</summary>
internal sealed class EnemyArea : IOrderTactic
{
    public bool Takes(CardDefinition order) => CardEffects.HitsEnemyArea(order);

    public TargetChoice Choose(OrderPlay play) =>
        CrowdedHex.Covering(play.View.Enemies, CardEffects.AreaRadius(play.Order), play.View.Grid) is { } hex
            ? TargetChoice.At(hex)
            : TargetChoice.Skip;
}
