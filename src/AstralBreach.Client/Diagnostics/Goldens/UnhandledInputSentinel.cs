using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// Writes into a golden every input event that no Control handled, where it arrives: the events a screen's own
/// <c>_UnhandledInput</c> would see, such as BattleScreen clearing its selection on a right press. So whether the
/// subject handled an event is recorded as surely as what it did with it.
/// </summary>
internal sealed partial class UnhandledInputSentinel : Node
{
    private GoldenRecording? _recording;

    /// <summary>Starts writing unhandled events into <paramref name="recording"/>; call it once, before input arrives.</summary>
    /// <exception cref="InvalidOperationException">It already writes into a recording.</exception>
    public void RecordInto(GoldenRecording recording)
    {
        ArgumentNullException.ThrowIfNull(recording);
        if (_recording is not null)
        {
            throw new InvalidOperationException("The sentinel already writes into a recording.");
        }

        _recording = recording;
    }

    /// <exception cref="InvalidOperationException">Input arrived before the sentinel was given a recording.</exception>
    public override void _UnhandledInput(InputEvent @event)
    {
        GoldenRecording recording = _recording
            ?? throw new InvalidOperationException("Input arrived before the sentinel was given a recording to write it into.");
        recording.Event($"unhandled input: {Describe(@event)}");
    }

    private static string Describe(InputEvent input) => input switch
    {
        InputEventMouseButton button => $"{button.ButtonIndex} {(button.Pressed ? "press" : "release")} at {VariantText.Vector(button.Position)}",
        InputEventMouseMotion motion => $"motion to {VariantText.Vector(motion.Position)}",
        _ => VariantText.Text(input.AsText()),
    };
}
