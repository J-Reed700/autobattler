using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The boards of the golden scene and what their tactical overlays last drew. Each board it builds draws its overlay
/// through a recorder wrapped round the overlay's own canvas, so the engine's own redraws are what is recorded, and a
/// capture writes the calls of each board's latest draw.
/// </summary>
internal sealed class BoardOverlays
{
    private readonly ArtLibrary _art;
    private readonly Dictionary<HexBoard3DView, RecordedOverlay> _overlays = [];

    public BoardOverlays(ArtLibrary art)
    {
        _art = art;
    }

    /// <summary>A board named <paramref name="name"/>, built as BattleScreen builds one but with its overlay recorded.</summary>
    public HexBoard3DView Build(string name)
    {
        var overlay = new RecordedOverlay();
        var board = new HexBoard3DView(_art, overlay.StartDraw) { Name = name };
        _overlays.Add(board, overlay);
        return board;
    }

    /// <summary>The draw calls of <paramref name="board"/>'s latest overlay draw.</summary>
    /// <exception cref="KeyNotFoundException">The board was not built here, so its draws were not recorded.</exception>
    public GoldenBlock LastDraw(HexBoard3DView board)
    {
        string key = $"overlay draw calls of {board.Name}";
        return _overlays[board].LastDraw is { } calls
            ? new GoldenBlock(key, $"{key}: {calls.Count}{string.Concat(calls.Select(call => "\n  " + call))}")
            : new GoldenBlock(key, $"{key}: never drawn");
    }

    // One board's overlay: each draw starts a new recording, and the latest is kept.
    private sealed class RecordedOverlay
    {
        private RecordingBoardCanvas? _latest;

        public IReadOnlyList<string>? LastDraw => _latest?.Calls;

        // A draw of the overlay starts: the canvas it draws through, which records onto the Control's own canvas.
        public RecordingBoardCanvas StartDraw(CanvasItem item)
        {
            _latest = new RecordingBoardCanvas(new ControlBoardCanvas(item));
            return _latest;
        }
    }
}
