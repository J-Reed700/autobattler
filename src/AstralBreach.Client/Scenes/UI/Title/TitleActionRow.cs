using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// The title's launch row, under a hairline: EMBARK, CONTINUE SAVED RUN (only while a run is saved), LEADERBOARD and
/// WARDROBE.
/// </summary>
internal sealed class TitleActionRow
{
    private readonly Button _continue;
    private readonly Button _leaderboard;
    private readonly Button _wardrobe;

    /// <summary>Builds the row into the configuration panel's <paramref name="column"/>; each button calls its action.</summary>
    public TitleActionRow(VBoxContainer column, Action embark, Action continueRun, Action openLeaderboard, Action openWardrobe)
    {
        ArgumentNullException.ThrowIfNull(column);

        // Subtle horizontal hairline divider above CTA Row
        var ctaDivider = new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        column.AddChild(ctaDivider);

        // Bottom CTA Row (Strict 90/8/2 Hierarchy)
        var actionRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        actionRow.AddThemeConstantOverride("separation", 14);
        column.AddChild(actionRow);

        Button embarkBtn = AstralUiKit.CreatePrimaryButton("EMBARK INTO THE BREACH", minHeight: 46, fontSize: 15);
        embarkBtn.CustomMinimumSize = new Vector2(280.0f, 46.0f);
        embarkBtn.Pressed += embark;
        actionRow.AddChild(embarkBtn);

        _continue = AstralUiKit.CreateSecondaryButton("CONTINUE SAVED RUN", minHeight: 46, fontSize: 14);
        _continue.CustomMinimumSize = new Vector2(232.0f, 46.0f);
        _continue.Pressed += continueRun;
        actionRow.AddChild(_continue);

        _leaderboard = AddGhostButton(actionRow, "LEADERBOARD", openLeaderboard);
        _wardrobe = AddGhostButton(actionRow, "WARDROBE", openWardrobe);
    }

    /// <summary>Shows CONTINUE SAVED RUN, enabled, while <paramref name="savedRun"/>; otherwise hides and disables it.</summary>
    public void ShowContinue(bool savedRun)
    {
        _continue.Visible = savedRun;
        _continue.Disabled = !savedRun;
    }

    /// <summary>Puts <paramref name="text"/> on the LEADERBOARD button.</summary>
    public void ShowLeaderboard(string text) => _leaderboard.Text = text;

    /// <summary>Puts <paramref name="text"/> on the WARDROBE button.</summary>
    public void ShowWardrobe(string text) => _wardrobe.Text = text;

    private static Button AddGhostButton(HBoxContainer row, string text, Action pressed)
    {
        Button button = AstralUiKit.CreateGhostButton(text, minHeight: 46, fontSize: 12);
        button.CustomMinimumSize = new Vector2(174.0f, 46.0f);
        button.Pressed += pressed;
        row.AddChild(button);
        return button;
    }
}
