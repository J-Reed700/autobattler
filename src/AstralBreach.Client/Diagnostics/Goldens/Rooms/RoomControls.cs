using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// Finds the controls a room golden points at the way a player does, by what they show: a button or a label by its
/// text, a scroll area by its place among the visible ones. Only what the player can see counts, so a control on a
/// hidden tab page is never found.
/// </summary>
internal static class RoomControls
{
    /// <summary>The visible buttons under <paramref name="root"/> labelled with one of <paramref name="labels"/>, in tree order.</summary>
    public static IReadOnlyList<Button> Buttons(Node root, params string[] labels) =>
        [.. Visible<Button>(root).Where(button => labels.Contains(button.Text))];

    /// <summary>Every visible button under <paramref name="root"/>, whatever it reads, in tree order.</summary>
    public static IReadOnlyList<Button> AllButtons(Node root) => [.. Visible<Button>(root)];

    /// <summary>The <paramref name="index"/>th visible button under <paramref name="root"/> labelled <paramref name="label"/>.</summary>
    /// <exception cref="InvalidOperationException">Fewer such buttons show.</exception>
    public static Button Button(Node root, string label, int index)
    {
        IReadOnlyList<Button> buttons = Buttons(root, label);
        return index < buttons.Count
            ? buttons[index]
            : throw new InvalidOperationException($"Only {buttons.Count} visible buttons read '{label}', not {index + 1}.");
    }

    /// <summary>
    /// The <paramref name="index"/>th visible button under <paramref name="root"/> whose label starts with
    /// <paramref name="prefix"/>, for a button whose label ends in a count, such as a tab's "DECK (12)".
    /// </summary>
    /// <exception cref="InvalidOperationException">Fewer such buttons show.</exception>
    public static Button ButtonStarting(Node root, string prefix, int index)
    {
        IReadOnlyList<Button> buttons = [.. Visible<Button>(root).Where(button => button.Text.StartsWith(prefix, StringComparison.Ordinal))];
        return index < buttons.Count
            ? buttons[index]
            : throw new InvalidOperationException($"Only {buttons.Count} visible buttons start with '{prefix}', not {index + 1}.");
    }

    /// <summary>The first visible label under <paramref name="root"/> reading <paramref name="text"/>, in tree order.</summary>
    /// <exception cref="InvalidOperationException">No such label shows.</exception>
    public static Label Label(Node root, string text) =>
        Visible<Label>(root).FirstOrDefault(label => label.Text == text)
        ?? throw new InvalidOperationException($"No visible label reads '{text}'.");

    /// <summary>The <paramref name="index"/>th visible scroll area under <paramref name="root"/>, in tree order.</summary>
    /// <exception cref="InvalidOperationException">Fewer scroll areas show.</exception>
    public static ScrollContainer Scroll(Node root, int index)
    {
        IReadOnlyList<ScrollContainer> scrolls = [.. Visible<ScrollContainer>(root)];
        return index < scrolls.Count
            ? scrolls[index]
            : throw new InvalidOperationException($"Only {scrolls.Count} scroll areas show, not {index + 1}.");
    }

    private static IEnumerable<T> Visible<T>(Node root)
        where T : CanvasItem =>
        Descendants(root).OfType<T>().Where(item => item.IsVisibleInTree());

    private static IEnumerable<Node> Descendants(Node root) =>
        root.GetChildren().SelectMany(child => Descendants(child).Prepend(child));
}
