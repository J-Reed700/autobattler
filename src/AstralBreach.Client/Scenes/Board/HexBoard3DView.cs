using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Lighting;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// The battle screen's hex board: a tilted 3D battlefield with a 2D tactical overlay on top. This Control is its face
/// to the battle screen. It keeps what the screen sets, builds the scene into a <see cref="LiveBoard"/> that draws and
/// plays it, and raises what the player does there as events.
/// </summary>
/// <remarks>
/// The scene is built when the board is first shown or bound. What the battle screen sets before then (the act, the
/// polarity, the selection, the commander's cosmetics and any camera punch) is kept and shown once it is built.
/// </remarks>
public sealed partial class HexBoard3DView : Control
{
    private readonly ArtLibrary _art;
    private readonly BoardState _state;
    private readonly Func<CanvasItem, IBoardCanvas> _overlayCanvasFor;

    private ActTheme _actTheme = ActTheme.AstralPerimeter;
    private IReadOnlyList<HeroCosmeticDefinition> _commanderCosmetics = [];
    private CommanderVfxAccent? _commanderVfxAccent;
    private ActiveCosmeticSetSnapshot? _commanderSet;
    private LiveBoard? _live;

    /// <summary>The active board layout's 3D coordinate space.</summary>
    internal BoardSpace Space => _state.Space;

    public event Action<HexCoord>? HexClicked;
    public event Action<HexCoord?>? HexHovered;
    public event Action<float>? HitstopRequested;
    public event Action<UnitId?>? UnitPickupChanged;
    public event Action<UnitId, HexCoord>? UnitRepositionRequested;

    /// <summary>A board whose tactical overlay draws straight onto its own Control.</summary>
    public HexBoard3DView(ArtLibrary art)
        : this(art, item => new ControlBoardCanvas(item))
    {
    }

