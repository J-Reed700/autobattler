using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Plays a characterized run from its first map node to victory or defeat, visiting each room with the visit that
/// knows it and probing every phase with the commands that don't belong there.
/// </summary>
internal sealed class RunExplorer
{
    // A three-act run with every probe takes well under this; the cap only stops a game or explorer bug looping forever.
    private const int MaxCommands = 3000;

    private readonly ExplorationContext _context;
    private readonly PhaseProbes _phases;
    private readonly MapVisit _map;
    private readonly BattleVisit _battle;
    private readonly RewardVisit _reward;
    private readonly ForgeVisit _forge;
    private readonly ShopVisit _shop;
    private readonly ShrineVisit _shrine;
    private readonly VaultVisit _vault;
    private readonly ArmoryVisit _armory;
    private readonly TransitionVisit _transition;

    /// <param name="context">The run to play and what its visits work with.</param>
    /// <param name="probedPhases">The phases already probed with other phases' commands, shared by all the runs.</param>
    public RunExplorer(ExplorationContext context, ISet<RunPhase> probedPhases)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
        _phases = new PhaseProbes(context, probedPhases);
        _map = new MapVisit(context);
        _battle = new BattleVisit(context);
        _reward = new RewardVisit(context);
        _forge = new ForgeVisit(context);
        _shop = new ShopVisit(context);
        _shrine = new ShrineVisit(context);
        _vault = new VaultVisit(context);
        _armory = new ArmoryVisit(context);
        _transition = new TransitionVisit(context);
    }

    public void Play()
    {
        _context.Recorder.Start();
        while (true)
        {
            RunSnapshot snapshot = _context.Snapshot();
            if (snapshot.Phase is RunPhase.Victory or RunPhase.Defeat)
            {
                _phases.AfterEnd(snapshot);
                return;
            }

            if (_context.Recorder.Commands >= MaxCommands)
            {
                _context.Recorder.Note("!! command cap reached");
                return;
            }

            _phases.OnEnter(snapshot);
            if (!Visit(_context.Snapshot()))
            {
                _context.Recorder.Note("!! the battle did not finish");
                return;
            }
        }
    }

    private bool Visit(RunSnapshot snapshot)
    {
        switch (snapshot.Phase)
        {
            case RunPhase.MapNavigation:
                _map.Play(snapshot);
                return true;
            case RunPhase.InBattle:
                return _battle.Play(snapshot);
            case RunPhase.BattleReward:
                _reward.Play(snapshot);
                return true;
            case RunPhase.ForgeCamp:
                _forge.Play(snapshot);
                return true;
            case RunPhase.VoidMarket:
                _shop.Play();
                return true;
            case RunPhase.AnomalyShrine:
                _shrine.Play(snapshot);
                return true;
            case RunPhase.TreasureVault:
                _vault.Play(snapshot);
                return true;
            case RunPhase.ArmoryRelay:
                _armory.Play(snapshot);
                return true;
            case RunPhase.ActTransition:
                _transition.Play(snapshot);
                return true;
            default:
                throw new InvalidOperationException($"The explorer has no visit for phase {snapshot.Phase}.");
        }
    }
}
