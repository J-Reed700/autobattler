using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Presentation.TestDeckCards;

namespace AstralBreach.Client.Tests.Presentation;

/// <summary>
/// The forge's words come from the snapshot's forge-rest data: these use a 25% rest, which the rules don't have, so no
/// line can be repeating the rule's own figure.
/// </summary>
public sealed class ForgeCampTextTests
{
    private static readonly ForgeRestSnapshot QuarterRest = new(MaxHpPercent: 25, Heal: 25, HpAfter: 75, ActualGain: 25);

    /// <summary>A 25% rest on an 80 HP hull at 70 HP: it heals 20 but gains only 10, so every figure differs.</summary>
    private static readonly ForgeRestSnapshot CappedQuarterRest = new(MaxHpPercent: 25, Heal: 20, HpAfter: 80, ActualGain: 10);

    [Fact]
    public void TheTabTooltipStatesTheShareTheRestRepairs()
    {
        Assert.Equal("Restore +25% Max HP", ForgeCampText.RestTooltip(QuarterRest));
    }

    [Fact]
    public void TheRestDetailStatesTheRepairAndTheHullItLeaves()
    {
        var commander = new RunCommanderSnapshot(Commander(), CurrentHp: 50, MaxHp: 100, EquippedItemIds: [], QuarterRest);

        Assert.Equal(
            "Foundry drones mend your Commander's hull for +25% Max HP (+25 HP).\nProjected Hull: 50 → 75 / 100 (+25 HP)",
            ForgeCampText.RestDetail(commander));
    }

    [Fact]
    public void TheRestDetailStatesTheFullRepairButOnlyTheHullGainedUpToMaxHp()
    {
        var commander = new RunCommanderSnapshot(Commander(), CurrentHp: 70, MaxHp: 80, EquippedItemIds: [], CappedQuarterRest);

        Assert.Equal(
            "Foundry drones mend your Commander's hull for +25% Max HP (+20 HP).\nProjected Hull: 70 → 80 / 80 (+10 HP)",
            ForgeCampText.RestDetail(commander));
    }

    [Fact]
    public void TheMapPreviewOffersAnUpgradeWhileADeckCardCanTakeOne()
    {
        Assert.Equal(
            "Repair Hull (+25% Max HP), Upgrade a Card, Enchant a Unit/Banner, or Ascend a Unit.",
            ForgeCampText.MapPreview(QuarterRest, [Upgraded, Costly]));
    }

    [Fact]
    public void TheMapPreviewOffersNoUpgradeOnceNoDeckCardCanTakeOne()
    {
        Assert.Equal(
            "Repair Hull (+25% Max HP), Enchant a Unit/Banner, or Ascend a Unit.",
            ForgeCampText.MapPreview(QuarterRest, [Upgraded, Upgraded with { RunCardId = new RunCardId(5) }]));
    }

    private static CommanderDefinition Commander() => new(
        new CommanderDefId("commander_test"),
        0,
        new UnitDefId("unit_test"),
        "Test Commander",
        FactionTag.Neutral,
        new CommanderBlurb("Tester", "A test commander."),
        new StartingKit(new RelicDefId("relic_test"), DeckCardIds: []));
}
