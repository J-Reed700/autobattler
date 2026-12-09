using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Client.Scenes.UI.RunEnd;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI.RunEnd;

public sealed class RunEndMapperTests
{
    private readonly RunEndSamples _runs = new();

    private CommanderDefinition Commander => _runs.Content.Commander;

    [Fact]
    public void AWonRunIsConqueredBeneathTheCitadelInBrass()
    {
        RunSnapshot win = _runs.Ended(RunPhase.Victory, 3);
        RunEndModel model = RunEndMapper.Map(win, fatalSummary: null, fatalLog: [], _runs.Standing(win, rank: 1));

        Assert.Equal("bg_title_citadel", model.BackdropKey);
        Assert.Equal(RunEndTone.AccentBrass, model.Outcome.Accent);
        Assert.Equal("BREACH CONQUERED", model.Outcome.Title);
        Assert.Equal($"Act 3 of {RunActs.Total} cleared. The Singularity Citadel core falls silent beneath your command.", model.Outcome.Subtitle);
        Assert.True(model.Debrief.Victory);
        Assert.True(model.Telemetry.Score.IsNewTopRecord);
        Assert.Equal("NEW #1 RECORD", model.Telemetry.Score.RankText);
    }

    [Fact]
    public void ALostRunIsTerminatedInRed()
    {
        RunSnapshot loss = _runs.Ended(RunPhase.Defeat, 2);
        RunEndModel model = RunEndMapper.Map(loss, fatalSummary: null, fatalLog: [], _runs.Standing(loss, rank: 4));

        Assert.Equal(RunEndTone.EnemyAccent, model.Outcome.Accent);
        Assert.Equal("EXPEDITION TERMINATED", model.Outcome.Title);
        Assert.Equal($"Expedition signal lost in Act 2 of {RunActs.Total}. Telemetry archive sealed.", model.Outcome.Subtitle);
        Assert.False(model.Debrief.Victory);
        Assert.False(model.Telemetry.Score.IsNewTopRecord);
        Assert.Equal("RANK #4", model.Telemetry.Score.RankText);
    }

    [Fact]
    public void AMythicVictoryCelebratesConqueringTheMythicBreach()
    {
        RunSnapshot mythicWin = _runs.Ended(RunPhase.Victory, RunActs.MythicFinal);

        RunEndModel model = RunEndMapper.Map(mythicWin, fatalSummary: null, fatalLog: [], _runs.Standing(mythicWin, rank: 1));

        Assert.Equal("MYTHIC BREACH CONQUERED", model.Outcome.Title);
        Assert.Contains($"Act 4 of {RunActs.Total} cleared", model.Outcome.Subtitle);
        Assert.True(model.Debrief.Victory);
    }

    [Fact]
    public void AVoidAscendantVictoryCelebratesConqueringTheVoidDimension()
    {
        RunSnapshot voidWin = _runs.Ended(RunPhase.Victory, RunActs.Total);

        RunEndModel model = RunEndMapper.Map(voidWin, fatalSummary: null, fatalLog: [], _runs.Standing(voidWin, rank: 1));

        Assert.Equal("bg_act5_void_dimension", model.BackdropKey);
        Assert.Equal("VOID DIMENSION CONQUERED · VOID ASCENDANT", model.Outcome.Title);
        Assert.Contains($"Act 5 of {RunActs.Total} cleared", model.Outcome.Subtitle);
        Assert.True(model.Debrief.Victory);
    }

    [Fact]
    public void AVictoryRunWithoutAVictoryTierThrows()
    {
        RunSnapshot invalid = _runs.Ended(RunPhase.Victory, 3);
        invalid = invalid with { Progress = invalid.Progress with { VictoryTier = RunVictoryTier.None } };

        Assert.Throws<InvalidOperationException>(() => RunEndMapper.Map(invalid, fatalSummary: null, fatalLog: [], _runs.Standing(invalid)));
    }

    [Theory]
    [InlineData(1, "bg_astral_breach")]
    [InlineData(2, "bg_act2_forge_spire")]
    [InlineData(3, "bg_act3_singularity")]
    [InlineData(4, "bg_act4_mythic_breach")]
    [InlineData(5, "bg_act5_void_dimension")]
    public void ALostRunShowsTheBackdropOfTheActItEndedIn(int actNumber, string backdropKey)
    {
        RunSnapshot loss = _runs.Ended(RunPhase.Defeat, actNumber);
        Assert.Equal(backdropKey, RunEndMapper.Map(loss, fatalSummary: null, fatalLog: [], _runs.Standing(loss)).BackdropKey);
    }

