using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Title;

/// <summary>
/// The keyboard's steps the title golden needs beyond <see cref="Rooms.PointerSteps.Key"/>'s press and release, each
/// ending in a labelled full checkpoint: text typed into the field that has focus, and a key held down across other
/// steps. Each key goes through the viewport's own input path, as from a real keyboard, so a field never sees its text
/// set behind its back.
/// </summary>
internal sealed class KeyboardSteps
{
    private readonly Viewport _viewport;
    private readonly HashSet<Key> _held = [];

    public KeyboardSteps(Viewport viewport)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        _viewport = viewport;
    }

    /// <summary>
    /// Erases <paramref name="field"/>'s text with Backspace from the caret at its end, then types
    /// <paramref name="typed"/> a key at a time: each key's press carries the character it types, and its release
    /// follows a hashed frame later.
    /// </summary>
    /// <exception cref="InvalidOperationException">The field doesn't have focus, or its caret isn't at the end of its text.</exception>
    /// <exception cref="ArgumentException">The text holds a character other than an ASCII letter, a digit or a space.</exception>
    public IEnumerable<GoldenCue> Retype(LineEdit field, string typed, string label)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(typed);
        if (!field.HasFocus() || field.CaretColumn != field.Text.Length)
        {
            throw new InvalidOperationException($"{field.GetPath()} must have focus, its caret at the end of its text, to be retyped.");
        }

        IEnumerable<GoldenCue> erasing = Enumerable.Range(0, field.Text.Length).SelectMany(_ => Stroke(Key.Backspace, character: 0));
        IEnumerable<GoldenCue> typing = typed.Select(character => (Key: KeyOf(character), Character: character))
            .ToList()
            .SelectMany(stroke => Stroke(stroke.Key, stroke.Character));
        return erasing.Concat(typing).Append(GoldenCue.Checkpoint(label));
    }

    /// <summary>A press of <paramref name="key"/> that stays held, with no release until <see cref="Release"/>.</summary>
    /// <exception cref="InvalidOperationException">The key is held already.</exception>
    public IEnumerable<GoldenCue> Hold(Key key, string label)
    {
        if (!_held.Add(key))
        {
            throw new InvalidOperationException($"{key} is held already.");
        }

        Push(new InputEventKey { Keycode = key, Pressed = true });
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>The repeat a keyboard sends while <paramref name="key"/> stays held: a press marked as an echo.</summary>
    /// <exception cref="InvalidOperationException">The key isn't held.</exception>
    public IEnumerable<GoldenCue> Repeat(Key key, string label)
    {
        RequireHeld(key);
        Push(new InputEventKey { Keycode = key, Pressed = true, Echo = true });
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>The release of the held <paramref name="key"/>.</summary>
    /// <exception cref="InvalidOperationException">The key isn't held.</exception>
    public IEnumerable<GoldenCue> Release(Key key, string label)
    {
        RequireHeld(key);
        _held.Remove(key);
        Push(new InputEventKey { Keycode = key, Pressed = false });
        yield return GoldenCue.Checkpoint(label);
    }

    private void RequireHeld(Key key)
    {
        if (!_held.Contains(key))
        {
            throw new InvalidOperationException($"{key} isn't held.");
        }
    }

    private IEnumerable<GoldenCue> Stroke(Key key, long character)
    {
        Push(new InputEventKey { Keycode = key, Unicode = character, Pressed = true });
        yield return GoldenCue.Wait(1);
        Push(new InputEventKey { Keycode = key, Unicode = character, Pressed = false });
    }

    // Godot's key codes for these characters are their upper-case ASCII codes.
    private static Key KeyOf(char character) => character is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9') or ' '
        ? (Key)char.ToUpperInvariant(character)
        : throw new ArgumentException($"The golden keyboard types ASCII letters, digits and spaces, not '{character}'.", nameof(character));

    // In viewport coordinates, as the pointer's events are.
    private void Push(InputEvent input) => _viewport.PushInput(input, inLocalCoords: true);
}
