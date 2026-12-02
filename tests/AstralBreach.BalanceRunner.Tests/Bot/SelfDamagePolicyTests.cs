using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Dark Pact costs the commander health and grants a point of energy.
public sealed class SelfDamagePolicyTests
{
    private const string DarkPact = "card_dark_pact";
    private const string BoneDrone = "card_bone_drone";

    private static readonly CardDefinition Pact = ShippedCatalog.Instance.GetCard(new(DarkPact));

    [Fact]
    public void AHealthyCommanderPaysForACardToPlayAfter()
    {
        StagedBattle battle = StagedBattle.With(DarkPact, BoneDrone);

        Assert.True(Allows(battle, Pact.Play.CommanderHealthCost(), battle.Session.GetSnapshot()));
    }

    [Theory]
    [InlineData(25, false)]
    [InlineData(26, true)]
    public void ACommanderLowOnHealthNeverPays(int commanderHp, bool expected)
    {
        StagedBattle battle = StagedBattle.With(DarkPact, BoneDrone);
        UnitSnapshot commander = battle.View().Commander;

        Assert.Equal(expected, Allows(battle, Pact.Play.CommanderHealthCost(), battle.Session.GetSnapshot().WithHealth(commander, commanderHp)));
    }

    [Theory]
    [InlineData(40, false)]
    [InlineData(39, true)]
    public void ACommanderNeverPaysAllItsHealth(int selfDamage, bool expected)
    {
        StagedBattle battle = StagedBattle.With(DarkPact, BoneDrone);
        UnitSnapshot commander = battle.View().Commander;

        Assert.Equal(expected, Allows(battle, selfDamage, battle.Session.GetSnapshot().WithHealth(commander, 40)));
    }

    [Fact]
    public void AnOrderAloneInHandIsNotWorthItsHealth()
    {
        StagedBattle battle = StagedBattle.With(DarkPact);

        Assert.False(Allows(battle, Pact.Play.CommanderHealthCost(), battle.Session.GetSnapshot()));
    }

    // Hammer of Dawn costs one energy and one star.
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void ACheapCardCountsOnlyWhenItsStarsAreThere(int stars, bool expected)
    {
        StagedBattle battle = StagedBattle.With(DarkPact, "card_hammer_of_dawn");

        Assert.Equal(expected, Allows(battle, Pact.Play.CommanderHealthCost(), battle.Session.GetSnapshot().WithStars(stars)));
    }

    [Fact]
    public void ACardOfTwoEnergyCountsWhateverTheBotCanPay()
    {
        // Starfall Barrage costs two energy and two stars.
        StagedBattle battle = StagedBattle.With(DarkPact, "card_starfall_barrage");

        Assert.True(Allows(battle, Pact.Play.CommanderHealthCost(), battle.Session.GetSnapshot().WithEnergy(0).WithStars(0)));
    }

    [Fact]
    public void TheEnergyTheOrderBringsPaysForTheCardAfter()
    {
        StagedBattle battle = StagedBattle.With(DarkPact, BoneDrone);

        Assert.True(Allows(battle, Pact.Play.CommanderHealthCost(), battle.Session.GetSnapshot().WithEnergy(0)));
    }

    private static bool Allows(StagedBattle battle, int selfDamage, BattleSnapshot snapshot) =>
        SelfDamagePolicy.Allows(battle.InHand(DarkPact), Pact, selfDamage, snapshot);
}
