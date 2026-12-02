using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class DesiredPolarityTests
{
    private const string Bulwark = "card_aegis_bulwark";

    [Fact]
    public void AHealthyUnthreatenedSideWantsSolar() =>
        Assert.Equal(BattlePolarity.Solar, DesiredPolarity.For(StagedBattle.With(Bulwark).View()));

    // The commander has 88 health: 64 is above 72% of it and 63 below.
    [Theory]
    [InlineData(64, BattlePolarity.Solar)]
    [InlineData(63, BattlePolarity.Umbral)]
    public void AHurtCommanderWantsUmbral(int commanderHp, BattlePolarity expected)
    {
        StagedBattle battle = StagedBattle.With(Bulwark);
        UnitSnapshot commander = battle.View().Commander;

        Assert.Equal(expected, DesiredPolarity.For(battle.View(s => s.WithHealth(commander, commanderHp))));
    }

    // On a maximum of 100 health, 72 is exactly 72% of it.
    [Theory]
    [InlineData(72, BattlePolarity.Solar)]
    [InlineData(71, BattlePolarity.Umbral)]
    public void ACommanderOnExactlyTheUmbralShareOfItsHealthStillWantsSolar(int commanderHp, BattlePolarity expected)
    {
        StagedBattle battle = StagedBattle.With(Bulwark);
        UnitSnapshot commander = battle.View().Commander;

        Assert.Equal(expected, DesiredPolarity.For(battle.View(s => s.WithMaxHealth(commander, 100).WithHealth(commander, commanderHp))));
    }

    [Theory]
    [InlineData(17, BattlePolarity.Umbral)]
    [InlineData(18, BattlePolarity.Solar)]
    public void ACommanderWithAnEnemyBesideItAndAThinShieldWantsUmbral(int shield, BattlePolarity expected)
    {
        StagedBattle battle = StagedBattle.With(Bulwark);
        BoardView opening = battle.View();
        UnitSnapshot trooper = StagedBattle.UnitAt(opening, 4, 4);

        // The hex east of the commander's.
        BoardView view = battle.View(s => s
            .WithPosition(trooper, HexCoord.FromOffset(1, 3))
            .WithShield(opening.Commander, shield));

        Assert.Equal(expected, DesiredPolarity.For(view));
    }

    [Fact]
    public void AnEnemyTwoHexesFromAnUnshieldedCommanderIsNoThreat()
    {
        StagedBattle battle = StagedBattle.With(Bulwark);
        UnitSnapshot trooper = StagedBattle.UnitAt(battle.View(), 4, 4);

        Assert.Equal(BattlePolarity.Solar, DesiredPolarity.For(battle.View(s => s.WithPosition(trooper, HexCoord.FromOffset(2, 3)))));
    }

    // The commander has lost 20 health, too little to count as hurt; the bulwark's loss is added to it.
    [Theory]
    [InlineData(19, BattlePolarity.Solar)]
    [InlineData(20, BattlePolarity.Umbral)]
    public void AlliesThatHaveLostEnoughHealthBetweenThemWantUmbral(int bulwarkHpLost, BattlePolarity expected)
    {
        StagedBattle battle = StagedBattle.With(Bulwark);
        battle.Deploy(Bulwark, 2, 2);
        BoardView deployed = battle.View();
        UnitSnapshot bulwark = StagedBattle.UnitAt(deployed, 2, 2);

        BoardView view = battle.View(s => s
            .WithHealth(deployed.Commander, deployed.Commander.Stats.MaxHp - 20)
            .WithHealth(bulwark, bulwark.Stats.MaxHp - bulwarkHpLost));

        Assert.Equal(expected, DesiredPolarity.For(view));
    }
}
