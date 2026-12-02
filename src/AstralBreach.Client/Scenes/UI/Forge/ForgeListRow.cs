using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>A row of the enchant tab's lists: a panel around a row of content, ending in the row's SELECT button.</summary>
internal static class ForgeListRow
{
    /// <summary>The row's panel, at least <paramref name="minimumHeight"/> tall, and the row its content goes in.</summary>
    public static (PanelContainer Panel, HBoxContainer Row) Create(float minimumHeight)
    {
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(0f, minimumHeight) };

        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        panel.AddChild(margin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 12);
        margin.AddChild(row);
        return (panel, row);
    }

    /// <summary>Ends <paramref name="row"/> with its SELECT button, which calls <paramref name="pick"/>.</summary>
    public static Button AddSelect(HBoxContainer row, Action pick)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(pick);
        Button selectBtn = AstralUiKit.CreateSecondaryButton(ForgeSelectionText.Pick(picked: false), minHeight: 34f, fontSize: 11);
        selectBtn.CustomMinimumSize = new Vector2(112f, 34f);
        selectBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        selectBtn.Pressed += pick;
        row.AddChild(selectBtn);
        return selectBtn;
    }
}
