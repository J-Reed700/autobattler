using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>
/// What the battle screen keeps while it shows a run: what it was bound with, the battle in play, the player's
/// selection, the clash's pace and kill streak, and whether the ended battle was settled. The screen's parts share it.
/// </summary>
internal sealed class BattleScreenState
{
    private BattleBinding? _binding;

    /// <summary>Whether the screen has been bound to a run.</summary>
    public bool IsBound => _binding is not null;

    /// <exception cref="InvalidOperationException">The screen has not been bound to a run yet.</exception>
    public BattleBinding Binding => _binding ?? throw new InvalidOperationException("The battle screen has not been bound to a run yet.");

    /// <summary>The bound run's sound effects; null before the screen is bound, or where it plays none.</summary>
    public SfxManager? Sfx => _binding?.Sfx;

    /// <summary>The hero cosmetics the player owns and wears, as the game last gave them.</summary>
    public HeroCosmeticsSnapshot Cosmetics { get; private set; } = HeroCosmeticsSnapshot.Empty;

    /// <summary>The battle in play; null while the screen shows the reward of one that ended, or before it is bound.</summary>
    public BattleSession? Session { get; private set; }

    public BattleSelection Selection { get; } = new();

    public BattlePace Pace { get; } = new();

    /// <summary>The clash pulse's kill streak, as the last batch of events left it.</summary>
    public KillStreak Streak { get; private set; }

    /// <summary>The final causal telemetry captured when the last battle settled, shown in the Breach Spoils debrief.</summary>
    public BattleTelemetrySnapshot? LastBattleTelemetry { get; private set; }

    /// <summary>
    /// Whether the screen has taken up the end of the battle in play. It does so once, so a settlement the run refuses
    /// is not asked for again.
    /// </summary>
    public bool CompletionHandled { get; private set; }

    /// <summary>
    /// Binds the screen to <paramref name="binding"/>'s run and its active battle, if any, with nothing selected, no
    /// hitstop or streak, and the battle's end not yet taken up.
    /// </summary>
    public void Bind(BattleBinding binding, HeroCosmeticsSnapshot cosmetics)
    {
        _binding = binding;
        Cosmetics = cosmetics;
        Session = binding.Run.ActiveBattle;
        CompletionHandled = false;
        if (Session is not null)
        {
            LastBattleTelemetry = null;
        }

        Selection.Reset();
        Pace.Reset();
        Streak = KillStreak.None;
    }

    /// <summary>Retains the final causal telemetry of a finished battle for the post-battle debrief.</summary>
    public void RecordFinalTelemetry(BattleTelemetrySnapshot telemetry) =>
        LastBattleTelemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));

    /// <summary>Takes up <paramref name="cosmetics"/>, the hero cosmetics the player now owns and wears.</summary>
    public void Redress(HeroCosmeticsSnapshot cosmetics) => Cosmetics = cosmetics;

    /// <summary>Keeps <paramref name="streak"/>, as a batch of events left it, for the pulse's next batch to carry on.</summary>
    public void CarryStreak(KillStreak streak) => Streak = streak;

    /// <summary>Starts the kill streak again, as a new clash pulse does.</summary>
    public void RestartStreak() => Streak = KillStreak.None;

    /// <summary>Notes that the screen has taken up the end of the battle in play, so it does so only once.</summary>
    public void MarkCompletionHandled() => CompletionHandled = true;

    /// <summary>Lets go of the battle once the run has settled it.</summary>
    public void EndSession() => Session = null;
}
