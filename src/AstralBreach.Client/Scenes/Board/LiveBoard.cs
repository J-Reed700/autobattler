using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Lighting;
using AstralBreach.Client.Scenes.Board.Overlay;
using AstralBreach.Client.Scenes.Board.Pointer;
using AstralBreach.Client.Scenes.Board.Scene;
using AstralBreach.Client.Scenes.Board.Standees;
using AstralBreach.Client.Scenes.Board.Vfx;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// The board once its scene is built: it shows the units, effects and overlay on the scene, plays each frame and takes
/// the player's input, all on the state the board kept before the scene existed.
/// </summary>
internal sealed class LiveBoard
{
    private readonly BoardState _state;
    private readonly BoardScene _scene;
    private readonly BoardClock _clock = new();
    private readonly RemovedUnits _removed = new();
    private readonly StandeeRoster _roster;
    private readonly ShownUnits _units;
    private readonly LiveVfx _vfx = new();
    private readonly BoardCueStage _stage;
    private readonly BoardEventEffects _effects;
    private readonly BoardRefresh _refresh;
    private readonly BoardInput _input;

    /// <summary>Builds the scene under <paramref name="board"/>, then its overlay on top.</summary>
    /// <param name="art">The art the board draws.</param>
    /// <param name="board">The Control the scene and overlay are built under, which takes the player's input.</param>
    /// <param name="state">What the board kept before the scene existed, which the scene shows and changes.</param>
    /// <param name="theme">The act whose look the scene is built in.</param>
    /// <param name="overlayCanvasFor">Makes the canvas the overlay draws through each time, for the overlay Control.</param>
    /// <param name="signals">Where the board tells the battle screen what the player did.</param>
    public LiveBoard(
        ArtLibrary art,
        Control board,
        BoardState state,
        ActTheme theme,
        Func<CanvasItem, IBoardCanvas> overlayCanvasFor,
        BoardSignals signals)
    {
        _state = state;
        _scene = BoardSceneBuilder.Build(board, theme, state.Space);
        _roster = new StandeeRoster(art, _scene.StandeeLayer, _removed, () => state.Space);
        _units = new ShownUnits(_roster, _removed, () => state.Space);
        _stage = StageFor(signals.HitstopRequested);
        _effects = new BoardEventEffects(_stage);

        var projection = new BoardProjection(board, _scene.Viewport, _scene.Camera.Node, () => state.Space);
        BoardOverlay overlay = BoardOverlay.AddTo(board, PainterFor(board, projection), overlayCanvasFor);
        _refresh = new BoardRefresh(_roster, _scene.Slabs, overlay, state.Interaction, state.Battle, () => state.Space);
        _input = new BoardInput(state.Interaction, state.Battle, projection, _refresh, signals);
    }

    /// <summary>Rebuilds the 3D hex slabs, reframes backdrop/monoliths, and adjusts the camera for different board layouts (7x6, 9x7, 11x8).</summary>
    public void SetBoard(BattleBoardSnapshot board)
    {
        _state.SetBoard(board);
        _scene.Slabs.Rebuild(_state.Space);
        _scene.Backdrop.Sky.Reframe(_state.Space);
        _scene.Backdrop.Monoliths.Reframe(_state.Space);
        _scene.Camera.Show(_state.CameraMotion.PoseAt(_clock.Elapsed));
    }

    /// <summary>Drops every effect, every unit just removed and the camera's motion, as a battle starting afresh does.</summary>
    public void Reset()
    {
        _vfx.Clear();
        _removed.Forget();
        _state.CameraMotion.Settle();
    }

    /// <summary>Clears every standee, effect, bound snapshot, and selection from the board.</summary>
    public void Clear()
    {
        Reset();
        _roster.Clear();
        _state.Battle.Clear();
        _state.Interaction.Select(null, false, null, null);
        _refresh.All();
    }

    public void ShowUnits(
        BattleSnapshot snapshot,
        bool instant,
        IReadOnlyList<HeroCosmeticDefinition> commanderCosmetics,
        ActiveCosmeticSetSnapshot? commanderSet) =>
        _roster.Sync(snapshot, instant, commanderCosmetics, commanderSet);

