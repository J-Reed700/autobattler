using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The choices of one forge list, each a panel with its SELECT button, kept so that a pick can restyle them in place:
/// the picked one framed in brass and reading selected, the others plain.
/// </summary>
/// <typeparam name="TKey">What a choice picks: a run card id, an enchantment, a tribute or a sacrifice.</typeparam>
internal sealed class ForgePicks<TKey>
    where TKey : notnull
{
    private readonly List<(TKey Key, PanelContainer Panel, Button Select)> _choices = [];

    public void Add(TKey key, PanelContainer panel, Button select)
    {
        ArgumentNullException.ThrowIfNull(panel);
        ArgumentNullException.ThrowIfNull(select);
        _choices.Add((key, panel, select));
    }

    /// <summary>Forgets every choice, as the list's nodes are cleared.</summary>
    public void Clear() => _choices.Clear();

    /// <summary>Restyles every choice, the one whose key <paramref name="isPicked"/> says is picked framed as selected.</summary>
    public void Show(Func<TKey, bool> isPicked)
    {
        ArgumentNullException.ThrowIfNull(isPicked);
        foreach ((TKey key, PanelContainer panel, Button select) in _choices)
        {
            bool selected = isPicked(key);
            panel.AddThemeStyleboxOverride(
                "panel",
                AstralUiKit.MakeAccentCardStyle(
                    AstralPalette.AccentBrass,
                    selected,
                    selected ? AstralPalette.SurfaceHover : AstralPalette.SurfaceElevated,
                    3));
            select.Text = ForgeSelectionText.Pick(selected);
            select.AddThemeColorOverride("font_color", selected ? AstralPalette.AccentBrass : AstralPalette.TextPrimary);
        }
    }
}
