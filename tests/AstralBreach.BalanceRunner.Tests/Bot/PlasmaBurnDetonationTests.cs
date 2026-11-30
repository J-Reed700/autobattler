using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// With no Conduit, Corona Detonation deals 6 a stack: three stacks, too few to detonate for their own sake, deal 18.
public sealed class PlasmaBurnDetonationTests
{
    private const string Corona = "card_corona_detonation";

    private static readonly CardDefinition Order = ShippedCatalog.Instance.GetCard(new(Corona));

    [Theory]
    [InlineData(18, 0, true)]
    [InlineData(19, 0, false)]
    [InlineData(10, 8, true)]
    [InlineData(10, 9, false)]
    public void BelowTheStackThresholdTheBlastFiresOnlyWhenItKillsThroughTheShield(int hp, int shield, bool fires)
    {
        StagedBattle battle = StagedBattle.With(Corona);
        UnitSnapshot trooper = StagedBattle.UnitAt(battle.View(), 4, 1);
        BoardView view = battle.View(s => s
            .WithStatus(trooper, StatusType.PlasmaBurn, 3)
            .WithHealth(trooper, hp)
            .WithShield(trooper, shield));

        TargetChoice choice = new PlasmaBurnDetonation().Choose(new OrderPlay(battle.InHand(Corona), Order, view));

        Assert.Equal(fires ? TargetChoice.At(trooper.Position) : TargetChoice.Skip, choice);
    }
}
