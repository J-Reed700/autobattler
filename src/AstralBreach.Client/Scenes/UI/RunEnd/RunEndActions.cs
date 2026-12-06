using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The run end's action row: NEW EXPEDITION, LEADERBOARD, and RETURN TO TITLE.</summary>
internal static class RunEndActions
{
    /// <summary>Adds the row to <paramref name="rootCol"/>.</summary>
    public static void Add(VBoxContainer rootCol, Action playAgain, Action openLeaderboard, Action returnToTitle)
    {
        ArgumentNullException.ThrowIfNull(rootCol);
        ArgumentNullException.ThrowIfNull(playAgain);
        ArgumentNullException.ThrowIfNull(openLeaderboard);
        ArgumentNullException.ThrowIfNull(returnToTitle);

        // Bottom CTA Row
        var btnRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        btnRow.AddThemeConstantOverride("separation", 14);
        rootCol.AddChild(btnRow);

        Button newRunBtn = AstralUiKit.CreatePrimaryButton("NEW EXPEDITION", minHeight: 46f, fontSize: 14);
        newRunBtn.CustomMinimumSize = new Vector2(216f, 46f);
        newRunBtn.Pressed += playAgain;
        btnRow.AddChild(newRunBtn);

        Button leaderboardBtn = AstralUiKit.CreateSecondaryButton("LEADERBOARD", minHeight: 46f, fontSize: 14);
        leaderboardBtn.CustomMinimumSize = new Vector2(204f, 46f);
        leaderboardBtn.Pressed += openLeaderboard;
        btnRow.AddChild(leaderboardBtn);

        Button titleBtn = AstralUiKit.CreateSecondaryButton("RETURN TO TITLE", minHeight: 46f, fontSize: 14);
        titleBtn.CustomMinimumSize = new Vector2(216f, 46f);
        titleBtn.Pressed += returnToTitle;
        btnRow.AddChild(titleBtn);
    }
}
