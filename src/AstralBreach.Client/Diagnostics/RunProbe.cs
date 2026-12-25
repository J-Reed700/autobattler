using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Read-only view of the run GameApp is currently driving. The smoke driver only reads snapshots through
/// this probe; every change to the run goes through the screens' smoke seams, as a player's input would.
/// </summary>
public sealed class RunProbe
{
    private readonly Func<RunSession?> _currentSession;

    public RunProbe(Func<RunSession?> currentSession)
    {
        _currentSession = currentSession ?? throw new ArgumentNullException(nameof(currentSession));
    }

    /// <summary>Snapshot of the active run; throws when GameApp has no run (for example on the title screen).</summary>
    public RunSnapshot Run =>
        (_currentSession() ?? throw new SmokeTestFailure("GameApp has no active run session.")).GetSnapshot();

    /// <summary>Snapshot of the battle in progress, or null between battles.</summary>
    public BattleSnapshot? Battle => _currentSession()?.ActiveBattle?.GetSnapshot();

    /// <summary>Layout of the battle board in progress, or null between battles.</summary>
    public BattleBoardSnapshot? BattleBoard => _currentSession()?.ActiveBattle?.Board;
}
