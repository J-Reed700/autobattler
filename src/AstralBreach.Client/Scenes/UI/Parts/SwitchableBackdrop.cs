using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// A full-screen backdrop that changes with the act. It falls back to <c>fallbackKey</c> when the act names art that
/// isn't loaded, and rebuilds the layer only when the art it shows changes.
/// </summary>
public sealed class SwitchableBackdrop
{
    private readonly ArtLibrary _art;
    private readonly string _fallbackKey;
    private readonly float _scrimAlpha;
    private string? _currentKey;

    /// <summary>A backdrop that shows <paramref name="fallbackKey"/> for missing art, under a scrim of <paramref name="scrimAlpha"/>.</summary>
    public SwitchableBackdrop(ArtLibrary art, string fallbackKey, float scrimAlpha)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(fallbackKey);
        _fallbackKey = fallbackKey;
        _scrimAlpha = scrimAlpha;
        Host = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        Host.SetAnchorsPreset(Control.LayoutPreset.FullRect);
    }

    /// <summary>The node the screen adds behind its content; the backdrop layer lives inside it.</summary>
    public Control Host { get; }

    /// <summary>Shows the art <paramref name="requestedKey"/> names, or the fallback when that art isn't loaded.</summary>
    public void Show(string requestedKey)
    {
        string resolvedKey = ProceduralBackdropLibrary.IsKnownKey(requestedKey)
            ? requestedKey
            : _fallbackKey;

        if (string.Equals(_currentKey, resolvedKey, StringComparison.Ordinal))
        {
            return;
        }

        _currentKey = resolvedKey;
        NodeChildren.Clear(Host);
        Host.AddChild(AstralUiKit.CreateBackdropLayer(_art, resolvedKey, AstralPalette.VoidBg, scrimAlpha: _scrimAlpha));
    }
}
