using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>Builds the reward modal's plain rows: its header, its headings, the draft's row and the button that leaves.</summary>
internal static class RewardRows
{
    /// <summary>Adds the BREACH SPOILS header to <paramref name="content"/>, with <paramref name="summary"/> under it and a hairline.</summary>
    public static void AddHeader(VBoxContainer content, string summary)
    {
        content.AddChild(AstralUiKit.CreateSectionHeader("BREACH SPOILS", "SECTOR SECURED — CLAIM REWARDS", AstralPalette.AccentBrass));

        var line = new Label
        {
            Text = summary,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleMonoLabel(line, 11, AstralPalette.TextSecondary, bold: false);
        content.AddChild(line);

        content.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = Control.MouseFilterEnum.Ignore
        });
    }

    /// <summary>Adds the heading <paramref name="text"/>, in <paramref name="color"/>, to <paramref name="content"/>.</summary>
    public static void AddHeading(VBoxContainer content, string text, Color color)
    {
        var heading = new Label
        {
            Text = text
        };
        AstralUiKit.StyleEyebrowLabel(heading, color, fontSize: 10);
        content.AddChild(heading);
    }

    /// <summary>Adds the centered row the draft's cards go in to <paramref name="content"/>.</summary>
    public static HBoxContainer AddDraftRow(VBoxContainer content)
    {
        var row = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        row.AddThemeConstantOverride("separation", 14);
        content.AddChild(row);
        return row;
    }

    /// <summary>
    /// Adds the button back to the star chart to <paramref name="content"/>: a call to continue once the player has
    /// <paramref name="cardClaimed"/>, an offer to skip the card until then. It calls <paramref name="onPressed"/>.
    /// </summary>
    public static void AddProceed(VBoxContainer content, bool cardClaimed, Action onPressed)
    {
        Button proceed = cardClaimed
            ? AstralUiKit.CreatePrimaryButton("CONTINUE TO STAR-CHART", minHeight: 42f, fontSize: 13)
            : AstralUiKit.CreateSecondaryButton("SKIP CARD & RETURN TO STAR-CHART", minHeight: 40f, fontSize: 12);
        proceed.CustomMinimumSize = new Vector2(300, 40);
        proceed.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        proceed.Pressed += onPressed;
        content.AddChild(proceed);
    }
}
