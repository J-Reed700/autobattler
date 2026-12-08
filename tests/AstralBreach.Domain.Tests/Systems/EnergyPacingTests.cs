using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class EnergyPacingTests
{
    [Fact]
    public void OpeningCommandPhaseStartsWithFiveEnergySixCardsAndPulseTwoRefillsToFourEnergyFiveCards()
    {
        BattleAggregate battle = SystemsBattle.Create();
        var mode = new TacticalPulseModeController(SystemsBattle.CardPlay(), SystemsBattle.TickService(), BattleAggregate.DefaultPulseDurationTicks);

        mode.Initialize(battle);

        Assert.Equal(5, BattleAggregate.OpeningCommandEnergy);
        Assert.Equal(6, BattleAggregate.OpeningHandDrawCount);
        Assert.Equal(4, BattleAggregate.BaseCommandEnergy);
        Assert.Equal(5, BattleAggregate.BaseHandDrawCount);
        Assert.Equal(100, BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(5.0, battle.Energy);
        Assert.Equal(6, battle.Deck.Hand.Count);

        // Spend 2 Energy, run 100-tick Clash Pulse -> Pulse 2 Command Phase refills to 4 Energy and 5 Cards.
        Assert.True(battle.TrySpendEnergy(2));
        Assert.Equal(3.0, battle.Energy);

        Assert.True(mode.StartClashPulse(battle));
        mode.AdvanceTicks(battle, BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(BattlePhase.Command, battle.Phase);
        Assert.Equal(100, battle.CurrentTick);
        Assert.Equal(1, battle.PulseNumber);
        Assert.Equal(4.0, battle.Energy);
        Assert.Equal(5, battle.Deck.Hand.Count);
    }

    [Fact]
    public void BankPlayerEnergyDuringClashPulseCarriesIntoNextCommandPhaseAndResets()
    {
        BattleAggregate battle = SystemsBattle.Create();
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        battle.BankPlayerEnergy(2);
        Assert.Equal(2, battle.BankedEnergyForNextPhase);
        Assert.Equal(5.0, battle.Energy); // Not added mid-pulse in Tactical mode

        battle.EndClashPulse();

        Assert.Equal(BattlePhase.Command, battle.Phase);
        Assert.Equal(BattleAggregate.BaseCommandEnergy + 2.0, battle.Energy);
        Assert.Equal(0, battle.BankedEnergyForNextPhase);

        // Subsequent pulse without banking refills to BaseCommandEnergy (4).
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal((double)BattleAggregate.BaseCommandEnergy, battle.Energy);
    }

    [Fact]
    public void CryoCapacitorCarriesUnspentEnergyAcrossPhasesUpToMaxEnergyTwelve()
    {
        var cryoRelic = new RelicDefinition(
            new RelicDefId("cryo_capacitor"),
            "Cryo-Capacitor",
            "Carry unspent Energy and +2 Max Energy.",
            Modifiers: new RelicPassiveModifiers(new RelicCommandModifiers(BonusMaxEnergy: 2, PreserveUnspentEnergy: true)), FactionTag: FactionTags.Neutral);

        BattleAggregate battle = SystemsBattle.Create(new() { Relics = [cryoRelic] });

        Assert.True(battle.PreserveUnspentEnergy);
        Assert.Equal(12, battle.MaxEnergy);

        // Pulse 1 Command: starts with 5 Energy; spend 1 -> 4 unspent.
        battle.BeginCommandPhase();
        Assert.Equal(5.0, battle.Energy);
        Assert.True(battle.TrySpendEnergy(1));
        Assert.Equal(4.0, battle.Energy);

        // Pulse 2 Command: 4 carried + 4 base = 8 Energy.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(8.0, battle.Energy);

        // Pulse 3 Command: 8 carried + 4 base = 12 Energy (at cap).
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(12.0, battle.Energy);

        // Pulse 4 Command: 12 carried + 4 base = 16 -> clamped to MaxEnergy (12).
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(12.0, battle.Energy);
    }

    [Fact]
    public void AetherExtractorAddsBonusEnergyEachCommandPhaseWhileAliveAndStopsAfterDying()
    {
        var extractorCardDef = new CardDefinition(
            new CardDefId("card_aether_extractor"),
            "Aether Extractor",
            "Deploy Aether Extractor",
            FactionTags.Neutral,
            new CardCost(Energy: 2),
            new CardPlay(CardType.Banner, CardTargetRule.EmptyDeployHex, DeployUnitDefId: AetherExtractorId));

        List<CardInstance> cards = Enumerable.Range(1, 8)
            .Select(i => CardInstance.Unmodified(new CardInstanceId(i), extractorCardDef))
            .ToList();

        BattleAggregate battle = SystemsBattle.Create(new() { Cards = cards });
        battle.BeginCommandPhase();
        Assert.Equal(5.0, battle.Energy);

        var cardPlay = SystemsBattle.CardPlay();
        CardPlayOutcome deploy = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, HexCoord.FromOffset(1, 2));
        Assert.True(deploy.Succeeded);
        UnitId extractorId = deploy.AffectedUnitId!.Value;

        // Pulse 2 Command Phase: Aether Extractor alive -> 4 base + 1 bonus = 5 Energy.
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(5.0, battle.Energy);

        // Kill Aether Extractor -> Pulse 3 Command Phase refills to base 4 Energy only.
        Unit extractor = battle.GetUnit(extractorId)!;
        battle.DealDamage(null, extractorId, extractor.CurrentHp + 50, DamageType.True, DamageOrigin.Ability);
        Assert.False(extractor.IsAlive);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal(4.0, battle.Energy);
    }
}
