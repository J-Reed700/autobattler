using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Eclipse Convergence strikes every enemy in Solar and shields every ally in Umbral. Solar Scourge strikes every enemy,
// then flips the polarity.
public sealed class EveryEnemyStrikeTests
{
    private const string Convergence = "card_eclipse_convergence";
    private const string SolarScourge = "card_eclipse_solar_scourge";

    private static readonly CardDefinition Order = ShippedCatalog.Instance.GetCard(new(Convergence));

    [Theory]
    [InlineData(BattlePolarity.Solar, false)]
    [InlineData(BattlePolarity.Umbral, true)]
    public void WithNoEnemyLeftOnlyTheUmbralSideIsWorthPlaying(BattlePolarity polarity, bool plays)
    {
        StagedBattle battle = StagedBattle.With(Convergence);
        BoardView view = battle.View(s => s.WithPolarity(polarity).WithoutEnemies());

        TargetChoice choice = new EveryEnemyStrike().Choose(new OrderPlay(battle.InHand(Convergence), Order, view));

        Assert.Equal(plays ? TargetChoice.Untargeted : TargetChoice.Skip, choice);
    }

    // The opening board is in Solar, the polarity the bot wants, so a flip alone would wait.
    [Fact]
    public void AFlipThatStrikesEveryEnemyIsPlayedForItsStrike()
    {
        StagedBattle battle = StagedBattle.With(SolarScourge);
        var play = new OrderPlay(battle.InHand(SolarScourge), ShippedCatalog.Instance.GetCard(new(SolarScourge)), battle.View());

        Assert.Equal(TargetChoice.Untargeted, OrderTactics.Untargeted(ShippedCatalog.Instance).Choose(play));
    }
}
