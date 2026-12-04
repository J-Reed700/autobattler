using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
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
        Assert.Equal(CommanderText.NameAndTitle(commander), badge.Tooltip);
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

        Assert.Equal(HullSalvageMapper.For(62, 88, 135), telemetry.HullSalvage);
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

    [Fact]
    public void TheDepthReadsAsTheTopBarsShareIt()
    {
        RunSnapshot run = _samples.Run with { Settings = _samples.Run.Settings with { BreachDepth = 4 } };

        Assert.Equal(RunTelemetryMapper.Depth(4), HudMapper.Map(run).Telemetry.Depth);
    }

    [Fact]
    public void EachRelicIsAChipInTheOrderTheRunHoldsThem()
    {
        RelicDefinition[] relics = [.. _samples.Catalog.Relics.Values.Take(3)];
        RunSnapshot run = _samples.Run with { Inventory = _samples.Run.Inventory with { Relics = relics } };

        Assert.Equal([.. relics.Select(RunTelemetryMapper.Relic)], HudMapper.Map(run).Relics);
    }

    [Fact]
    public void ARunWithoutRelicsHasNoChips()
    {
        RunSnapshot run = _samples.Run with { Inventory = _samples.Run.Inventory with { Relics = [] } };

        Assert.Empty(HudMapper.Map(run).Relics);
    }

    [Theory]
    [InlineData(BattleModeKind.TacticalClash)]
    [InlineData(BattleModeKind.RealtimeBlitz)]
    public void TheButtonsReadAsTheTopBarsShareThem(BattleModeKind mode)
    {
        RunSnapshot run = _samples.Run with { Settings = _samples.Run.Settings with { Mode = mode } };

        CommandButtonsModel buttons = HudMapper.Map(run).Buttons;

        Assert.Equal(BattleModeText.TopBarReading(mode), buttons.Mode);
        Assert.Equal(RunTelemetryMapper.Deck(run.Inventory), buttons.Deck);
    }
}
