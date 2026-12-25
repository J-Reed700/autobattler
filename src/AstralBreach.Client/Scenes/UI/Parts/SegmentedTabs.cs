using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// A tab strip whose selected tab shows its page and hides the others. A screen adds each tab's button as it builds
/// the strip and each tab's page as it builds the workspace, then selects the tab to open on.
/// </summary>
public sealed class SegmentedTabs<TTab>
    where TTab : struct, Enum
{
    private readonly Dictionary<TTab, Button> _buttons = [];
    private readonly Dictionary<TTab, Control> _pages = [];

    /// <summary>Makes <paramref name="button"/> the button that selects <paramref name="tab"/>.</summary>
    public void AddButton(TTab tab, Button button)
    {
        RegisterButton(tab, button);
        button.Pressed += () => Select(tab);
    }

    /// <summary>Tracks <paramref name="button"/> for active styling without attaching a press handler, for strips driven by an external callback.</summary>
    public void RegisterButton(TTab tab, Button button)
    {
        ArgumentNullException.ThrowIfNull(button);
        _buttons.Add(tab, button);
    }

    /// <summary>Makes <paramref name="page"/> the page <paramref name="tab"/> shows.</summary>
    public void AddPage(TTab tab, Control page)
    {
        ArgumentNullException.ThrowIfNull(page);
        _pages.Add(tab, page);
    }

    /// <summary>Shows <paramref name="tab"/>'s page and marks its button selected, hiding and unmarking the rest.</summary>
    public void Select(TTab tab)
    {
        foreach ((TTab pageTab, Control page) in _pages)
        {
            page.Visible = EqualityComparer<TTab>.Default.Equals(pageTab, tab);
        }

        foreach ((TTab buttonTab, Button button) in _buttons)
        {
            AstralUiKit.ApplySegmentedState(button, EqualityComparer<TTab>.Default.Equals(buttonTab, tab), AstralPalette.AccentBrass);
        }
    }
}
