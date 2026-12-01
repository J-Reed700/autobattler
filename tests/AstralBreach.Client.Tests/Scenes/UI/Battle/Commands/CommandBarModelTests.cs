using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Commands;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Commands;

public sealed class CommandBarModelTests
{
    [Fact]
    public void ACommandPhaseCanStartTheClashAndStepTheCommander()
    {
        Assert.Equal(
            new CommandBarModel(ClashDisabled: false, "START CLASH", StepDisabled: false, "STEP COMMANDER (M)", StepActive: false),
            CommandBarModel.For(TestBattle.With(), commanderStepMode: false));
    }

    [Theory]
    [InlineData(BattlePhase.ClashPulse, BattleOutcome.InProgress)]
    [InlineData(BattlePhase.Command, BattleOutcome.Victory)]
    [InlineData(BattlePhase.Ended, BattleOutcome.Defeat)]
    public void TheClashStartsOnlyFromACommandPhaseInProgress(BattlePhase phase, BattleOutcome outcome)
    {
        BattleSnapshot battle = TestBattle.With();
        battle = battle with { Flow = battle.Flow with { Phase = phase, Outcome = outcome } };

        Assert.True(CommandBarModel.For(battle, commanderStepMode: false).ClashDisabled);
    }

    [Fact]
    public void ABlitzRunsItsClashLive()
    {
        BattleSnapshot battle = TestBattle.With();
        battle = battle with { Flow = battle.Flow with { Mode = BattleModeKind.RealtimeBlitz } };

        Assert.Equal("BLITZ LIVE", CommandBarModel.For(battle, commanderStepMode: false).ClashText);
    }

    [Fact]
    public void AnAimedStepLightsItsButtonAndAsksForAHex()
    {
        CommandBarModel bar = CommandBarModel.For(TestBattle.With(), commanderStepMode: true);

        Assert.Equal(("PICK ADJACENT HEX", true), (bar.StepText, bar.StepActive));
    }

    [Fact]
    public void ACommanderThatHasSteppedCantStepAgain()
    {
        BattleSnapshot battle = TestBattle.With();
        battle = battle with { Commander = battle.Commander with { StepAvailable = false } };

        Assert.True(CommandBarModel.For(battle, commanderStepMode: false).StepDisabled);
    }
}
