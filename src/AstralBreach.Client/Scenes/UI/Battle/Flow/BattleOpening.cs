using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Battle.Callouts;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Opens the bound battle: a fresh combat log, the board with its actors rebuilt, the toast that names the encounter,
/// and the commander's opening bark. A boss fight opens with the wave horn, the BOSS CONTACT callout, the board's
/// impact and the boss's entrance taunt.
/// </summary>
internal sealed class BattleOpening
{
    private const float BossTauntDelaySeconds = 0.45f;

    private readonly BattleScreenState _state;
    private readonly CombatLogPanel _combatLog;
    private readonly HexBoard3DView _board;
    private readonly CommanderBarkOverlay _barks;
    private readonly MomentCallout _callout;
    private readonly Action<string> _toast;
    private readonly BattleRefresh _refresh;

    /// <param name="state">The bound run, its battle, catalog and sounds.</param>
    /// <param name="combatLog">Starts the battle's log.</param>
    /// <param name="board">Lands a boss's arrival.</param>
    /// <param name="barks">Plays the commander's opening bark and a boss's taunt.</param>
    /// <param name="callout">Calls a boss's contact.</param>
    /// <param name="toast">Shows a toast under the energy core.</param>
    /// <param name="refresh">Shows the battle.</param>
    public BattleOpening(
        BattleScreenState state,
        CombatLogPanel combatLog,
        HexBoard3DView board,
        CommanderBarkOverlay barks,
        MomentCallout callout,
        Action<string> toast,
        BattleRefresh refresh)
    {
        _state = state;
        _combatLog = combatLog;
        _board = board;
        _barks = barks;
        _callout = callout;
        _toast = toast;
        _refresh = refresh;
    }

    /// <summary>Opens <paramref name="battle"/>, the bound run's battle, for its commander.</summary>
    public void Open(BattleSession battle)
    {
        _ = battle.DrainVisualEvents();
        BattleSnapshot start = battle.GetSnapshot();
        _combatLog.ResetForBattle(_state.Binding.Catalog, start);

        BattleIntro intro = BattleIntro.For(start);
        if (intro.IsBossFight)
        {
            _state.Sfx?.PlayWaveHorn();
        }

        _toast(intro.Toast);
        _refresh.Refresh(resetActors: true);
        if (intro.Callout is { } callout)
        {
            _callout.Show(callout.Headline, BattleScreenPalette.Of(callout.Tone));
        }

        if (intro.IsBossFight)
        {
            _board.TriggerBossArrivalImpact();
        }

        CommanderDefinition commander = _state.Binding.Run.GetSnapshot().Commander.Definition;
        _barks.TryTriggerCommanderBark(commander.UnitDefId, commander.FactionTag, intro.Bark, force: true);
        if (intro.Boss is { } boss)
        {
            _barks.ShowBossEntranceTaunt(boss.DefId, boss.Name, delaySeconds: BossTauntDelaySeconds);
        }
    }
}
