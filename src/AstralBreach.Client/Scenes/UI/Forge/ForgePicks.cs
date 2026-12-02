using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The choices of one forge list, each a panel with its SELECT button, kept so that a pick can restyle them in place:
/// the picked one framed in brass and reading selected, the others plain.
/// </summary>
/// <typeparam name="TKey">What a choice picks: a run card id, or an enchantment.</typeparam>
internal sealed class ForgePicks<TKey>
    where TKey : struct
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

    /// <summary>Restyles every choice for <paramref name="picked"/>, the choice picked if any is.</summary>
    public void Show(TKey? picked)
    {
        foreach ((TKey key, PanelContainer panel, Button select) in _choices)
        {
            bool selected = picked is TKey value && EqualityComparer<TKey>.Default.Equals(value, key);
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
