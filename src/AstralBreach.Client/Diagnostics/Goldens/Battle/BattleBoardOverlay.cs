using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The battle screen's board, built as BattleScreen builds it but with its tactical overlay drawn through a recorder
/// round the overlay's own canvas, so the engine's own redraws are what is recorded; a capture writes the calls of the
/// latest draw.
/// </summary>
internal sealed class BattleBoardOverlay
{
    private const string Key = "overlay draw calls of the battle board";

    private readonly ArtLibrary _art;
    private RecordingBoardCanvas? _latest;

    public BattleBoardOverlay(ArtLibrary art)
    {
        _art = art;
    }

    public HexBoard3DView NewBoard() => new(_art, StartDraw);

    public GoldenBlock LastDraw() => _latest is { } calls
        ? new GoldenBlock(Key, $"{Key}: {calls.Calls.Count}{string.Concat(calls.Calls.Select(call => "\n  " + call))}")
        : new GoldenBlock(Key, $"{Key}: never drawn");

    // A draw of the overlay starts: the canvas it draws through, which records onto the Control's own canvas.
    private RecordingBoardCanvas StartDraw(CanvasItem item)
    {
        _latest = new RecordingBoardCanvas(new ControlBoardCanvas(item));
        return _latest;
    }
}
