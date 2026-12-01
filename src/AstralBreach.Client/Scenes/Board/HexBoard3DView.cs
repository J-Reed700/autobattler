using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Lighting;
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
    private readonly BoardState _state = new();
    private readonly Func<CanvasItem, IBoardCanvas> _overlayCanvasFor;

    private ActTheme _actTheme = ActTheme.AstralPerimeter;
    private IReadOnlyList<HeroCosmeticDefinition> _commanderCosmetics = [];
    private LiveBoard? _live;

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

    public void BindSession(BattleSession session, BattleSnapshot snapshot, bool resetActors = false)
    {
        EnsureSceneBuilt();
        if (!session.Board.Hexes.ToHashSet().SetEquals(BattleFactory.Board.Hexes))
        {
            throw new ArgumentException("The battle's board is not the board this view is laid out for.", nameof(session));
        }

        _state.Battle.Bind(session, snapshot);
        if (resetActors)
        {
            Live.Reset();
        }

        SetPolarityTheme(snapshot.Flow.Polarity, PolarityPresence.IsActive(snapshot), instant: resetActors);

        Live.ShowUnits(snapshot, instant: resetActors, _commanderCosmetics);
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
    public void SetPolarityTheme(BattlePolarity polarity, bool active, bool instant = false)
    {
        _state.Lighting.SetPolarity(polarity, active);
        if (_live is not null && instant)
        {
            _live.SnapLighting();
        }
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
        _live?.ApplyCommanderCosmetics(_commanderCosmetics);
    }

    public void ProcessVisualEvents(IReadOnlyList<IDomainEvent> events)
    {
        EnsureSceneBuilt();
        Live.Play(events);
    }

    public override void _Process(double delta) => _live?.Frame((float)delta);

    public override void _GuiInput(InputEvent @event) => Live.HandleInput(@event);

    private void OnMouseExited() => Live.PointerLeft();

    private void EnsureSceneBuilt()
    {
        if (_live is not null)
        {
            return;
        }

        var live = new LiveBoard(_art, this, _state, _overlayCanvasFor, Signals());
        _live = live;
        live.RefreshTiles();

        // The scene is built in act 1's colors, so only another act restyles it.
        if (_actTheme != ActTheme.AstralPerimeter)
        {
            live.ApplyActTheme(_actTheme);
        }
        else
        {
            live.SnapLighting();
        }
    }

    private BoardSignals Signals() =>
        new(
            HexClicked: hex => HexClicked?.Invoke(hex),
            HexHovered: hex => HexHovered?.Invoke(hex),
            UnitPickupChanged: unit => UnitPickupChanged?.Invoke(unit),
            UnitRepositionRequested: (unit, hex) => UnitRepositionRequested?.Invoke(unit, hex),
            HitstopRequested: seconds => HitstopRequested?.Invoke(seconds));
}
