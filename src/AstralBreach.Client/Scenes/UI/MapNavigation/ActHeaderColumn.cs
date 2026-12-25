using AstralBreach.Application.Rules;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The header bar's act column: the act's subtitle as an eyebrow, over its numbered title.</summary>
internal sealed class ActHeaderColumn
{
    private readonly Label _eyebrow;
    private readonly Label _title;

    /// <summary>Builds the column at the end of <paramref name="row"/>, naming the first act until it is shown one.</summary>
    public ActHeaderColumn(HBoxContainer row)
    {
        var column = new VBoxContainer
        {
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        column.AddThemeConstantOverride("separation", 1);
        row.AddChild(column);

        _eyebrow = new Label { Text = "OUTER CITADEL BREACH", MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleEyebrowLabel(_eyebrow, AstralPalette.TextSecondary, 9);
        column.AddChild(_eyebrow);

        _title = new Label { Text = $"ACT 1 / {RuleFigures.Current.Run.LastAct} — THE ASTRAL PERIMETER", MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(_title, 14, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        column.AddChild(_title);
    }

    /// <summary>Names <paramref name="act"/>, its eyebrow inked in a fade of the act's <paramref name="accent"/>.</summary>
    public void Show(ActHeaderModel act, Color accent)
    {
        _eyebrow.Text = act.Eyebrow;
        _eyebrow.AddThemeColorOverride("font_color", ActMapPalette.ActEyebrow(accent));
        _title.Text = act.Title;
    }
}
