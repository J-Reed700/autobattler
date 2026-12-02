using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The bar at the foot of the forge's upgrade and enchant tabs: what the picks so far make ready, and the button that
/// applies them, enabled once they are complete.
/// </summary>
internal sealed class ForgeConfirmBar
{
    private readonly Label _summary;
    private readonly Button _apply;

    /// <summary>
    /// Builds the bar at the foot of <paramref name="page"/>, saying <paramref name="prompt"/> until it is first shown, its
    /// disabled <paramref name="action"/> button calling <paramref name="apply"/>.
    /// </summary>
    public ForgeConfirmBar(VBoxContainer page, string prompt, string action, Action apply)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(apply);

        // Bottom Confirm Bar
        var footerRow = new HBoxContainer();
        footerRow.AddThemeConstantOverride("separation", 16);
        page.AddChild(footerRow);

        _summary = new Label
        {
            Text = prompt,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleBodyLabel(_summary, 13, AstralPalette.TextMuted);
        footerRow.AddChild(_summary);

        _apply = AstralUiKit.CreatePrimaryButton(action, minHeight: 44f, fontSize: 13);
        _apply.CustomMinimumSize = new Vector2(236f, 44f);
        _apply.Disabled = true;
        _apply.Pressed += apply;
        footerRow.AddChild(_apply);
    }

    public void Show(ForgeConfirmModel confirm)
    {
        ArgumentNullException.ThrowIfNull(confirm);
        _apply.Disabled = !confirm.Ready;
        _summary.Text = confirm.Summary;
        _summary.AddThemeColorOverride("font_color", confirm.Ready ? AstralPalette.AccentBrass : AstralPalette.TextMuted);
    }
}
