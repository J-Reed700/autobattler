using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>
/// Asks the run, and the battle it fights, for what the battle screen does to them: switching the battle mode,
/// starting and playing a clash, settling the ended battle, claiming the reward's spoils and card, and finishing the
/// reward. Each operation says whether it was done, and a refusal is reported, never dropped: the screen then stays as
/// it was.
/// </summary>
internal sealed class BattleRunPresenter
{
    private readonly RunSession _run;
    private readonly Func<RunOperationResult> _completeBattle;
    private readonly Action<string> _reportRefusal;

    /// <param name="run">The run the screen is bound to.</param>
    /// <param name="completeBattle">Settles the run's ended battle, as the game completes it.</param>
    /// <param name="reportRefusal">Reports a refusal where a player or tester sees it: Godot's error log, in play.</param>
    public BattleRunPresenter(RunSession run, Func<RunOperationResult> completeBattle, Action<string> reportRefusal)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(completeBattle);
        ArgumentNullException.ThrowIfNull(reportRefusal);
        _run = run;
        _completeBattle = completeBattle;
        _reportRefusal = reportRefusal;
    }

    /// <summary>Switches the run's battles to the other mode: blitz after tactical clash, tactical clash after blitz.</summary>
    public bool SwitchMode()
    {
        BattleModeKind next = _run.GetSnapshot().Settings.Mode == BattleModeKind.TacticalClash
            ? BattleModeKind.RealtimeBlitz
            : BattleModeKind.TacticalClash;
        return Done(_run.SetMode(next), $"switch its battles to {next}");
    }

    /// <summary>Starts a clash pulse in <paramref name="battle"/>, the run's battle.</summary>
    public bool StartClash(BattleSession battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return Done(battle.Execute(new StartClashPulseCommand()), "start a clash pulse");
    }

    /// <summary>Plays <paramref name="ticks"/> ticks of the clash running in <paramref name="battle"/>, the run's battle.</summary>
    public bool AdvanceClash(BattleSession battle, int ticks)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return Done(battle.Execute(new AdvanceTicksCommand(ticks)), $"advance its clash by {ticks} ticks");
    }

    /// <summary>Settles the ended battle: the run takes the battle's outcome and its drops, and moves to what follows.</summary>
    public bool CompleteBattle() => Done(_completeBattle(), "complete its ended battle");

    public bool ClaimRelic() => Done(_run.ClaimRewardRelic(), "give the reward's relic");

    public bool ClaimItem() => Done(_run.ClaimRewardItem(), "give the reward's gear");

    public bool ClaimCard(CardDefId card) => Done(_run.ClaimRewardCard(card), $"add the reward card {card.Value} to the deck");

    public bool FinishReward() => Done(_run.FinishReward(), "finish the battle's reward");

    private bool Done(RunOperationResult result, string operation)
    {
        if (!result.Succeeded)
        {
            _reportRefusal($"The run refused to {operation} ({result.Error}), so the battle screen stays as it was.");
        }

        return result.Succeeded;
    }

    private bool Done(CommandResult result, string operation)
    {
        if (!result.Succeeded)
        {
            _reportRefusal($"The battle refused to {operation} ({result.Error}), so the battle screen stays as it was.");
        }

        return result.Succeeded;
    }
}
