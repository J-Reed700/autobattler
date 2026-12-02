using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Orbital Impact knocks every enemy within two hexes of its aim one hex away, and each enemy it hits is worth 30 before
// its knockback. In both tests two enemies stand side by side on the top or the bottom row and a third a few hexes off.
// Aimed beside the pair, the impact hits only them and drives both off the board's edge: 2 x (30 + 100) = 260. Aimed on
// their row, it hits all three, slams one of the pair into the other and pushes the rest into open ground:
// 3 x 30 + 150 + 10 + 10 = 260. On the tie the first hex in board order, row by row, wins.
public sealed class OrbitalImpactTests
{
    private const string Impact = "card_orbital_impact";

    private static readonly CardDefinition Order = ShippedCatalog.Instance.GetCard(new(Impact));

    [Fact]
    public void OnTheTopRowTheTiedHexThatHitsThreeComesFirst() =>
        Assert.Equal(TargetChoice.At(HexCoord.FromOffset(3, 0)), Aim(lone: (1, 1), near: (4, 0), far: (5, 0)));

    [Fact]
    public void AboveTheBottomRowTheTiedHexThatHitsTwoComesFirst() =>
        Assert.Equal(TargetChoice.At(HexCoord.FromOffset(4, 3)), Aim(lone: (2, 4), near: (4, 5), far: (5, 5)));

    // The skirmish's three enemies moved to the hexes given by column and row.
    private static TargetChoice Aim((int Col, int Row) lone, (int Col, int Row) near, (int Col, int Row) far)
    {
        StagedBattle battle = StagedBattle.With(Impact);
        BoardView opening = battle.View();
        BoardView view = battle.View(s => s
            .WithPosition(StagedBattle.UnitAt(opening, 4, 1), HexCoord.FromOffset(lone.Col, lone.Row))
            .WithPosition(StagedBattle.UnitAt(opening, 4, 4), HexCoord.FromOffset(near.Col, near.Row))
            .WithPosition(StagedBattle.UnitAt(opening, 6, 2), HexCoord.FromOffset(far.Col, far.Row)));

        return new OrbitalImpact().Choose(new OrderPlay(battle.InHand(Impact), Order, view));
    }
}
