using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.Domain.Content;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Dark Pact costs the commander health and grants a point of energy.
public sealed class SelfDamagePolicyTests
{
    private const string DarkPact = "card_dark_pact";
    private const string BoneDrone = "card_bone_drone";

    private static readonly CardDefinition Pact = ShippedContent.Catalog.GetCard(new(DarkPact));

    [Fact]
    public void AHealthyCommanderPaysForACardToPlayAfter()
    {
        StagedBattle battle = StagedBattle.With(DarkPact, BoneDrone);

        Assert.True(Allows(battle, battle.Session.GetSnapshot()));
    }

    [Theory]
    [InlineData(25, false)]
    [InlineData(26, true)]
    public void ACommanderLowOnHealthNeverPays(int commanderHp, bool expected)
    {
        StagedBattle battle = StagedBattle.With(DarkPact, BoneDrone);
        UnitSnapshot commander = battle.View().Commander;

        Assert.Equal(expected, Allows(battle, battle.Session.GetSnapshot().WithHealth(commander, commanderHp)));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void ACommanderTheGameWouldNotLetPayNeverPays(bool canPayHealthCost, bool expected)
    {
        StagedBattle battle = StagedBattle.With(DarkPact, BoneDrone);
        CardSnapshot card = battle.InHand(DarkPact);

        Assert.Equal(expected, SelfDamagePolicy.Allows(card with { Cost = card.Cost with { CanPayHealthCost = canPayHealthCost } }, Pact, battle.Session.GetSnapshot()));
    }

    [Fact]
    public void AnOrderAloneInHandIsNotWorthItsHealth()
    {
        StagedBattle battle = StagedBattle.With(DarkPact);

        Assert.False(Allows(battle, battle.Session.GetSnapshot()));
    }

    // Hammer of Dawn costs one energy and requires Embers to cast.
    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    public void ACheapCardCountsOnlyWhenItsStarsAreThere(int deltaFromRequired, bool expected)
    {
        int required = ShippedContent.Catalog.GetCard(new("card_hammer_of_dawn")).Cost.Ember;
        StagedBattle battle = StagedBattle.With(DarkPact, "card_hammer_of_dawn");

        Assert.Equal(expected, Allows(battle, battle.Session.GetSnapshot().WithEmbers(required + deltaFromRequired)));
    }

    [Fact]
    public void ACardOfTwoEnergyCountsWhateverTheBotCanPay()
    {
        // Starfall Barrage costs two energy and two stars.
        StagedBattle battle = StagedBattle.With(DarkPact, "card_starfall_barrage");

        Assert.True(Allows(battle, battle.Session.GetSnapshot().WithEnergy(0).WithEmbers(0)));
    }

    [Fact]
    public void TheEnergyTheOrderBringsPaysForTheCardAfter()
    {
        StagedBattle battle = StagedBattle.With(DarkPact, BoneDrone);

        Assert.True(Allows(battle, battle.Session.GetSnapshot().WithEnergy(0)));
    }

    private static bool Allows(StagedBattle battle, BattleSnapshot snapshot) =>
        SelfDamagePolicy.Allows(battle.InHand(DarkPact), Pact, snapshot);
}
