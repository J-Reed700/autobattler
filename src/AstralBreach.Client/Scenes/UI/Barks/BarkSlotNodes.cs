using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>The nodes of a bark slot, each built hidden or empty until a bark shows in it.</summary>
internal static class BarkSlotNodes
{
    /// <summary>The slot's hidden root, placed at <paramref name="box"/>: anchors first, then offsets from them.</summary>
    public static Control AnchorRoot(BarkSlotBox box)
    {
        var anchorRoot = new Control
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Visible = false
        };
        anchorRoot.AnchorLeft = box.Anchor;
        anchorRoot.AnchorRight = box.Anchor;
        anchorRoot.AnchorTop = 0.0f;
        anchorRoot.AnchorBottom = 0.0f;
        anchorRoot.OffsetLeft = box.OffsetLeft;
        anchorRoot.OffsetRight = box.OffsetRight;
        anchorRoot.OffsetTop = box.OffsetTop;
        anchorRoot.OffsetBottom = box.OffsetBottom;
        return anchorRoot;
    }

    /// <summary>The toast's panel, pinned to the slot's top corner on its side and growing away from it.</summary>
    public static PanelContainer Panel(bool isRightAligned)
    {
        var panel = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(260.0f, 62.0f)
        };
        panel.SetAnchorsPreset(isRightAligned ? Control.LayoutPreset.TopRight : Control.LayoutPreset.TopLeft);
        panel.GrowHorizontal = isRightAligned ? Control.GrowDirection.Begin : Control.GrowDirection.End;
        return panel;
    }

    /// <summary>A row whose items are <paramref name="separation"/> apart.</summary>
    public static HBoxContainer Row(int separation)
    {
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", separation);
        return row;
    }

    /// <summary>The margin around the toast's portrait and text.</summary>
    public static MarginContainer ContentMargin()
    {
        var contentMargin = new MarginContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        contentMargin.AddThemeConstantOverride("margin_left", 9);
        contentMargin.AddThemeConstantOverride("margin_right", 11);
        contentMargin.AddThemeConstantOverride("margin_top", 7);
        contentMargin.AddThemeConstantOverride("margin_bottom", 7);
        return contentMargin;
    }

    /// <summary>The speaker's empty portrait frame.</summary>
    public static PanelContainer PortraitFrame() => new()
    {
        CustomMinimumSize = new Vector2(50.0f, 50.0f),
        SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
        MouseFilter = Control.MouseFilterEnum.Ignore
    };

    /// <summary>The speaker's empty portrait.</summary>
    public static TextureRect PortraitRect() => new()
    {
        CustomMinimumSize = new Vector2(48.0f, 48.0f),
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
        TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps,
        MouseFilter = Control.MouseFilterEnum.Ignore
    };

    /// <summary>The column holding the speaker tag over the line.</summary>
    public static VBoxContainer TextColumn()
    {
        var textCol = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        textCol.AddThemeConstantOverride("separation", 2);
        return textCol;
    }

    /// <summary>The empty speaker tag, aligned to the slot's side.</summary>
    public static Label SpeakerLabel(bool isRightAligned)
    {
        var speakerLabel = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = Alignment(isRightAligned),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(speakerLabel, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        return speakerLabel;
    }

    /// <summary>The empty line, wrapping, aligned to the slot's side.</summary>
    public static Label BarkLabel(bool isRightAligned)
    {
        var barkLabel = new Label
        {
            Text = string.Empty,
            CustomMinimumSize = new Vector2(180.0f, 0.0f),
            HorizontalAlignment = Alignment(isRightAligned),
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(barkLabel, 12, AstralPalette.TextPrimary, semiBold: true);
        return barkLabel;
    }

    /// <summary>
    /// Adds <paramref name="edge"/> and <paramref name="body"/> to the end of <paramref name="row"/>, the edge outermost:
    /// first on the left, last on the right.
    /// </summary>
    public static void AddEdgeOutermost(HBoxContainer row, Control edge, Control body, bool isRightAligned)
    {
        if (isRightAligned)
        {
            row.AddChild(body);
            row.AddChild(edge);
        }
        else
        {
            row.AddChild(edge);
            row.AddChild(body);
        }
    }

    private static HorizontalAlignment Alignment(bool isRightAligned) =>
        isRightAligned ? HorizontalAlignment.Right : HorizontalAlignment.Left;
}