    public void ApplyCommanderCosmetics(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        _roster.ApplyCommanderCosmetics(cosmetics);
        if (_state.Battle.Snapshot is not null)
        {
            _refresh.Tiles();
        }
    }

    public void ApplyCommanderSetResonance(ActiveCosmeticSetSnapshot? activeSet) =>
        _roster.ApplyCommanderSetResonance(activeSet);

    /// <summary>Plays the effects of <paramref name="events"/>, then forgets the units their snapshot removed.</summary>
    public void Play(IReadOnlyList<IDomainEvent> events, CommanderVfxAccent? commanderAccent)
    {
        _effects.Play(events, _units, _state.Battle.Snapshot, commanderAccent);
        _removed.Forget();
    }

    public void PlayBossArrival()
    {
        var cues = new List<IBoardCue>();
        BossArrivalEffect.Show(_units, cues);
        _stage.Play(cues);
    }

    public void ApplyActTheme(ActTheme theme) => ActThemeStyler.Apply(theme, _scene.Backdrop, _state.Lighting);

    /// <summary>Shows the polarity lighting at its target at once, with no easing.</summary>
    public void SnapLighting()
    {
        _state.Lighting.SnapToTarget();
        _scene.Backdrop.Lights.Show(_state.Lighting);
    }

    public void RefreshTiles() => _refresh.Tiles();

    public void RefreshAll() => _refresh.All();

    /// <summary>
    /// Plays a frame of <paramref name="dt"/> seconds: the camera's motion, the lighting's easing, the monoliths, every
    /// effect, and the overlay while a battle is bound.
    /// </summary>
    public void Frame(float dt)
    {
        if (!_state.SimulationPaused)
        {
            _clock.Advance(dt);
            _state.CameraMotion.Decay(dt);
            _scene.Camera.Show(_state.CameraMotion.PoseAt(_clock.Elapsed));
            _state.Lighting.EaseTowardTarget(dt);
            _scene.Backdrop.Lights.Show(_state.Lighting);
            _scene.Backdrop.Monoliths.Bob(_clock.Elapsed);
            _vfx.Advance(dt);
        }

        if (_state.Battle.Snapshot is not null)
        {
            _refresh.Overlay();
        }
    }

    public void HandleInput(InputEvent @event) => _input.Handle(@event);

    public void PointerLeft() => _input.PointerLeft();

    /// <summary>Updates the hovered hex and aiming overlay from a card drag whose pointer is at <paramref name="localPosition"/>.</summary>
    public void UpdateDragPointer(Vector2 localPosition) => _input.UpdateDragPointer(localPosition);

    /// <summary>Picks the board hex under <paramref name="localPosition"/>, or null if off-board.</summary>
    public HexCoord? PickHexAt(Vector2 localPosition) => _input.PickHexAt(localPosition);

    private BoardCueStage StageFor(Action<float> requestHitstop) =>
        new(
            new ShaderVfxSpawner(_scene.VfxLayer, new VfxShaders(), _scene.Camera, _vfx.Strikes),
            new PrimitiveVfxSpawner(_scene.VfxLayer, _vfx),
            new StandeeAnimator(_roster),
            _state.CameraMotion,
            _state.Lighting,
            requestHitstop);

    private OverlayPainter PainterFor(Control board, BoardProjection projection) =>
        new(_state.Battle, () => _state.Space, projection, _clock, [
            new BreachBadgeLayer(_roster),
            new EnemyIntentLayer(_units, _state.Interaction),
            new DeploymentPreviewLayer(_state.Interaction, _state.Battle),
            new UnitTelemetryLayer(_roster),
            new HoveredCueLayer(_state.Interaction, _state.Battle),
            new FloatingTextLayer(_vfx.Texts),
            new TargetingArcLayer(board, _state.Interaction, _state.Battle),
            new UnitHoverCardLayer(board, _state.Interaction),
            new TacticalFreezeLayer(board, _state)
        ]);
}
