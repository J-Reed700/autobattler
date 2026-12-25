using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class PlayPriorityTests
{
    private const string PhaseShift = "card_phase_shift";
    private const string StokeTheForge = "card_stoke_the_forge";
    private const string OrbitalBarrage = "card_orbital_barrage";

    private static readonly PlayPriority Priority = new(ShippedContent.Catalog);

    // The opening board is in Solar, the polarity a healthy, unthreatened side wants.
    [Theory]
    [InlineData("card_dark_pact", nameof(PlayTier.Immediate))]
    [InlineData(StokeTheForge, nameof(PlayTier.Immediate))]
    [InlineData("card_bone_drone", nameof(PlayTier.Deploy))]
    [InlineData("card_aegis_bastion_relay", nameof(PlayTier.Deploy))]
    [InlineData("card_aegis_arm_vanguard_pike", nameof(PlayTier.Setup))]
    [InlineData("card_hammer_of_dawn", nameof(PlayTier.Setup))]
    [InlineData("card_conduit_surge", nameof(PlayTier.Setup))]
    [InlineData("card_field_promotion", nameof(PlayTier.Setup))]
    [InlineData("card_twilight_ascension", nameof(PlayTier.Setup))]
    [InlineData("card_command_overdrive", nameof(PlayTier.Standard))]
    [InlineData("card_phase_step", nameof(PlayTier.Standard))]
    [InlineData("card_orbital_lance", nameof(PlayTier.Standard))]
    [InlineData("card_eclipse_solar_scourge", nameof(PlayTier.Standard))]
    [InlineData(PhaseShift, nameof(PlayTier.Deferred))]
    [InlineData("card_eclipse_solstice_vow", nameof(PlayTier.Deferred))]
    public void EachKindOfCardPlaysInItsTier(string cardId, string expected)
    {
        StagedBattle battle = StagedBattle.With(cardId);

        Assert.Equal(expected, Priority.TierOf(battle.InHand(cardId), battle.View()).ToString());
    }

    [Fact]
    public void APolarityShiftPlaysFirstWhenTheBattleIsNotInThePolarityTheBotWants()
    {
        StagedBattle battle = StagedBattle.With(PhaseShift);
        UnitSnapshot commander = battle.View().Commander;

        // A commander on a third of its health wants Umbral.
        BoardView view = battle.View(s => s.WithHealth(commander, commander.Stats.MaxHp / 3));

        Assert.Equal(PlayTier.Immediate, Priority.TierOf(battle.InHand(PhaseShift), view));
    }

    [Fact]
    public void AForgeOrderWaitsOnceTheColossusStands()
    {
        StagedBattle battle = StagedBattle.With(StokeTheForge, StokeTheForge);
        battle.Play(StokeTheForge);

        Assert.Equal(PlayTier.Setup, Priority.TierOf(battle.InHand(StokeTheForge), battle.View()));
    }

    [Fact]
    public void CardsPlayTierByTier()
    {
        StagedBattle battle = StagedBattle.With(PhaseShift, "card_orbital_lance", "card_aegis_arm_vanguard_pike", "card_bone_drone", "card_dark_pact");

        Assert.Equal(
            ["card_dark_pact", "card_bone_drone", "card_aegis_arm_vanguard_pike", "card_orbital_lance", PhaseShift],
            Ordered(battle));
    }

    [Fact]
    public void UnitsPlayRarestFirstWhateverTheyCost()
    {
        // Starter at one energy, Rare at two, Common at three and a Heroic legendary hero at three.
        StagedBattle battle = StagedBattle.With("card_bone_drone", "card_aegis_arc_dragoon", "card_chrono_vanguard", "card_chrono_chronarch_weaver");

        Assert.Equal(
            ["card_chrono_chronarch_weaver", "card_aegis_arc_dragoon", "card_chrono_vanguard", "card_bone_drone"],
            Ordered(battle));
    }

    [Fact]
    public void OrdersPlayCheapestFirstWhateverTheirRarity()
    {
        // A Heroic order at two energy and a Starter one at one.
        StagedBattle battle = StagedBattle.With(OrbitalBarrage, "card_kinetic_ram");

        Assert.Equal(["card_kinetic_ram", OrbitalBarrage], Ordered(battle));
    }

    [Fact]
    public void AnXCostOrderPlaysAfterTheFixedCostOnes()
    {
        StagedBattle battle = StagedBattle.With("card_astral_nova", OrbitalBarrage);

        Assert.Equal([OrbitalBarrage, "card_astral_nova"], Ordered(battle));
    }

    [Fact]
    public void CopiesOfACardPlayInInstanceOrder()
    {
        StagedBattle battle = StagedBattle.With("card_bone_drone", "card_bone_drone", "card_bone_drone");
        IReadOnlyList<CardSnapshot> hand = battle.Session.GetSnapshot().Deck.Hand;

        Assert.Equal(
            hand.Select(c => c.InstanceId.Value).Order(),
            Priority.Order(Enumerable.Reverse(hand), battle.View()).Select(c => c.InstanceId.Value));
    }

    [Fact]
    public void AnUndefinedUnitRarityThrows()
    {
        StagedBattle battle = StagedBattle.With("card_bone_drone", "card_aegis_bulwark");
        CardSnapshot card = battle.InHand("card_bone_drone");
        CardSnapshot other = battle.InHand("card_aegis_bulwark");
        CardSnapshot broken = card with { Profile = card.Profile with { Rarity = (CardRarity)99 } };

        Assert.Throws<ArgumentOutOfRangeException>(() => Priority.Order([broken, other], battle.View()));
    }

    // The hand is offered last card first, so no order comes from the hand's own.
    private static IEnumerable<string> Ordered(StagedBattle battle) =>
        Priority.Order(Enumerable.Reverse(battle.Session.GetSnapshot().Deck.Hand), battle.View()).Select(c => c.DefId.Value);
}
