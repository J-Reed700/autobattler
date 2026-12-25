using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Solar Flare strikes an enemy in Solar and shields an ally in Umbral. On the opening board two breach troopers stand
// on column 4 (rows 1 and 4) and a plasma marksman on the last column (row 2); the commander has 88 health.
public sealed class EclipseStrikeTests
{
    private const string SolarFlare = "card_solar_flare";
    private const string BoneDrone = "card_bone_drone";
    private const string Guidon = "card_neutral_tactician_standard";

    private static readonly CardDefinition Order = ShippedContent.Catalog.GetCard(new(SolarFlare));

    [Fact]
    public void InSolarTheStrikeAimsAtTheEnemyWithTheLeastHealthAndShield()
    {
        StagedBattle battle = StagedBattle.With(SolarFlare);
        UnitSnapshot trooper = StagedBattle.UnitAt(battle.View(), 4, 4);

        BoardView view = battle.View(s => s.WithHealth(trooper, 1));

        Assert.Equal(TargetChoice.At(trooper.Position), Aim(battle, view));
    }

    [Fact]
    public void InSolarWithNoEnemyTheStrikeWaits()
    {
        StagedBattle battle = StagedBattle.With(SolarFlare);

        Assert.Equal(TargetChoice.Skip, Aim(battle, battle.View(s => s.WithoutEnemies())));
    }

    [Fact]
    public void InUmbralTheStrikeSupportsTheWeakestAllyThatFightsNeverABanner()
    {
        StagedBattle battle = StagedBattle.With(SolarFlare, BoneDrone, Guidon);
        battle.Deploy(BoneDrone, 1, 3);
        battle.Deploy(Guidon, 2, 0);
        UnitSnapshot drone = StagedBattle.UnitAt(battle.View(), 1, 3);
        UnitSnapshot banner = StagedBattle.UnitAt(battle.View(), 2, 0);

        BoardView view = battle.View(s => s.WithPolarity(BattlePolarity.Umbral).WithHealth(banner, 1).WithHealth(drone, 2));

        Assert.Equal(TargetChoice.At(drone.Position), Aim(battle, view));
    }

    [Fact]
    public void AnOrderForAnyUnitThatIsNoEclipseStrikeAimsAtTheWeakestEnemy()
    {
        StagedBattle battle = StagedBattle.With(SolarFlare);
        UnitSnapshot trooper = StagedBattle.UnitAt(battle.View(), 4, 1);
        BoardView view = battle.View(s => s.WithHealth(trooper, 1));

        Assert.Equal(TargetChoice.At(trooper.Position), new WeakestEnemy().Choose(new OrderPlay(battle.InHand(SolarFlare), Order, view)));
        Assert.Equal(TargetChoice.Skip, new WeakestEnemy().Choose(new OrderPlay(battle.InHand(SolarFlare), Order, battle.View(s => s.WithoutEnemies()))));
    }

    [Fact]
    public void AnUndefinedPolarityThrows()
    {
        StagedBattle battle = StagedBattle.With(SolarFlare);
        BoardView broken = battle.View(s => s.WithPolarity((BattlePolarity)99));

        Assert.Throws<ArgumentOutOfRangeException>(() => Aim(battle, broken));
    }

    private static TargetChoice Aim(StagedBattle battle, BoardView view) =>
        OrderTactics.OnAnyUnit().Choose(new OrderPlay(battle.InHand(SolarFlare), Order, view));
}
