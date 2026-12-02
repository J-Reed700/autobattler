using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>Any other order aimed at a hex: the bot aims it where it catches the most allies.</summary>
internal sealed class AllyArea : IOrderTactic
{
    public bool Takes(CardDefinition order) => true;

    public TargetChoice Choose(OrderPlay play) =>
        CrowdedHex.Covering(play.View.Allies, CardEffects.AreaRadius(play.Order), play.View.Grid) is { } hex
            ? TargetChoice.At(hex)
            : TargetChoice.Skip;
}
