using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.RunEnd;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

public sealed class RunEndMapperTests
{
    private readonly RunEndSamples _runs = new();

    private CommanderDefinition Commander => _runs.Content.Commander;

    [Fact]
    public void AWonRunIsConqueredBeneathTheCitadelInBrass()
    {
        RunEndModel model = RunEndMapper.Map(_runs.Ended(RunPhase.Victory, 3), fatalSummary: null, fatalLog: []);

        Assert.Equal("bg_title_citadel", model.BackdropKey);
        Assert.Equal(RunEndTone.AccentBrass, model.Outcome.Accent);
        Assert.Equal("BREACH CONQUERED", model.Outcome.Title);
        Assert.Equal("Act 3 of 3 cleared. The Singularity Citadel core falls silent beneath your command.", model.Outcome.Subtitle);
        Assert.True(model.Debrief.Victory);
    }

    [Fact]
    public void ALostRunIsTerminatedInRed()
    {
        RunEndModel model = RunEndMapper.Map(_runs.Ended(RunPhase.Defeat, 2), fatalSummary: null, fatalLog: []);

        Assert.Equal(RunEndTone.EnemyAccent, model.Outcome.Accent);
        Assert.Equal("EXPEDITION TERMINATED", model.Outcome.Title);
        Assert.Equal("Expedition signal lost in Act 2 of 3. Telemetry archive sealed.", model.Outcome.Subtitle);
        Assert.False(model.Debrief.Victory);
    }

    [Theory]
    [InlineData(1, "bg_astral_breach")]
    [InlineData(2, "bg_act2_forge_spire")]
    [InlineData(3, "bg_act3_singularity")]
    [InlineData(4, "bg_act3_singularity")]
    public void ALostRunShowsTheBackdropOfTheActItEndedIn(int actNumber, string backdropKey)
    {
        Assert.Equal(backdropKey, RunEndMapper.Map(_runs.Ended(RunPhase.Defeat, actNumber), fatalSummary: null, fatalLog: []).BackdropKey);
    }

    [Fact]
    public void TheEyebrowNamesTheCommanderTheDepthTheModeAndTheSeed()
    {
        RunSnapshot clash = _runs.Ended(RunPhase.Defeat, 1);
        RunSnapshot blitz = clash with { Settings = clash.Settings with { Mode = BattleModeKind.RealtimeBlitz, Seed = 42 } };

        Assert.Equal(
            $"{Commander.Name.ToUpperInvariant()}  ·  DEPTH 0  ·  TACTICAL CLASH  ·  SEED 1",
            RunEndMapper.Map(clash, fatalSummary: null, fatalLog: []).Outcome.Eyebrow);
        Assert.Equal(
            $"{Commander.Name.ToUpperInvariant()}  ·  DEPTH 0  ·  REAL-TIME BLITZ  ·  SEED 42",
            RunEndMapper.Map(blitz, fatalSummary: null, fatalLog: []).Outcome.Eyebrow);
    }

    [Fact]
    public void TheCommanderTrayNamesTheCommanderAndTheirRun()
    {
        RunEndCommanderModel commander = RunEndMapper.Map(_runs.Ended(RunPhase.Defeat, 2), fatalSummary: null, fatalLog: []).Commander;

        Assert.Equal(
            new RunEndCommanderModel(
                Commander.Id,
                Commander.UnitDefId,
                NameInitialText.For(Commander.Name),
                $"{Commander.Name}  —  {Commander.Title}",
                $"{AstralPalette.FormatFactionLabel(Commander.FactionTag)}  ·  HP 60/75  ·  D0 {BreachDepthModifiers.ForDepth(0).Title.ToUpperInvariant()}  ·  2 ELITES SLAIN"),
            commander);
    }

    [Fact]
    public void TheRelicsAreCountedAndCardedInTheOrderTheRunRecoveredThem()
    {
        RelicDefinition reaper = _runs.Content.Catalog.GetRelic(new RelicDefId("void_reaper"));
        RelicDefinition hive = _runs.Content.Catalog.GetRelic(new RelicDefId("nanite_hive"));
        RunSnapshot run = _runs.Ended(RunPhase.Victory, 3);
        run = run with { Inventory = run.Inventory with { Relics = [reaper, hive] } };

        RunEndRelicsModel relics = RunEndMapper.Map(run, fatalSummary: null, fatalLog: []).Relics;

        Assert.Equal("2 RELICS", relics.Count);
        Assert.Equal(
            [
                new RunEndRelicModel(RelicRarity.Rare, reaper.Name, "RARE", reaper.Description, $"{reaper.Name} [Rare]\n{reaper.Description}"),
                new RunEndRelicModel(RelicRarity.Boss, hive.Name, "BOSS", hive.Description, $"{hive.Name} [Boss]\n{hive.Description}"),
            ],
            relics.Relics);
    }

    [Fact]
    public void OneRelicIsCountedAsOneAndNoneAsNone()
    {
        RunSnapshot run = _runs.Ended(RunPhase.Victory, 3);
        RunSnapshot one = run with { Inventory = run.Inventory with { Relics = [_runs.Content.Catalog.GetRelic(new RelicDefId("void_reaper"))] } };

        Assert.Equal("1 RELIC", RunEndMapper.Map(one, fatalSummary: null, fatalLog: []).Relics.Count);
        Assert.Equal("0 RELICS", RunEndMapper.Map(run, fatalSummary: null, fatalLog: []).Relics.Count);
        Assert.Empty(RunEndMapper.Map(run, fatalSummary: null, fatalLog: []).Relics.Relics);
    }

    [Fact]
    public void TheTrophyIsTheRunsVictoryDrop()
    {
        var jade = new CosmeticDefId("cos_frame_chrono_jade");
        RunSnapshot run = _runs.Ended(RunPhase.Victory, 3);
        run = run with { PhaseState = run.PhaseState with { VictoryCosmeticReward = jade } };

        Assert.Equal(jade, RunEndMapper.Map(run, fatalSummary: null, fatalLog: []).Trophy);
        Assert.Null(RunEndMapper.Map(_runs.Ended(RunPhase.Defeat, 2), fatalSummary: null, fatalLog: []).Trophy);
    }
}
