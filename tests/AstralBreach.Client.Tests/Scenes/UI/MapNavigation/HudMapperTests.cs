using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.MapNavigation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.MapNavigation.ActMapSamples;

namespace AstralBreach.Client.Tests.Scenes.UI.MapNavigation;

public sealed class HudMapperTests
{
    private readonly ActMapSamples _samples = new();

    [Fact]
    public void TheActIsNamedByItsSubtitleInCapitalsAndItsNumberedTitle()
    {
        RunSnapshot run = _samples.Run with { Progress = _samples.Run.Progress with { ActNumber = 2, TotalActs = 3 } };

        ActHeaderModel act = HudMapper.Map(run).Act;

        Assert.Equal(2, act.ActNumber);
        Assert.Equal("MOLTEN OBSIDIAN REACTOR", act.Eyebrow);
        Assert.Equal("ACT 2 / 3 — THE SUNKEN FORGE-SPIRE", act.Title);
    }

    [Fact]
    public void TheCommanderIsShownByNameWithTheirTitleOnHover()
    {
        CommanderDefinition commander = _samples.Run.Commander.Definition;

        CommanderBadgeModel badge = HudMapper.Map(_samples.Run).Commander;

        Assert.Equal(commander.UnitDefId, badge.Portrait);
        Assert.Equal(commander.Name, badge.Name);
        Assert.Equal(commander.Name[..1].ToUpperInvariant(), badge.Initial);
        Assert.Equal($"{commander.Name} — {commander.Title}", badge.Tooltip);
    }

    [Fact]
    public void ACommanderWithoutATitleIsNamedAloneOnHover()
    {
        RunSnapshot run = _samples.Run with
        {
            Commander = _samples.Run.Commander with { Definition = _samples.Run.Commander.Definition with { Title = "  " } }
        };

        Assert.Equal(run.Commander.Definition.Name, HudMapper.Map(run).Commander.Tooltip);
    }

    [Fact]
    public void TheHullAndSalvageAreShownAsTheRunHoldsThem()
    {
        RunSnapshot run = _samples.Run with
        {
            Commander = _samples.Run.Commander with { CurrentHp = 62, MaxHp = 88 },
            Inventory = _samples.Run.Inventory with { Salvage = 135 }
        };

        TelemetryModel telemetry = HudMapper.Map(run).Telemetry;

        Assert.Equal("62/88", telemetry.Hull.Text);
        Assert.Equal(62, telemetry.Hull.CurrentHp);
        Assert.Equal(88, telemetry.Hull.MaxHp);
        Assert.Equal("135 ◈", telemetry.Salvage);
    }

    [Fact]
    public void BeforeTheFirstJumpTheFloorReadsZero()
    {
        RunSnapshot run = _samples.On(Diamond(current: null, visited: [], reachable: [1]));

        Assert.Equal("FLOOR 0 / 4", HudMapper.Map(run).Telemetry.Floor);
    }

    [Fact]
    public void TheFloorTheCommanderStandsOnIsCountedFromOne()
    {
        RunSnapshot run = _samples.On(Diamond(current: 4, visited: [1, 2, 4], reachable: [5]));

        Assert.Equal("FLOOR 3 / 4", HudMapper.Map(run).Telemetry.Floor);
    }

    [Fact]
    public void AStandardBreachShowsNoDepthReadout()
    {
        Assert.Null(HudMapper.Map(_samples.Run).Telemetry.Depth);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(5, true)]
    public void ADeepBreachReadsInTheEnemysRedFromDepthThree(int depth, bool harsh)
    {
        RunSnapshot run = _samples.Run with { Settings = _samples.Run.Settings with { BreachDepth = depth } };
        BreachDepthModifiers modifiers = BreachDepthModifiers.ForDepth(depth);

        DepthReadout readout = HudMapper.Map(run).Telemetry.Depth!;

        Assert.Equal($"DEPTH {depth}", readout.Text);
        Assert.Equal(harsh, readout.IsHarsh);
        Assert.Equal($"{modifiers.Title}: {string.Join(" ", modifiers.ActiveRuleSummaries)}", readout.Tooltip);
    }

    [Fact]
    public void EachRelicIsAChipInTheOrderTheRunHoldsThem()
    {
        RelicDefinition[] relics = [.. _samples.Catalog.Relics.Values.Take(3)];
        RunSnapshot run = _samples.Run with { Inventory = _samples.Run.Inventory with { Relics = relics } };

        IReadOnlyList<RelicChipModel> chips = HudMapper.Map(run).Relics;

        Assert.Equal(relics.Select(relic => relic.Name), chips.Select(chip => chip.Name));
        Assert.Equal(relics.Select(relic => relic.Rarity), chips.Select(chip => chip.Rarity));
        Assert.Equal($"{relics[0].Name} [{relics[0].Rarity}]\n{relics[0].Description}", chips[0].Tooltip);
    }

    [Fact]
    public void ARunWithoutRelicsHasNoChips()
    {
        RunSnapshot run = _samples.Run with { Inventory = _samples.Run.Inventory with { Relics = [] } };

        Assert.Empty(HudMapper.Map(run).Relics);
    }

    [Fact]
    public void WithoutGearInTheStashTheDeckButtonCountsOnlyTheDeck()
    {
        RunSnapshot run = _samples.Run with { Inventory = _samples.Run.Inventory with { ItemStash = [] } };

        CommandButtonsModel buttons = HudMapper.Map(run).Buttons;

        Assert.Equal($"DECK ({run.Inventory.Deck.Count})", buttons.Deck);
        Assert.False(buttons.DeckHasGear);
        Assert.Equal("Open Command Deck & Cybernetic Armory", buttons.DeckTooltip);
    }

    [Fact]
    public void GearInTheStashIsCountedOnTheDeckButtonAndItsTip()
    {
        ItemDefId[] gear = [.. _samples.Catalog.Items.Keys.Take(2)];
        RunSnapshot run = _samples.Run with { Inventory = _samples.Run.Inventory with { ItemStash = gear } };

        CommandButtonsModel buttons = HudMapper.Map(run).Buttons;

        Assert.Equal($"DECK ({run.Inventory.Deck.Count} · 2 GEAR)", buttons.Deck);
        Assert.True(buttons.DeckHasGear);
        Assert.Equal("Open Command Deck & Cybernetic Armory (2 unequipped gear item(s) in stash!)", buttons.DeckTooltip);
    }

    [Theory]
    [InlineData(BattleModeKind.TacticalClash, "MODE: CLASH")]
    [InlineData(BattleModeKind.RealtimeBlitz, "MODE: BLITZ")]
    public void TheModePillNamesTheRunsBattleMode(BattleModeKind mode, string expected)
    {
        RunSnapshot run = _samples.Run with { Settings = _samples.Run.Settings with { Mode = mode } };

        Assert.Equal(expected, HudMapper.Map(run).Buttons.Mode);
    }
}
