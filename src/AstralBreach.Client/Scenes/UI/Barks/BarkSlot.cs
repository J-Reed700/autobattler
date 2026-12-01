using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>
/// One bark slot on the overlay: a toast with an accent strip on its outer edge, the speaker's portrait, its tag and
/// its line, which slides in, holds and fades out.
/// </summary>
internal sealed class BarkSlot
{
    private readonly ArtLibrary _art;
    private readonly Control _anchorRoot;
    private readonly PanelContainer _panel;
    private readonly ColorRect _accentStrip;
    private readonly PanelContainer _portraitFrame;
    private readonly TextureRect _portraitRect;
    private readonly Label _speakerLabel;
    private readonly Label _barkLabel;
    private readonly bool _isRightAligned;
    private readonly BarkTimeline _timeline = new();

    /// <summary>Builds the slot, hidden, at the end of <paramref name="overlay"/>: upper-right when right-aligned, else upper-left.</summary>
    public BarkSlot(ArtLibrary art, Control overlay, bool isRightAligned)
    {
        _art = art;
        _isRightAligned = isRightAligned;
        _anchorRoot = BarkSlotNodes.AnchorRoot(BarkSlotLayout.For(isRightAligned));
        overlay.AddChild(_anchorRoot);

        _panel = BarkSlotNodes.Panel(isRightAligned);
        _anchorRoot.AddChild(_panel);

        HBoxContainer outerHBox = BarkSlotNodes.Row(0);
        _panel.AddChild(outerHBox);

        _accentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 3.0f, vertical: true);
        MarginContainer contentMargin = BarkSlotNodes.ContentMargin();
        BarkSlotNodes.AddEdgeOutermost(outerHBox, _accentStrip, contentMargin, isRightAligned);

        HBoxContainer row = BarkSlotNodes.Row(10);
        contentMargin.AddChild(row);

        _portraitFrame = BarkSlotNodes.PortraitFrame();
        _portraitRect = BarkSlotNodes.PortraitRect();
        _portraitFrame.AddChild(_portraitRect);

        VBoxContainer textCol = BarkSlotNodes.TextColumn();
        _speakerLabel = BarkSlotNodes.SpeakerLabel(isRightAligned);
        textCol.AddChild(_speakerLabel);
        _barkLabel = BarkSlotNodes.BarkLabel(isRightAligned);
        textCol.AddChild(_barkLabel);

        BarkSlotNodes.AddEdgeOutermost(row, _portraitFrame, textCol, isRightAligned);
    }

    /// <summary>Shows <paramref name="cue"/> after <paramref name="delaySeconds"/>, in place of any bark showing.</summary>
    public void Show(BarkCue cue, float delaySeconds)
    {
        Texture2D? portrait = _art.GetUnitPortrait(cue.PortraitId);
        _portraitRect.Texture = portrait;
        _portraitFrame.Visible = portrait is not null;

        _panel.AddThemeStyleboxOverride("panel", PanelStyle(cue.Accent));
        _portraitFrame.AddThemeStyleboxOverride("panel", PortraitFrameStyle(cue.Accent));

        _accentStrip.Color = cue.Accent;
        _speakerLabel.Text = cue.Speaker;
        _speakerLabel.AddThemeColorOverride("font_color", BarkPalette.SpeakerInk(cue.Accent));
        _barkLabel.Text = cue.Line;

        _timeline.Start(delaySeconds);
        _anchorRoot.Visible = !_timeline.IsWaiting;
        _anchorRoot.Modulate = BarkPalette.Fade(0.0f);
        _panel.Position = new Vector2(BarkMotion.StartOffset(_isRightAligned), 0.0f);
    }

    /// <summary>Hides the slot and ends any bark in it.</summary>
    public void Hide()
    {
        _timeline.Stop();
        _anchorRoot.Visible = false;
        _anchorRoot.Modulate = BarkPalette.Fade(0.0f);
    }

    /// <summary>Moves the slot's bark on by <paramref name="seconds"/>: shows it once its delay runs out, and hides it once it is over.</summary>
    public void Advance(float seconds)
    {
        if (!_timeline.IsRunning)
        {
            return;
        }

        bool wasWaiting = _timeline.IsWaiting;
        _timeline.Advance(seconds);
        if (_timeline.IsWaiting)
        {
            return;
        }

        if (wasWaiting)
        {
            _anchorRoot.Visible = true;
        }

        if (_timeline.IsOver)
        {
            Hide();
            return;
        }

        BarkPose pose = BarkMotion.At(_timeline.Elapsed, _isRightAligned);
        _anchorRoot.Modulate = BarkPalette.Fade(pose.Alpha);
        float restingX = BarkSlotLayout.RestingX(_anchorRoot.Size.X, _panel.Size.X, _isRightAligned);
        _panel.Position = new Vector2(restingX + pose.SlideX, 0.0f);
    }

    private static StyleBoxFlat PanelStyle(Color accent)
    {
        StyleBoxFlat panelStyle = AstralUiKit.MakeTacticalPanel(
            BarkPalette.PanelFill(accent),
            BarkPalette.PanelBorder(accent),
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 12);
        panelStyle.ContentMarginLeft = 0.0f;
        panelStyle.ContentMarginRight = 0.0f;
        panelStyle.ContentMarginTop = 0.0f;
        panelStyle.ContentMarginBottom = 0.0f;
        return panelStyle;
    }

    private static StyleBoxFlat PortraitFrameStyle(Color accent)
    {
        StyleBoxFlat frameStyle = AstralUiKit.MakeInsetTrayStyle(BarkPalette.PortraitBorder(accent), cornerRadius: 2);
        frameStyle.ContentMarginLeft = 1.0f;
        frameStyle.ContentMarginRight = 1.0f;
        frameStyle.ContentMarginTop = 1.0f;
        frameStyle.ContentMarginBottom = 1.0f;
        return frameStyle;
    }
}
