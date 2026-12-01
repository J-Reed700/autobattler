using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>The log golden's cast: the log in its dock, the pointer over it, and the content its battles use.</summary>
internal sealed class CombatLogStage
{
    private const string Title = "COMBAT LOG";

    // Left of the dock, over the board's place, where no control lies under the pointer.
    private static readonly Vector2 AwayOffset = new(-60.0f, 20.0f);

    private readonly Control _dock;

    public CombatLogStage(CombatLogPanel log, Control dock, WidgetPointer pointer, IContentCatalog catalog)
    {
        Log = log;
        _dock = dock;
        Pointer = pointer;
        Catalog = catalog;
    }

    public CombatLogPanel Log { get; }

    public WidgetPointer Pointer { get; }

    public IContentCatalog Catalog { get; }

    /// <summary>A viewport point left of the dock, over no control, where the pointer has left the log.</summary>
    public Vector2 Away => _dock.GlobalPosition + AwayOffset;

    /// <summary>The log's text, as its lines show it.</summary>
    public RichTextLabel Text => Log.FindChildren("*", nameof(RichTextLabel), recursive: true, owned: false)
        .OfType<RichTextLabel>()
        .Single();

    /// <summary>The viewport point over the centre of the log's title.</summary>
    public Vector2 CentreOfTitle => Log.FindChildren("*", nameof(Label), recursive: true, owned: false)
        .OfType<Label>()
        .Single(label => label.Text == Title)
        .GetGlobalRect()
        .GetCenter();

    /// <summary>The viewport point over the centre of the log's filter button reading <paramref name="text"/>.</summary>
    public Vector2 CentreOfButton(string text) => Log.FindChildren("*", nameof(Button), recursive: true, owned: false)
        .OfType<Button>()
        .Single(button => button.Text == text)
        .GetGlobalRect()
        .GetCenter();
}
