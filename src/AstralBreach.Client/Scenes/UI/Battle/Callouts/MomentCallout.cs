using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Callouts;

/// <summary>
/// A sleek non-blocking center-top dramatic banner with a scale punch and a fade, for high-impact combat moments:
/// promotions, polarity shifts, boss contact and kill streaks. It shows one headline at a time; a new one restarts it.
/// </summary>
internal sealed class MomentCallout
{
    private const float HostTop = 74.0f;
    private const float HostBottom = 132.0f;

    private readonly Control _host;
    private readonly PanelContainer _panel;
    private readonly ColorRect _topStrip;
    private readonly Label _label;
    private readonly ColorRect _bottomStrip;

    // Seconds since the headline was shown; negative while none shows.
    private float _elapsed = -1.0f;

    /// <summary>Builds the banner, hidden, over the arena of <paramref name="screen"/>.</summary>
    public MomentCallout(Control screen)
    {
        _host = NewHost();
        screen.AddChild(_host);

        var centerWrap = new CenterContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        centerWrap.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _host.AddChild(centerWrap);

        _panel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(240.0f, 40.0f)
        };
        centerWrap.AddChild(_panel);

        var outerVBox = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        outerVBox.AddThemeConstantOverride("separation", 0);
        _panel.AddChild(outerVBox);

        _topStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f);
        outerVBox.AddChild(_topStrip);
        _label = AddHeadline(outerVBox);
        _bottomStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 1.0f);
        outerVBox.AddChild(_bottomStrip);
    }

    /// <summary>Shows <paramref name="headline"/> in <paramref name="accent"/>, from the start of the motion; a blank headline shows nothing.</summary>
    public void Show(string headline, Color accent)
    {
        if (string.IsNullOrWhiteSpace(headline))
        {
            return;
        }

        StyleBoxFlat panelStyle = AstralUiKit.MakeTacticalPanel(
            BattleScreenPalette.CalloutBackground(accent),
            BattleScreenPalette.CalloutBorder(accent),
            cornerRadius: 2,
            borderWidth: 1,
            shadowSize: 16);
        panelStyle.ContentMarginLeft = 0.0f;
        panelStyle.ContentMarginRight = 0.0f;
        panelStyle.ContentMarginTop = 0.0f;
        panelStyle.ContentMarginBottom = 0.0f;
        _panel.AddThemeStyleboxOverride("panel", panelStyle);

        _topStrip.Color = accent;
        _bottomStrip.Color = BattleScreenPalette.CalloutUnderline(accent);
        _label.Text = headline.Trim().ToUpperInvariant();
        _label.AddThemeColorOverride("font_color", BattleScreenPalette.CalloutText(accent));

        _elapsed = 0.0f;
        _host.Visible = true;
        CalloutPose punchIn = CalloutMotion.At(_elapsed);
        _host.Modulate = Colors.White with { A = punchIn.Alpha };
        _panel.Scale = new Vector2(punchIn.Scale, punchIn.Scale);
    }

    /// <summary>Hides the banner and stops its motion.</summary>
    public void Stop()
    {
        _elapsed = -1.0f;
        _host.Visible = false;
    }

    /// <summary>Moves the showing banner <paramref name="delta"/> seconds on, hiding it once its time is up.</summary>
    public void Advance(float delta)
    {
        if (_elapsed < 0.0f)
        {
            return;
        }

        _elapsed += delta;
        if (_elapsed >= CalloutMotion.Duration)
        {
            Stop();
            return;
        }

        _panel.PivotOffset = _panel.Size * 0.5f;
        CalloutPose pose = CalloutMotion.At(_elapsed);
        _panel.Scale = new Vector2(pose.Scale, pose.Scale);
        _host.Modulate = Colors.White with { A = pose.Alpha };
        _host.OffsetTop = HostTop + pose.Drift;
        _host.OffsetBottom = HostBottom + pose.Drift;
    }

    // Spans the arena between the synergy drawer and the inspector dock, just under the top bar.
    private static Control NewHost() => new()
    {
        MouseFilter = Control.MouseFilterEnum.Ignore,
        Visible = false,
        ZIndex = 45,
        AnchorLeft = 0.0f,
        AnchorRight = 1.0f,
        AnchorTop = 0.0f,
        AnchorBottom = 0.0f,
        OffsetLeft = BattleLayout.SynergyDockWidth,
        OffsetRight = -BattleLayout.RightDockWidth,
        OffsetTop = HostTop,
        OffsetBottom = HostBottom
    };

    private static Label AddHeadline(VBoxContainer outerVBox)
    {
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 24);
        margin.AddThemeConstantOverride("margin_right", 24);
        margin.AddThemeConstantOverride("margin_top", 7);
        margin.AddThemeConstantOverride("margin_bottom", 7);
        outerVBox.AddChild(margin);

        var label = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(label, 17, AstralPalette.TextPrimary, bold: true, letterSpacing: 3);
        margin.AddChild(label);
        return label;
    }
}
