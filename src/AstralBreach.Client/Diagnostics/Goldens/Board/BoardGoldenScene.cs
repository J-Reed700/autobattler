using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The root of Diagnostics/Goldens/BoardGolden.tscn: a real <see cref="HexBoard3DView"/> driven through a seeded boss
/// battle, synthesized events and synthesized mouse input, recorded at fixed frames. See tools/client-goldens.sh.
/// </summary>
public sealed partial class BoardGoldenScene : Node
{
    // Where BattleScreen's layout puts the board in the game's 1440 x 900 window: right of the 184 px synergy panel
    // and below the 2 px accent and 56 px top bar, leaving room for the 308 px right dock and the 232 px command dock.
    private static readonly Vector2 BoardPosition = new(184.0f, 58.0f);
    private static readonly Vector2 BoardSize = new(948.0f, 610.0f);

    private GoldenSceneHost _host = null!;

    public override void _Ready()
    {
        _host = new GoldenSceneHost(this, SetUp);
    }

    public override void _Process(double delta) => _host.Advance(delta);

    private GoldenSceneRunner SetUp(GoldenRecording recording)
    {
        IContentCatalog catalog = GameContent.Load();
        var overlays = new BoardOverlays(new ArtLibrary());
        var stage = new BoardStage(AddBoard(recording, overlays), overlays, catalog, BoardBattle.Create(catalog));
        var sentinel = new UnhandledInputSentinel { Name = "UnhandledInput" };
        sentinel.RecordInto(recording);
        AddChild(sentinel);
        var guard = new ShaderParameterGuard(this, new BoardCapture(this, overlays).Capture);
        return new GoldenSceneRunner(recording, new BoardScenario(stage).Play().Concat(guard.MetAVector3()), guard.Capture);
    }

    private HexBoard3DView AddBoard(GoldenRecording recording, BoardOverlays overlays)
    {
        // Built the way BattleScreen builds it, and listened to through the same public events.
        HexBoard3DView board = overlays.Build("Board");
        board.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        board.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        var events = new GoldenEvents(recording);
        board.HexClicked += events.Of<HexCoord>(nameof(HexBoard3DView.HexClicked));
        board.HexHovered += events.Of<HexCoord?>(nameof(HexBoard3DView.HexHovered));
        board.HitstopRequested += events.Of<float>(nameof(HexBoard3DView.HitstopRequested));
        board.UnitPickupChanged += events.Of<UnitId?>(nameof(HexBoard3DView.UnitPickupChanged));
        board.UnitRepositionRequested += events.Of<UnitId, HexCoord>(nameof(HexBoard3DView.UnitRepositionRequested));
        AddChild(board);
        board.Position = BoardPosition;
        board.Size = BoardSize;
        return board;
    }
}
