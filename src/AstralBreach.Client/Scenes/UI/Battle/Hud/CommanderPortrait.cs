using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The top bar's crisp 36x36 framed commander avatar square, its frame tinted toward the commander's faction.</summary>
internal sealed class CommanderPortrait
{
    private readonly ArtLibrary _art;
    private readonly StyleBoxFlat _frameStyle;
    private readonly TextureRect _avatar;

    /// <summary>Builds the portrait at the end of <paramref name="row"/>.</summary>
    public CommanderPortrait(ArtLibrary art, HBoxContainer row)
    {
        _art = art;
        var frame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(36, 36),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        _frameStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        _frameStyle.ContentMarginLeft = 1.0f;
        _frameStyle.ContentMarginRight = 1.0f;
        _frameStyle.ContentMarginTop = 1.0f;
        _frameStyle.ContentMarginBottom = 1.0f;
        frame.AddThemeStyleboxOverride("panel", _frameStyle);
        row.AddChild(frame);

        _avatar = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        frame.AddChild(_avatar);
    }

    /// <summary>Shows the portrait of the commander's unit, <paramref name="unitDefId"/>, at <paramref name="stage"/>.</summary>
    public void Show(UnitDefId unitDefId, PromotionStage stage = PromotionStage.Base) =>
        _avatar.Texture = _art.GetUnitPortrait(unitDefId, stage);

    /// <summary>Frames the portrait in <paramref name="faction"/>'s color.</summary>
    public void ApplyTheme(Color faction) => _frameStyle.BorderColor = BattleScreenPalette.PortraitBorder(faction);
}
