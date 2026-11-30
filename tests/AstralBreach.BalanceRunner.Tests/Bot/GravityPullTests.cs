using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// By its content the plasma marksman has a range of 4 and a breach trooper a range of 1.
public sealed class GravityPullTests
{
    private const string GravityHook = "card_gravity_hook";

    private static readonly CardDefinition Hook = ShippedCatalog.Instance.GetCard(new(GravityHook));

    [Fact]
    public void OfTheRearmostEnemiesTheLongestRangedIsPulledBeforeAnEquallyHurtOne()
    {
        StagedBattle battle = StagedBattle.With(GravityHook);
        BoardView opening = battle.View();
        UnitSnapshot marksman = StagedBattle.UnitAt(opening, 6, 2);
        UnitSnapshot trooper = StagedBattle.UnitAt(opening, 4, 1);

        // The trooper, whose id is the lower, joins the marksman on the last column, and both stand on 40 health unshielded.
        BoardView view = battle.View(s => s
            .WithPosition(trooper, HexCoord.FromOffset(6, 1))
            .WithHealth(trooper, 40)
            .WithShield(trooper, 0)
            .WithHealth(marksman, 40)
            .WithShield(marksman, 0));

        TargetChoice pull = new GravityPull(new UnitBaseStats(ShippedCatalog.Instance))
            .Choose(new OrderPlay(battle.InHand(GravityHook), Hook, view));

        Assert.Equal(TargetChoice.At(marksman.Position), pull);
    }
}
