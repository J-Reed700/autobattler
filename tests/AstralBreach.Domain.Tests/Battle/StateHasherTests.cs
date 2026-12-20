using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class StateHasherTests
{
    private static readonly AugmentDefId AugmentId = new("aug_hash_test");

    [Fact]
    public void HashChangesWhenExhaustedPileFreezeCooldownsEscalationOrAugmentsChange()
    {
        BattleAggregate battle = BuildBattle();
        Unit commander = battle.PlayerCommander;
        ulong baseline = StateHasher.ComputeHash(battle);

        CardPlayOutcome played = new CardPlayService(new EffectExecutor()).PlayCard(battle, battle.Deck.Hand[0].Id, null);
        Assert.True(played.Succeeded);
        Assert.Single(battle.Deck.ExhaustedPile);
        ulong afterExhaust = StateHasher.ComputeHash(battle);
        Assert.NotEqual(baseline, afterExhaust);

        commander.StartDashCooldown(5);
        ulong afterCooldown = StateHasher.ComputeHash(battle);
        Assert.NotEqual(afterExhaust, afterCooldown);

        commander.SetEscalationMultiplier(1.25);
        ulong afterEscalation = StateHasher.ComputeHash(battle);
        Assert.NotEqual(afterCooldown, afterEscalation);

        commander.AddStatusStacks(StatusType.Stasis, StatusContainer.StasisFreezeThreshold);
        ulong afterFreeze = StateHasher.ComputeHash(battle);
        Assert.NotEqual(afterEscalation, afterFreeze);

        Assert.True(battle.TryAttachAugment(commander.Id, AugmentId));
        ulong afterAugment = StateHasher.ComputeHash(battle);
        Assert.NotEqual(afterFreeze, afterAugment);

        commander.StartBlinkRecovery(3);
        ulong afterBlinkRecovery = StateHasher.ComputeHash(battle);
        Assert.NotEqual(afterAugment, afterBlinkRecovery);
    }

    public static TheoryData<StatusType> EveryStatus => [.. Enum.GetValues<StatusType>()];

    [Theory]
    [MemberData(nameof(EveryStatus))]
    public void HashChangesWhenAUnitGainsAStackOfAnyStatus(StatusType status)
    {
        BattleAggregate battle = new BattleBuilder().Build();
        ulong baseline = StateHasher.ComputeHash(battle);

        battle.PlayerCommander.AddStatusStacks(status, 1);

        Assert.NotEqual(baseline, StateHasher.ComputeHash(battle));
    }

    [Fact]
    public void HashChangesWhenCommanderThreatDiffersAtSameTick()
    {
        BattleAggregate withThreat = new BattleBuilder().Build();
        BattleAggregate withoutThreat = new BattleBuilder().Build();
        Unit enemy = withThreat.GetAliveUnits(Faction.Enemy).Single();

        withThreat.DealDamage(enemy.Id, withThreat.PlayerCommander.Id, 10, DamageType.True, DamageOrigin.Ability);
        withoutThreat.DealDamage(null, withoutThreat.PlayerCommander.Id, 10, DamageType.True, DamageOrigin.Ability);

        Assert.Equal(withThreat.PlayerCommander.CurrentHp, withoutThreat.PlayerCommander.CurrentHp);
        Assert.Equal(withThreat.CurrentTick, withoutThreat.CurrentTick);
        Assert.Single(withThreat.Threat.OrderedCommanderThreats());
        Assert.Empty(withoutThreat.Threat.OrderedCommanderThreats());
        Assert.NotEqual(StateHasher.ComputeHash(withThreat), StateHasher.ComputeHash(withoutThreat));
    }

    private static BattleAggregate BuildBattle()
    {
        var cardDef = new CardDefinition(
            new CardDefId("card_hash_test"),
            "Hash Card",
            "",
            FactionTags.Neutral,
            new CardCost(Energy: 0),
            new CardPlay(CardType.Order, CardTargetRule.None, ExhaustsOnPlay: true));
        var augment = new TriggerDefinition(AugmentId, "Hash Augment", "", null, new TriggerAttachment());
        BattleAggregate battle = new BattleBuilder()
            .WithCards(CardInstance.Unmodified(new CardInstanceId(1), cardDef))
            .WithAugment(AugmentId, augment)
            .Build();
        battle.BeginCommandPhase();
        return battle;
    }
}
