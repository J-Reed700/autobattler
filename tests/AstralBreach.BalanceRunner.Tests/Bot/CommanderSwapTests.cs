using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// The commander has 88 health, so on 40 it is hurt enough to be swapped away once an enemy stands beside it.
public sealed class CommanderSwapTests
{
    private const string VectorSwap = "card_vector_swap";
    private const string BoneDrone = "card_bone_drone";

    private static readonly CardDefinition Swap = ShippedCatalog.Instance.GetCard(new(VectorSwap));

    [Fact]
    public void AHurtCommanderSwapsWithTheRearmostOfThePartnersFarthestFromTheEnemies()
    {
        StagedBattle battle = StagedBattle.With(VectorSwap, BoneDrone, BoneDrone);

        // Each drone stands three hexes from its nearest enemy; the one on column 2 was deployed first.
        battle.Deploy(BoneDrone, 2, 0);
        battle.Deploy(BoneDrone, 0, 0);
        BoardView deployed = battle.View();
        UnitSnapshot trooper = StagedBattle.UnitAt(deployed, 4, 4);

        // The trooper moves onto the hex east of the commander.
        BoardView view = battle.View(s => s
            .WithHealth(deployed.Commander, 40)
            .WithPosition(trooper, HexCoord.FromOffset(1, 3)));

        Assert.Equal(TargetChoice.At(HexCoord.FromOffset(0, 0)), new CommanderSwap().Choose(new OrderPlay(battle.InHand(VectorSwap), Swap, view)));
    }
}
