using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.StarChart;

/// <summary>
/// Finds what the act map golden points at the way a player does, by what it shows: a node's medallion by the node it
/// stands for, a legend pill by its label, an ink swatch by its place, the toast's dismiss button beside its text, and
/// spots of the chart's folio, measured on the sketch layer that covers it. Only what the player can see counts.
/// </summary>
internal sealed class ChartControls
{
    private const string SwatchTip = "Select cartographer ink color";

    // The folio's top margin, above the highest medallion and the toast, where a pointer or a sketch lands on no control.
    private const float MarginDepth = 24f;

    private readonly ActMapScreen _screen;

    public ChartControls(ActMapScreen screen)
    {
        ArgumentNullException.ThrowIfNull(screen);
        _screen = screen;
    }

    /// <summary>The medallion of <paramref name="node"/> on the chart as it now shows.</summary>
    /// <exception cref="InvalidOperationException">No medallion, or more than one, shows the node.</exception>
    public Control Medallion(MapNodeId node) =>
        Single(Visible<StarChartNodeWidget>(_screen).Where(widget => widget.NodeId == node), $"the medallion of {node}");

    /// <summary>The legend's pill labelled <paramref name="label"/>.</summary>
    /// <exception cref="InvalidOperationException">No pill, or more than one, reads the label.</exception>
    public Control Pill(string label) =>
        Single(
            Visible<PanelContainer>(Legend()).Where(pill => Visible<Label>(pill).Any(text => text.Text == label)),
            $"the legend pill '{label}'");

    /// <summary>The <paramref name="index"/>th of the legend's ink swatches.</summary>
    public Control Swatch(int index) => RoomControls.AllButtons(Legend()).Where(button => button.TooltipText == SwatchTip).ElementAt(index);

    /// <summary>The legend's sketch pen switch.</summary>
    public Control SketchPen() => RoomControls.Button(Legend(), "✎ SKETCH", 0);

    /// <summary>The legend's undo, which takes back the last stroke.</summary>
    public Control UndoStroke() => RoomControls.Button(Legend(), "↶", 0);

    /// <summary>The legend's ✕, which wipes every stroke.</summary>
    public Control ClearStrokes() => RoomControls.Button(Legend(), "✕", 0);

    /// <summary>The header's mode pill, whichever mode it reads.</summary>
    public Control ModePill() => RoomControls.ButtonStarting(_screen, "MODE: ", 0);

    /// <summary>The header's deck button, whatever count it reads.</summary>
    public Control DeckButton() => RoomControls.ButtonStarting(_screen, "DECK (", 0);

    /// <summary>The header's menu button.</summary>
    public Control MenuButton() => RoomControls.Button(_screen, "MENU", 0);

    /// <summary>The ✕ that dismisses the toast: the one in a row with text, where the legend's sits among buttons.</summary>
    /// <exception cref="InvalidOperationException">No toast shows.</exception>
    public Control ToastDismiss() =>
        Single(RoomControls.Buttons(_screen, "✕").Where(button => button.GetParent().GetChildren().OfType<Label>().Any()), "the toast's ✕");

    /// <summary>
    /// The point <paramref name="across"/> the folio's top margin, a share of its width, in the window's points: a spot
    /// no medallion covers.
    /// </summary>
    /// <exception cref="InvalidOperationException">A medallion covers the spot.</exception>
    public Vector2 Margin(float across)
    {
        Control sketch = Single(Visible<StarChartSketchCanvas>(_screen), "the sketch layer");
        Rect2 folio = StarChartLayoutSolver.GetFolioRect(sketch.Size);
        Vector2 point = sketch.GetGlobalRect().Position + new Vector2(folio.Position.X + folio.Size.X * across, folio.Position.Y + MarginDepth);
        if (Visible<StarChartNodeWidget>(_screen).FirstOrDefault(widget => widget.GetGlobalRect().HasPoint(point)) is { } covering)
        {
            throw new InvalidOperationException($"The medallion of {covering.NodeId} covers the folio's margin at {point}.");
        }

        return point;
    }

    /// <summary>
    /// A stroke along the folio's top margin from <paramref name="from"/> to <paramref name="to"/> of its width, in
    /// <paramref name="moves"/> moves.
    /// </summary>
    public IReadOnlyList<Vector2> MarginStroke(float from, float to, int moves) =>
        [.. Enumerable.Range(0, moves + 1).Select(step => Margin(from + (to - from) * step / moves))];

    private StarChartLegendBar Legend() => Single(Visible<StarChartLegendBar>(_screen), "the legend");

    private static T Single<T>(IEnumerable<T> found, string what)
    {
        List<T> all = [.. found];
        return all.Count == 1 ? all[0] : throw new InvalidOperationException($"{all.Count} controls show as {what}, not one.");
    }

    private static IEnumerable<T> Visible<T>(Node root)
        where T : CanvasItem =>
        Descendants(root).OfType<T>().Where(item => item.IsVisibleInTree());

    private static IEnumerable<Node> Descendants(Node root) =>
        root.GetChildren().SelectMany(child => Descendants(child).Prepend(child));
}
