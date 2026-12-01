using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Starfall Barrage costs two stars; its hit grows with the stars left after paying them. The skirmish has three enemies.
public sealed class StarfallVolleyTests
{
    private const string StarfallBarrage = "card_starfall_barrage";

    private static readonly CardDefinition Barrage = ShippedCatalog.Instance.GetCard(new(StarfallBarrage));

    [Theory]
    [InlineData(2, false)]
    [InlineData(3, true)]
    public void SeveralEnemiesAreWorthAVolleyWithStarsToSpare(int stars, bool fires)
    {
        StagedBattle battle = StagedBattle.With(StarfallBarrage);

        Assert.Equal(fires, Volley(battle, battle.View(s => s.WithStars(stars))).ShouldPlay);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void AVolleyThatKillsEveryEnemyFiresEvenWithoutStarsToSpare(int hpAboveTheHit, bool fires)
    {
        StagedBattle battle = StagedBattle.With(StarfallBarrage);
        (int hit, _) = CardEffects.DamagePerStar(Barrage);

        BoardView view = battle.View(s => battle.View().Enemies.Aggregate(
            s.WithStars(Barrage.Cost.Stars),
            (edited, enemy) => edited.WithHealth(enemy, hit + hpAboveTheHit - enemy.Condition.Shield)));

        Assert.Equal(fires, Volley(battle, view).ShouldPlay);
    }

    private static TargetChoice Volley(StagedBattle battle, BoardView view) =>
        new StarfallVolley().Choose(new OrderPlay(battle.InHand(StarfallBarrage), Barrage, view));
}
