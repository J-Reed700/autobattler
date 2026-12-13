using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Battle.Commands;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Client.Scenes.UI.Battle.Targeting;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>
/// The built battle screen: its views, and the parts that drive them, composed and wired to the views' controls. The
/// screen hands it the run to show, each frame and the input nothing else handled.
/// </summary>
internal sealed class LiveBattle
{
    private readonly BattleScreenState _state = new();
    private readonly BattleScene _scene;
    private readonly BattleRefresh _refresh;
    private readonly CardTargeting _cards;
    private readonly HexTargeting _hexes;
    private readonly ClashControl _clash;
    private readonly RewardView _reward;
    private readonly RunBinder _binder;
    private readonly BattleOpening _opening;
    private readonly BattleFrame _frame;
    private readonly BattleHotkeys _hotkeys;

    /// <summary>Builds the screen's views into <paramref name="screen"/> and wires them.</summary>
    /// <param name="art">The art the screen draws.</param>
    /// <param name="screen">The battle screen.</param>
    /// <param name="combatLog">The combat log, which the screen made before it was built.</param>
    /// <param name="newBoard">Builds the board.</param>
    /// <param name="signals">Tells the game what the player asked for.</param>
    public LiveBattle(ArtLibrary art, Control screen, CombatLogPanel combatLog, Func<HexBoard3DView> newBoard, BattleSignals signals)
    {
        _scene = new BattleScene(art, screen, _state, combatLog, newBoard);
        Action<string> toast = _scene.Commands.Toast;
        var aim = new SelectionView(_state.Selection, _scene.Commands.Hand, _scene.Board);
        var juice = new JuicePlayer(toast, _scene.Board, _scene.Callout, _scene.Barks);
        var events = new EventPlayback(_state, _scene.Board, combatLog, juice);
        _refresh = new BattleRefresh(_state, _scene.Board, events, aim, _scene.TopBar, _scene.Synergies, _scene.Commands);
        _refresh.Refreshed += RefreshRecountIfOpen;

        _cards = new CardTargeting(_state, aim, _scene.Inspector, toast, _refresh);
        var units = new UnitTargeting(_state, aim, _scene.Inspector, toast, _refresh);
        var commander = new CommanderStepping(_state, toast, _refresh);
        _hexes = new HexTargeting(_state, _cards, units, commander, toast, _refresh);
        _clash = new ClashControl(_state, toast, _refresh);

        _reward = new RewardView(art, _state, _scene.Reward, signals);
        _binder = new RunBinder(
            _state,
            _scene.Inspector,
            _scene.TopBar,
            _scene.Barks,
            _scene.Callout,
            _scene.Reward,
            new RunLook(_state, _scene.Board, _scene.TopBar, _scene.Barks, _scene.Inspector, _scene.Commands.Hand));
        _opening = new BattleOpening(_state, combatLog, _scene.Board, _scene.Barks, _scene.Callout, toast, _refresh);
        _frame = new BattleFrame(_state, _scene.Callout, new BattleEnding(_state, _scene.Barks, _scene.Recount, _reward, signals.RunEndedRequested), _refresh);
        _hotkeys = new BattleHotkeys(_scene.Reward, _refresh, _clash, commander, ToggleRecount);

        Connect(units, commander);
        new UtilityControls(_state, _scene.TopBar.Utilities, signals, Bind).Connect();
    }

    /// <summary>Whether the reward modal is showing.</summary>
    public bool IsRewardOpen => _scene.Reward.IsOpen;

    /// <summary>
    /// Binds the screen to <paramref name="binding"/>'s run, whose player owns and wears <paramref name="cosmetics"/>,
    /// then opens the run's battle, or shows the reward the last one left.
    /// </summary>
    public void Bind(BattleBinding binding, HeroCosmeticsSnapshot cosmetics)
    {
        _scene.Recount.Close();
        _binder.Bind(binding, cosmetics);
        if (_state.Session is { } battle)
        {
            _opening.Open(battle);
        }
        else if (binding.Run.GetSnapshot().Phase == RunPhase.BattleReward)
        {
            _scene.Board.Clear();
            _scene.Commands.Hand.SetHand([], null);
            _scene.Commands.Toast(string.Empty);
            _scene.Synergies.Clear();
            _reward.Show();
        }
    }

    /// <summary>Takes up <paramref name="cosmetics"/>, the cosmetics the player now owns and wears.</summary>
    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics) => _binder.Redress(cosmetics);

    /// <summary>Calls out <paramref name="headline"/> in <paramref name="accent"/>.</summary>
    public void ShowMomentCallout(string headline, Color accent) => _scene.Callout.Show(headline, accent);

    /// <summary>Moves the screen on by <paramref name="delta"/> seconds.</summary>
    public void Advance(double delta) => _frame.Advance(delta);

    /// <summary>Acts on <paramref name="input"/>, which nothing else handled.</summary>
    public void HandleInput(InputEvent input) => _hotkeys.Handle(input);

    /// <summary>Clicks <paramref name="card"/> in the hand.</summary>
    public void ClickCard(CardSnapshot card) => _cards.Click(card);

    /// <summary>Whether <paramref name="card"/> is the hand card selected for targeting.</summary>
    public bool IsCardSelected(CardSnapshot card) => _state.Selection.IsSelected(card);

    /// <summary>Clicks the board hex <paramref name="hex"/>.</summary>
    public void ClickHex(HexCoord hex) => _hexes.Click(hex);

    /// <summary>Drops any card selection, commander step or picked-up unit.</summary>
    public void CancelSelection() => _refresh.ClearSelection();

    /// <summary>Starts a clash, as START CLASH does.</summary>
    public void StartClash() => _clash.StartClash();

    /// <summary>Finishes the reward, as the reward modal's last button does.</summary>
    public void FinishReward() => _reward.Finish();

    /// <summary>Toggles the live Astral Recount causal telemetry drawer and refreshes it when opened.</summary>
    public void ToggleRecount()
    {
        _scene.Recount.Toggle();
        if (_scene.Recount.IsOpen && _state.Session is { } session)
        {
            _scene.Recount.Show(session.GetTelemetry());
        }
    }

    private void RefreshRecountIfOpen(BattleSession session)
    {
        if (_scene.Recount.IsOpen)
        {
            _scene.Recount.Show(session.GetTelemetry());
        }
    }

    private void Connect(UnitTargeting units, CommanderStepping commander)
    {
        HexBoard3DView board = _scene.Board;
        board.HexClicked += _hexes.Click;
        board.HexHovered += units.Inspect;
        board.UnitPickupChanged += units.TakePickup;
        board.UnitRepositionRequested += units.Reposition;
        board.HitstopRequested += _state.Pace.Hold;

        _scene.Commands.Hand.CardClicked += _cards.Click;
        _scene.Commands.Hand.CardHovered += _cards.Hover;
        _scene.Commands.StepPressed += commander.Toggle;
        _scene.Commands.ClashPressed += _clash.StartClash;
    }
}
