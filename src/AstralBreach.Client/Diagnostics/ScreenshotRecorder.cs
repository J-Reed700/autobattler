using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Saves a viewport PNG at each major screen when <c>--smoke-screenshots</c> is given. Under the headless
/// display server nothing is rendered, so capturing is skipped there rather than writing blank images.
/// </summary>
public sealed class ScreenshotRecorder
{
    private const string HeadlessDisplayServer = "headless";

    // Containers lay out their children deferred, so the first drawn frame can still show the old layout.
    private const int FramesToSettle = 2;

    private readonly Node _owner;
    private readonly string? _directory;
    private int _savedCount;

    public ScreenshotRecorder(Node owner, string? requestedDirectory)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        bool canRender = DisplayServer.GetName() != HeadlessDisplayServer;
        _directory = canRender ? requestedDirectory : null;
        Status = (requestedDirectory, canRender) switch
        {
            (null, _) => "screenshots off",
            (_, false) => "screenshots requested but skipped: the headless display server renders nothing",
            _ => $"screenshots to {requestedDirectory}"
        };
    }

    /// <summary>One line describing whether and where screenshots are saved.</summary>
    public string Status { get; }

    /// <summary>Saves the current frame as <c>NN-label.png</c>; returns the path, or null when capturing is off.</summary>
    public async Task<string?> CaptureAsync(string label)
    {
        if (_directory is null)
        {
            return null;
        }

        Directory.CreateDirectory(_directory);
        for (int i = 0; i < FramesToSettle; i++)
        {
            await _owner.ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        }

        Image image = _owner.GetViewport().GetTexture().GetImage();
        _savedCount++;
        string path = Path.Combine(_directory, $"{_savedCount:00}-{label}.png");
        Error result = image.SavePng(path);
        return result == Error.Ok
            ? path
            : throw new SmokeTestFailure($"could not save screenshot '{path}': {result}");
    }
}