    [Fact]
    public void TheEyebrowNamesTheCommanderTheDepthTheModeAndTheSeed()
    {
        RunSnapshot clash = _runs.Ended(RunPhase.Defeat, 1);
        RunSnapshot blitz = clash with { Settings = clash.Settings with { Mode = BattleModeKind.RealtimeBlitz, Seed = 42 } };

        Assert.Equal(
            "VAELIS, THE AEGIS-CONDUIT  ·  DEPTH 0  ·  TACTICAL CLASH  ·  SEED 1",
            RunEndMapper.Map(clash, fatalSummary: null, fatalLog: [], _runs.Standing(clash)).Outcome.Eyebrow);
        Assert.Equal(
            "VAELIS, THE AEGIS-CONDUIT  ·  DEPTH 0  ·  REAL-TIME BLITZ  ·  SEED 42",
            RunEndMapper.Map(blitz, fatalSummary: null, fatalLog: [], _runs.Standing(blitz)).Outcome.Eyebrow);
    }

    [Fact]
    public void TheCommanderTrayNamesTheCommanderAndTheirRun()
    {
        RunSnapshot loss = _runs.Ended(RunPhase.Defeat, 2);
        RunEndCommanderModel commander = RunEndMapper.Map(loss, fatalSummary: null, fatalLog: [], _runs.Standing(loss)).Commander;

        Assert.Equal(
            new RunEndCommanderModel(
                Commander.Id,
                Commander.UnitDefId,
                "Vaelis, The Aegis-Conduit  —  Hardlight Bastion & Orbital Mechs",
                "AEGIS DIRECTORATE  ·  HP 0/75  ·  D0 STANDARD BREACH  ·  2 ELITES SLAIN"),
            commander);
    }

    [Fact]
    public void TheRelicsAreCountedAndCardedInTheOrderTheRunRecoveredThem()
    {
        RelicDefinition reaper = _runs.Content.Catalog.GetRelic(new RelicDefId("void_reaper"));
        RelicDefinition hive = _runs.Content.Catalog.GetRelic(new RelicDefId("nanite_hive"));
        RunSnapshot run = _runs.Ended(RunPhase.Victory, 3);
        run = run with { Inventory = run.Inventory with { Relics = [reaper, hive] } };

        RunEndRelicsModel relics = RunEndMapper.Map(run, fatalSummary: null, fatalLog: [], _runs.Standing(run)).Relics;

        Assert.Equal("2 RELICS", relics.Count);
        Assert.Equal(
            [RelicCardMapper.For(reaper), RelicCardMapper.For(hive)],
            relics.Relics);
    }

    [Fact]
    public void OneRelicIsCountedAsOneAndNoneAsNone()
    {
        RunSnapshot run = _runs.Ended(RunPhase.Victory, 3);
        RunSnapshot one = run with { Inventory = run.Inventory with { Relics = [_runs.Content.Catalog.GetRelic(new RelicDefId("void_reaper"))] } };

        Assert.Equal("1 RELIC", RunEndMapper.Map(one, fatalSummary: null, fatalLog: [], _runs.Standing(one)).Relics.Count);
        Assert.Equal("0 RELICS", RunEndMapper.Map(run, fatalSummary: null, fatalLog: [], _runs.Standing(run)).Relics.Count);
        Assert.Empty(RunEndMapper.Map(run, fatalSummary: null, fatalLog: [], _runs.Standing(run)).Relics.Relics);
    }

    [Fact]
    public void TheTrophyIsTheRunsVictoryDrop()
    {
        var jade = new CosmeticDefId("cos_frame_chrono_jade");
        RunSnapshot run = _runs.Ended(RunPhase.Victory, 3);
        run = run with { PhaseState = run.PhaseState with { VictoryCosmeticReward = jade } };

        Assert.Equal(jade, RunEndMapper.Map(run, fatalSummary: null, fatalLog: [], _runs.Standing(run)).Trophy);
        RunSnapshot loss = _runs.Ended(RunPhase.Defeat, 2);
        Assert.Null(RunEndMapper.Map(loss, fatalSummary: null, fatalLog: [], _runs.Standing(loss)).Trophy);
    }
}
