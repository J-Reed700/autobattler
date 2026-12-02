using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The run end's way out: NEW EXPEDITION and RETURN TO TITLE, side by side.</summary>
internal static class RunEndActions
{
    /// <summary>Adds the row to <paramref name="rootCol"/>; its buttons call <paramref name="playAgain"/> and <paramref name="returnToTitle"/>.</summary>
    public static void Add(VBoxContainer rootCol, Action playAgain, Action returnToTitle)
    {
        ArgumentNullException.ThrowIfNull(rootCol);
        ArgumentNullException.ThrowIfNull(playAgain);
        ArgumentNullException.ThrowIfNull(returnToTitle);

        // Bottom CTA Row
        var btnRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        btnRow.AddThemeConstantOverride("separation", 16);
        rootCol.AddChild(btnRow);

        Button newRunBtn = AstralUiKit.CreatePrimaryButton("NEW EXPEDITION", minHeight: 46f, fontSize: 14);
        newRunBtn.CustomMinimumSize = new Vector2(232f, 46f);
        newRunBtn.Pressed += playAgain;
        btnRow.AddChild(newRunBtn);

        Button titleBtn = AstralUiKit.CreateSecondaryButton("RETURN TO TITLE", minHeight: 46f, fontSize: 14);
        titleBtn.CustomMinimumSize = new Vector2(232f, 46f);
        titleBtn.Pressed += returnToTitle;
        btnRow.AddChild(titleBtn);
    }
}
