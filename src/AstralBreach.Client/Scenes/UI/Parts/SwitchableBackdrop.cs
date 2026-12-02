using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// A full-screen backdrop that changes with the act and rebuilds its layer only when the art it shows changes. A key
/// that names no art throws.
/// </summary>
public sealed class SwitchableBackdrop
{
    private readonly ArtLibrary _art;
    private readonly float _scrimAlpha;
    private string? _currentKey;

    /// <summary>A backdrop under a scrim of <paramref name="scrimAlpha"/>.</summary>
    public SwitchableBackdrop(ArtLibrary art, float scrimAlpha)
    {
        _art = art;
        _scrimAlpha = scrimAlpha;
        Host = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        Host.SetAnchorsPreset(Control.LayoutPreset.FullRect);
    }

    /// <summary>The node the screen adds behind its content; the backdrop layer lives inside it.</summary>
    public Control Host { get; }

    /// <summary>Shows the art <paramref name="requestedKey"/> names.</summary>
    /// <exception cref="KeyNotFoundException">The key names no backdrop.</exception>
    public void Show(string requestedKey)
    {
        if (string.Equals(_currentKey, requestedKey, StringComparison.Ordinal))
        {
            return;
        }

        NodeChildren.Clear(Host);
        Host.AddChild(AstralUiKit.CreateBackdropLayer(_art, requestedKey, AstralPalette.VoidBg, scrimAlpha: _scrimAlpha));
        _currentKey = requestedKey;
    }
}
