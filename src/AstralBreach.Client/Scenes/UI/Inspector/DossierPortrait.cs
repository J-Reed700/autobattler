using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A portrait in a recessed hairline frame: a unit's beside its name, or a card's deployed unit under its title.</summary>
internal static class DossierPortrait
{
    /// <summary>Adds a unit's square portrait to the end of its title row.</summary>
    public static void AddToTitleRow(HBoxContainer titleRow, Texture2D portrait)
    {
        PanelContainer portraitFrame = Frame();
        portraitFrame.CustomMinimumSize = new Vector2(46, 46);
        portraitFrame.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        titleRow.AddChild(portraitFrame);

        portraitFrame.AddChild(Picture(portrait));
    }

    /// <summary>Adds the portrait of the unit a card deploys to the end of the dossier's column.</summary>
    public static void AddToColumn(VBoxContainer content, Texture2D portrait)
    {
        PanelContainer portraitFrame = Frame();
        portraitFrame.ClipChildren = CanvasItem.ClipChildrenMode.AndDraw;
        content.AddChild(portraitFrame);

        TextureRect picture = Picture(portrait);
        picture.StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered;
        picture.CustomMinimumSize = new Vector2(0, 124);
        portraitFrame.AddChild(picture);
    }

    private static PanelContainer Frame()
    {
        var portraitFrame = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        StyleBoxFlat frameStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        frameStyle.ContentMarginLeft = 1.0f;
        frameStyle.ContentMarginRight = 1.0f;
        frameStyle.ContentMarginTop = 1.0f;
        frameStyle.ContentMarginBottom = 1.0f;
        portraitFrame.AddThemeStyleboxOverride("panel", frameStyle);
        return portraitFrame;
    }

    private static TextureRect Picture(Texture2D portrait) => new()
    {
        Texture = portrait,
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
        TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps,
        MouseFilter = Control.MouseFilterEnum.Ignore
    };
}
