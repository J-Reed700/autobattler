using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>
/// Three anomaly shrines in a row after a skirmish that leaves the run on 50 HP and 115 salvage: one that a poor run
/// cannot pay for, one that raises Max HP and heals, and one that kills.
/// </summary>
public sealed class AnomalyShrineTests
{
    private static readonly AnomalyEventDefId PaidShrineId = new("evt_1");
    private static readonly AnomalyEventDefId WellShrineId = new("evt_2");
    private static readonly AnomalyEventDefId LethalShrineId = new("evt_3");

    private readonly RunAggregate _run;

    public AnomalyShrineTests()
    {
        ActMap map = TestMaps.Linear(
            (MapNodeType.Skirmish, new EncounterDefId("enc_1"), null),
            (MapNodeType.AnomalyShrine, null, PaidShrineId),
            (MapNodeType.AnomalyShrine, null, WellShrineId),
            (MapNodeType.AnomalyShrine, null, LethalShrineId));
        TestContent content = VanguardWorld.Content(VanguardWorld.Commander(), map) with
        {
            AnomalyEvents = Shrines().ToDictionary(static evt => evt.Id),
        };
        _run = Start(VanguardWorld.Commander(), map, 303UL, content);

        // Win Skirmish at 50 HP -> Salvage becomes 115 (< 150).
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));
        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
        Assert.Equal(115, _run.Salvage);
        Assert.Equal(50, _run.CurrentHp);
    }

    private static AnomalyEventDefinition[] Shrines() =>
    [
        new(
            PaidShrineId,
            "Shattered Forge",
            "Choice test",
            [
                new AnomalyChoiceDefinition("Pay 150 Salvage", "Paid", new AnomalyResourceChange(SalvageDelta: -150)),
                new AnomalyChoiceDefinition("Gain +10 MaxHp & +5 Hp", "No double heal", new AnomalyResourceChange(HpDelta: 5, MaxHpDelta: 10))
            ]),
        new(
            WellShrineId,
            "Vitality Well",
            "MaxHp only test",
            [new AnomalyChoiceDefinition("Gain +10 MaxHp only", "Healed by MaxHp delta", new AnomalyResourceChange(HpDelta: 0, MaxHpDelta: 10))]),
        new(
            LethalShrineId,
            "Blood Altar",
            "Lethal test",
            [new AnomalyChoiceDefinition("Bleed out", "Fatal", new AnomalyResourceChange(HpDelta: -200))])
    ];

    [Fact]
    public void AChoiceCostingMoreSalvageThanTheRunHoldsIsRejected()
    {
        // Anomaly 1: Rejects -150 Salvage choice when player only has 115 Salvage.
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunPhase.AnomalyShrine, _run.Phase);

        Assert.Equal(RunOperationError.InsufficientSalvage, _run.ResolveAnomalyChoice(0));
        Assert.Equal(RunPhase.AnomalyShrine, _run.Phase);
    }

    [Fact]
    public void ARefusedChoiceLeavesTheShrineOpenForAnotherChoice()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunOperationError.InsufficientSalvage, _run.ResolveAnomalyChoice(0));

        Assert.Equal(RunOperationError.None, _run.ResolveAnomalyChoice(1));
    }

    [Fact]
    public void AMaxHpGainWithAHealDoesNotHealTwice()
    {
        // Choice 1: MaxHpDelta = +10 AND HpDelta = +5 -> must NOT double-heal (+10 + 5 = 65); only +5 (55).
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));

        Assert.Equal(RunOperationError.None, _run.ResolveAnomalyChoice(1));
        Assert.Equal(110, _run.MaxHp);
        Assert.Equal(55, _run.CurrentHp);
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
    }

    [Fact]
    public void AMaxHpGainAloneRaisesCurrentHpByTheSameAmount()
    {
        // Anomaly 2: MaxHpDelta = +10 with HpDelta = 0 -> increases both MaxHp and CurrentHp by +10 (55 -> 65).
        PassTheFirstShrineWithTheMaxHpChoice();
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(3)));

        Assert.Equal(RunOperationError.None, _run.ResolveAnomalyChoice(0));
        Assert.Equal(120, _run.MaxHp);
        Assert.Equal(65, _run.CurrentHp);
    }

    [Fact]
    public void ALethalHpLossDefeatsTheRun()
    {
        // Anomaly 3: Lethal HP loss transitions to Defeat with CurrentHp == 0.
        PassTheFirstShrineWithTheMaxHpChoice();
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(3)));
        Assert.Equal(RunOperationError.None, _run.ResolveAnomalyChoice(0));
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(4)));

        Assert.Equal(RunOperationError.None, _run.ResolveAnomalyChoice(0));
        Assert.Equal(0, _run.CurrentHp);
        Assert.Equal(RunPhase.Defeat, _run.Phase);
    }

    private void PassTheFirstShrineWithTheMaxHpChoice()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunOperationError.None, _run.ResolveAnomalyChoice(1));
    }
}
