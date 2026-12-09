using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>
/// Swirling dimensional rift banner rendered with <see cref="ClientShaders.VoidPortal"/> when the Act 4 Mythic Boss
/// falls and tears open the Void Portal into Act 5.
/// </summary>
internal sealed class VoidPortalRiftBanner
{
    private readonly PanelContainer _panel;
    private readonly ColorRect _vortexSurface;
    private bool _shaderAttached;

    /// <summary>Builds the hidden Void Portal banner into <paramref name="rootCol"/>.</summary>
    public VoidPortalRiftBanner(VBoxContainer rootCol)
    {
        ArgumentNullException.ThrowIfNull(rootCol);
        _panel = new PanelContainer
        {
            Name = "VoidPortalRiftBanner",
            CustomMinimumSize = new Vector2(0f, 168f),
            Visible = false,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        _panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeGlassCardStyle(
                ActTransitionPalette.VoidPortalBg,
                ActTransitionPalette.VoidPortalBorder,
                cornerRadius: 6,
                borderWidth: 2,
                shadowSize: 18,
                shadowColor: ActTransitionPalette.VoidPortalGlow));

        var stack = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        stack.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _panel.AddChild(stack);

        _vortexSurface = new ColorRect { Color = Colors.White, MouseFilter = Control.MouseFilterEnum.Ignore };
        _vortexSurface.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        stack.AddChild(_vortexSurface);

        AddCaptionOverlay(stack);
        rootCol.AddChild(_panel);
    }

    /// <summary>Displays the swirling Void Portal only on the Act 4 → Act 5 Void Portal transition.</summary>
    public void Show(ActTransitionKind kind)
    {
        bool showPortal = kind == ActTransitionKind.VoidPortal;
        _panel.Visible = showPortal;
        if (showPortal && !_shaderAttached)
        {
            _vortexSurface.Material = new ShaderMaterial { Shader = ClientShaders.VoidPortal };
            _shaderAttached = true;
        }
    }

    private static void AddCaptionOverlay(Control stack)
    {
        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        stack.AddChild(center);

        var col = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        col.AddThemeConstantOverride("separation", 6);
        center.AddChild(col);

        var tag = new Label
        {
            Text = "DIMENSIONAL RIFT STABILIZED  ·  ACT V: THE VOID DIMENSION",
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(tag, 12, ActTransitionPalette.VoidPortalCyan, bold: true, letterSpacing: 3);
        col.AddChild(tag);

        var caption = new Label
        {
            Text = "A swirling chasm tears open beyond the Mythic Breach. Claim Mythic Victory or step inside.",
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(caption, 14, AstralPalette.TextPrimary, semiBold: true);
        col.AddChild(caption);
    }
}
