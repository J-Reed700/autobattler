using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The battle golden's hands on the screen: real input events pushed through the viewport at the controls the screen
/// shows, each press and its release a frame apart with the state hashed between, and a full checkpoint after.
/// </summary>
internal sealed class BattleInput
{
    private readonly BattleScreen _screen;
    private BoardPointer? _pointer;

    public BattleInput(BattleScreen screen)
    {
        _screen = screen;
    }

    /// <summary>The pointer: it aims at the screen's board, and presses anywhere else in the window too.</summary>
    public BoardPointer Pointer => _pointer ??= new BoardPointer(Find<HexBoard3DView>(_screen, "the board", _ => true));

    /// <summary>The shown control of type <typeparamref name="T"/> under <paramref name="root"/> that matches, first in tree order.</summary>
    /// <exception cref="InvalidOperationException">No shown control matches.</exception>
    public static T Find<T>(Node root, string what, Func<T, bool> match)
        where T : Control =>
        Shown(root).OfType<T>().FirstOrDefault(match)
        ?? throw new InvalidOperationException($"The battle screen shows no {what}.");

    /// <summary>The hand's card widget for the first card of <paramref name="cardId"/>.</summary>
    public CardWidget Card(string cardId)
    {
        CardWidget[] hand = [.. Shown(_screen).OfType<CardWidget>()];
        return hand.FirstOrDefault(widget => widget.Card?.DefId.Value == cardId)
            ?? throw new InvalidOperationException(
                $"The hand shows no {cardId}, only {string.Join(", ", hand.Select(widget => widget.Card?.DefId.Value))}.");
    }

    /// <summary>The hand's card widget for <paramref name="card"/> itself.</summary>
    public CardWidget Card(CardSnapshot card) =>
        Find<CardWidget>(_screen, $"hand card {card.DefId.Value}", widget => widget.Card?.InstanceId == card.InstanceId);

    /// <summary>The panel nearest round the first shown label whose text <paramref name="match"/> accepts.</summary>
    public PanelContainer PanelHolding(string what, Func<string, bool> match)
    {
        Label label = Find<Label>(_screen, what, candidate => match(candidate.Text));
        for (Node? node = label.GetParent(); node is not null; node = node.GetParent())
        {
            if (node is PanelContainer panel)
            {
                return panel;
            }
        }

        throw new InvalidOperationException($"No panel holds {what}.");
    }

    /// <summary>The shown button labelled <paramref name="text"/>.</summary>
    public Button Button(string text) => Find<Button>(_screen, $"button {text}", button => button.Text == text);

    /// <summary>The shown button whose label starts with <paramref name="prefix"/>, for labels that carry a count.</summary>
    public Button ButtonStarting(string prefix) =>
        Find<Button>(_screen, $"button {prefix}...", button => button.Text.StartsWith(prefix, StringComparison.Ordinal));

    public IEnumerable<GoldenCue> Hover(Control control, string label)
    {
        MoveOnto(control);
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>Hovers <paramref name="control"/> itself rather than a child of it, so a pointer passed up from it reaches its panel.</summary>
    public IEnumerable<GoldenCue> HoverItself(Control control, string label)
    {
        Vector2 point = GuiPick.PointOnItself(_screen.GetParent<Control>(), control);
        Pointer.MoveTo(point);
        Control? hovered = _screen.GetViewport().GuiGetHoveredControl();
        if (hovered != control)
        {
            throw new InvalidOperationException($"The pointer at {point} is over {hovered?.GetPath()}, not {control.GetPath()} itself.");
        }

        yield return GoldenCue.Checkpoint(label);
    }

    public IEnumerable<GoldenCue> Click(Control control, string label)
    {
        Vector2 point = MoveOnto(control);
        Pointer.Press(point, MouseButton.Left);
        yield return GoldenCue.Wait(1);
        Pointer.Release(point, MouseButton.Left);
        yield return GoldenCue.Checkpoint(label);
    }

    public IEnumerable<GoldenCue> ClickAt(Vector2 position, MouseButton button, string label)
    {
        Pointer.MoveTo(position);
        Pointer.Press(position, button);
        yield return GoldenCue.Wait(1);
        Pointer.Release(position, button);
        yield return GoldenCue.Checkpoint(label);
    }

    public IEnumerable<GoldenCue> HoverHex(HexCoord hex, string label)
    {
        Aim(hex);
        Pointer.Hover(hex);
        yield return GoldenCue.Checkpoint(label);
    }

    public IEnumerable<GoldenCue> ClickHex(HexCoord hex, string label)
    {
        Aim(hex);
        Pointer.PressHex(hex);
        yield return GoldenCue.Wait(1);
        Pointer.ReleaseOver(hex);
        yield return GoldenCue.Checkpoint(label);
    }

    public IEnumerable<GoldenCue> Key(Key key, string label)
    {
        PushKey(key, pressed: true);
        yield return GoldenCue.Wait(1);
        PushKey(key, pressed: false);
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>Every node under <paramref name="root"/>, in tree order, that is shown and not on its way out.</summary>
    public static IEnumerable<Node> Shown(Node root)
    {
        foreach (Node child in root.GetChildren())
        {
            if (child.IsQueuedForDeletion() || child is CanvasItem { Visible: false })
            {
                continue;
            }

            yield return child;
            foreach (Node below in Shown(child))
            {
                yield return below;
            }
        }
    }

    // Checks that a press over the hex reaches the board, not something drawn over it.
    private void Aim(HexCoord hex)
    {
        HexBoard3DView board = Find<HexBoard3DView>(_screen, "the board", _ => true);
        Vector2 point = Pointer.Over(hex);
        Control? hit = GuiPick.At(_screen.GetParent<Control>(), point);
        if (!GuiPick.Reaches(hit, board))
        {
            throw new InvalidOperationException($"A press over {hex} at {point} lands on {hit?.GetPath()}, not the board.");
        }
    }

    // Moves the pointer to a point where a press reaches the control, and checks that Godot agrees it is over it.
    private Vector2 MoveOnto(Control control)
    {
        Vector2 point = GuiPick.PointOn(_screen.GetParent<Control>(), control);
        Pointer.MoveTo(point);
        Control? hovered = _screen.GetViewport().GuiGetHoveredControl();
        if (!GuiPick.Reaches(hovered, control))
        {
            throw new InvalidOperationException($"The pointer at {point} is over {hovered?.GetPath()}, not {control.GetPath()}.");
        }

        return point;
    }

    private void PushKey(Key key, bool pressed) =>
        _screen.GetViewport().PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = pressed });
}
