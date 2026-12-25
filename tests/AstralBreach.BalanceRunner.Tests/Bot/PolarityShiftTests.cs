using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Phase Shift costs nothing. The opening board is in Solar, the polarity a healthy, unthreatened side wants. Solar Flare
// and the Bulwark cost one energy, which the opening hand can pay.
public sealed class PolarityShiftTests
{
    private const string PhaseShift = "card_phase_shift";
    private const string SolarFlare = "card_solar_flare";
    private const string Bulwark = "card_aegis_bulwark";

    private static readonly CardDefinition Order = ShippedContent.Catalog.GetCard(new(PhaseShift));

    [Fact]
    public void AFlipIntoThePolarityTheBotWantsIsPlayed()
    {
        StagedBattle battle = StagedBattle.With(PhaseShift, SolarFlare);
        UnitSnapshot commander = battle.View().Commander;

        // A commander on a third of its health wants Umbral.
        BoardView view = battle.View(s => s.WithHealth(commander, commander.Stats.MaxHp / 3));

        Assert.Equal(TargetChoice.Untargeted, Flip(battle.InHand(PhaseShift), view));
    }

    [Fact]
    public void AFreeFlipAwayFromThePolarityTheBotWantsIsPlayedWhenNoPolarityCardWaitsOnIt()
    {
        StagedBattle battle = StagedBattle.With(PhaseShift, Bulwark);

        Assert.Equal(TargetChoice.Untargeted, Flip(battle.InHand(PhaseShift), battle.View()));
    }

    [Fact]
    public void AFreeFlipWaitsWhileAnAffordablePolarityCardWouldFireOnTheCurrentSide()
    {
        StagedBattle battle = StagedBattle.With(PhaseShift, SolarFlare);

        Assert.Equal(TargetChoice.Skip, Flip(battle.InHand(PhaseShift), battle.View()));
    }

    [Fact]
    public void APolarityCardThatCannotBePaidForDoesNotHoldTheFlipBack()
    {
        StagedBattle battle = StagedBattle.With(PhaseShift, SolarFlare);

        Assert.Equal(TargetChoice.Untargeted, Flip(battle.InHand(PhaseShift), battle.View(s => Unaffordable(s, SolarFlare))));
    }

    [Fact]
    public void AFlipThatCostsEnergyWaitsInThePolarityTheBotWants()
    {
        StagedBattle battle = StagedBattle.With(PhaseShift, Bulwark);
        CardSnapshot free = battle.InHand(PhaseShift);
        CardSnapshot paid = free with { Cost = free.Cost with { Energy = free.Cost.Energy with { EffectiveCost = 1 } } };

        Assert.Equal(TargetChoice.Skip, Flip(paid, battle.View()));
    }

    [Fact]
    public void HoldingTwoCopiesFlipsWhateverThePolarity()
    {
        StagedBattle battle = StagedBattle.With(PhaseShift, PhaseShift, SolarFlare);

        Assert.Equal(TargetChoice.Untargeted, Flip(battle.InHand(PhaseShift), battle.View()));
    }

    private static TargetChoice Flip(CardSnapshot card, BoardView view) =>
        new PolarityShift(ShippedContent.Catalog).Choose(new OrderPlay(card, Order, view));

    private static BattleSnapshot Unaffordable(BattleSnapshot snapshot, string cardId) =>
        snapshot with
        {
            Deck = snapshot.Deck with
            {
                Hand = [.. snapshot.Deck.Hand.Select(c => c.DefId.Value == cardId ? c with { Cost = c.Cost with { HasEnoughEnergy = false, Refusal = BattleCommandError.NotEnoughEnergy } } : c)],
            },
        };
}
