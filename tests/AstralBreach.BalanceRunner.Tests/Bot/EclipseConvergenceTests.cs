using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Eclipse Convergence strikes every enemy in Solar and shields every ally in Umbral.
public sealed class EclipseConvergenceTests
{
    private const string Convergence = "card_eclipse_convergence";

    private static readonly CardDefinition Order = ShippedCatalog.Instance.GetCard(new(Convergence));

    [Theory]
    [InlineData(BattlePolarity.Solar, false)]
    [InlineData(BattlePolarity.Umbral, true)]
    public void WithNoEnemyLeftOnlyTheUmbralSideIsWorthPlaying(BattlePolarity polarity, bool plays)
    {
        StagedBattle battle = StagedBattle.With(Convergence);
        BoardView view = battle.View(s => s.WithPolarity(polarity).WithoutEnemies());

        TargetChoice choice = new EclipseConvergence().Choose(new OrderPlay(battle.InHand(Convergence), Order, view));

        Assert.Equal(plays ? TargetChoice.Untargeted : TargetChoice.Skip, choice);
    }
}