    /// <summary>
    /// A board whose tactical overlay draws each time through the canvas <paramref name="overlayCanvasFor"/> makes
    /// for the overlay Control: its own canvas in play, which the board golden wraps to record what is drawn.
    /// </summary>
    internal HexBoard3DView(ArtLibrary art, Func<CanvasItem, IBoardCanvas> overlayCanvasFor)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(overlayCanvasFor);
        _art = art;
        _overlayCanvasFor = overlayCanvasFor;
        _state = new BoardState(_actTheme);
    }

    private LiveBoard Live => _live ?? throw new InvalidOperationException("The board's scene has not been built yet.");

    public override void _Ready()
    {
        // Stop: Godot gives the board every pointer event over it and marks each one handled, so nothing beneath the
        // board gets it and the board's input needs to consume none itself.
        MouseFilter = MouseFilterEnum.Stop;
        EnsureSceneBuilt();
        MouseExited += OnMouseExited;
    }

    public override void _ExitTree() => MouseExited -= OnMouseExited;

    /// <summary>Shows <paramref name="snapshot"/> of the battle that goes on: its units walk to where it puts them and the polarity lighting eases.</summary>
    public void BindSession(BattleSession session, BattleSnapshot snapshot)
    {
        Attach(session, snapshot);
        SetPolarityTheme(snapshot.Flow.Polarity, PolarityPresence.IsActive(snapshot));
        Live.ShowUnits(snapshot, instant: false, _commanderCosmetics, _commanderSet);
        Live.RefreshAll();
    }

    /// <summary>
    /// Shows <paramref name="snapshot"/> of a battle that has just begun: it drops what the last battle left, and puts
    /// the units and the polarity lighting where they stand at once.
    /// </summary>
    public void BindNewSession(BattleSession session, BattleSnapshot snapshot)
    {
        Attach(session, snapshot);
        Live.Reset();
        SnapPolarityTheme(snapshot.Flow.Polarity, PolarityPresence.IsActive(snapshot));
        Live.ShowUnits(snapshot, instant: true, _commanderCosmetics, _commanderSet);
        Live.RefreshAll();
    }

    /// <summary>Applies a brief, purely visual camera dolly-in, FOV kick, and micro-shake on heavy impacts.</summary>
    public void TriggerCameraPunch(float intensity) => _state.CameraMotion.Punch(intensity);

    /// <summary>Triggers a dramatic visual camera punch and subtle standee shockwave on Boss encounter arrival.</summary>
    public void TriggerBossArrivalImpact()
    {
        EnsureSceneBuilt();
        Live.PlayBossArrival();
    }

    /// <summary>Smoothly shifts the 3D directional key light warmth for Eclipse Solar vs Umbral Polarity.</summary>
    public void SetPolarityTheme(BattlePolarity polarity, bool active) => _state.Lighting.SetPolarity(polarity, active);

    /// <summary>Shifts the key light's warmth for the polarity at once, with no easing.</summary>
    public void SnapPolarityTheme(BattlePolarity polarity, bool active)
    {
        SetPolarityTheme(polarity, active);
        _live?.SnapLighting();
    }

    /// <summary>Applies act-specific sky shader, directional/rim lighting, and monolith crystal colors.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is not an act of a run.</exception>
    public void SetActTheme(int actNumber)
    {
        _actTheme = ActTheme.For(actNumber);
        _live?.ApplyActTheme(_actTheme);
    }

    public void SetInteractionState(
        CardSnapshot? selectedCard,
        bool commanderStepMode,
        Vector2? cardOriginGlobal,
        UnitId? pickedUpUnitId = null)
    {
        _state.Interaction.Select(selectedCard, commanderStepMode, cardOriginGlobal, pickedUpUnitId);
        _live?.RefreshAll();
    }

    /// <summary>Updates the 3D Hero Cosmetic trophies rendered on the player's Commander standee.</summary>
    public void SetPlayerCommanderCosmetics(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _commanderCosmetics = cosmetics;
        _commanderVfxAccent = CommanderCosmeticAccents.VfxAccentOf(_commanderCosmetics);
        _live?.ApplyCommanderCosmetics(_commanderCosmetics);
    }

    /// <summary>Updates active cosmetic set-resonance visuals on the player's Commander standee.</summary>
    public void SetPlayerCommanderSetResonance(ActiveCosmeticSetSnapshot? activeSet)
    {
        _commanderSet = activeSet;
        _live?.ApplyCommanderSetResonance(_commanderSet);
    }

    public void ProcessVisualEvents(IReadOnlyList<IDomainEvent> events)
    {
        EnsureSceneBuilt();
        Live.Play(events, _commanderVfxAccent);
    }

    /// <summary>Clears any bound battle, standees, effects, and selection from the board.</summary>
    public void Clear()
    {
        _state.SetSimulationPaused(false);
        _state.Battle.Clear();
        _state.Interaction.Select(null, false, null, null);
        _live?.Clear();
    }

    /// <summary>Freezes or resumes board combat animations and VFX while keeping hover inspection live.</summary>
    public void SetSimulationPaused(bool paused)
    {
        if (_state.SimulationPaused == paused)
        {
            return;
        }

        _state.SetSimulationPaused(paused);
        _live?.RefreshAll();
    }

    /// <summary>Updates hex highlights and predictive sightlines while dragging a hand card at <paramref name="globalPosition"/>.</summary>
    public void UpdateCardDragPointer(Vector2 globalPosition) => _live?.UpdateDragPointer(globalPosition - GlobalPosition);

    /// <summary>Returns the board hex beneath <paramref name="globalPosition"/> if inside the board, or null otherwise.</summary>
    public HexCoord? TryPickHexAtGlobalPosition(Vector2 globalPosition)
    {
        if (_live is null || !GetGlobalRect().HasPoint(globalPosition))
        {
            return null;
        }

        return _live.PickHexAt(globalPosition - GlobalPosition);
    }

    public override void _Process(double delta)
    {
        if (IsVisibleInTree())
        {
            _live?.Frame((float)delta);
        }
    }

    public override void _GuiInput(InputEvent @event) => Live.HandleInput(@event);

    private void OnMouseExited() => Live.PointerLeft();

    private void EnsureSceneBuilt()
    {
        if (_live is not null)
        {
            return;
        }

        var live = new LiveBoard(_art, this, _state, _actTheme, _overlayCanvasFor, Signals());
        _live = live;
        live.RefreshTiles();
        live.ApplyActTheme(_actTheme);
    }

    private void Attach(BattleSession session, BattleSnapshot snapshot)
    {
        EnsureSceneBuilt();
        if (!_state.Space.Matches(session.Board))
        {
            Live.SetBoard(session.Board);
        }

        _state.Battle.Bind(session, snapshot);
    }

    private BoardSignals Signals() =>
        new(
            HexClicked: hex => HexClicked?.Invoke(hex),
            HexHovered: hex => HexHovered?.Invoke(hex),
            UnitPickupChanged: unit => UnitPickupChanged?.Invoke(unit),
            UnitRepositionRequested: (unit, hex) => UnitRepositionRequested?.Invoke(unit, hex),
            HitstopRequested: seconds => HitstopRequested?.Invoke(seconds));
}
