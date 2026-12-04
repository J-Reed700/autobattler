using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>
/// A matte tactical card for one shrine choice: its label and risk/reward summary beside its button. A choice the run
/// can afford is chosen by its button or by clicking the card; one it can't is greyed out and its button disabled.
/// </summary>
internal static class ShrineChoiceCard
{
    /// <summary>Builds <paramref name="choice"/>'s card, which calls <paramref name="choose"/> with the choice's index when chosen.</summary>
    public static PanelContainer Build(ShrineChoiceModel choice, Action<int> choose)
    {
        ArgumentNullException.ThrowIfNull(choice);
        ArgumentNullException.ThrowIfNull(choose);
        StyleBoxFlat normalStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceElevated,
            AstralPalette.Hairline,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 6);

        var card = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = choice.Affordable ? Control.MouseFilterEnum.Stop : Control.MouseFilterEnum.Pass,
            MouseDefaultCursorShape = choice.Affordable ? Control.CursorShape.PointingHand : Control.CursorShape.Arrow,
            Modulate = choice.Affordable ? Colors.White : AnomalyShrinePalette.UnaffordableTint
        };
        card.AddThemeStyleboxOverride("panel", normalStyle);

        HBoxContainer row = AddRow(card);
        AddInfo(row, choice);
        Button chooseBtn = AddButton(row, choice, choose);

        if (choice.Affordable)
        {
            ShrineCardHover.Track(card, normalStyle, chooseBtn);
            card.GuiInput += @event =>
            {
                if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
                {
                    choose(choice.Index);
                    card.AcceptEvent();
                }
            };
        }

        return card;
    }

    private static HBoxContainer AddRow(PanelContainer card)
    {
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 18);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 12);
        card.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 16);
        margin.AddChild(row);
        return row;
    }

    // The choice's label, then its outcomes on one flowing line.
    private static void AddInfo(HBoxContainer row, ShrineChoiceModel choice)
    {
        var infoCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        infoCol.AddThemeConstantOverride("separation", 6);
        row.AddChild(infoCol);

        var label = new Label
        {
            Text = choice.Label,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(
            label,
            15,
            choice.Affordable ? AstralPalette.TextPrimary : AstralPalette.TextMuted,
            semiBold: true);
        infoCol.AddChild(label);

        if (choice.Tokens.Count > 0)
        {
            infoCol.AddChild(BuildSummary(choice.Tokens));
        }
    }

    private static HFlowContainer BuildSummary(IReadOnlyList<ShrineTokenModel> tokens)
    {
        var summaryFlow = new HFlowContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        summaryFlow.AddThemeConstantOverride("h_separation", 8);
        summaryFlow.AddThemeConstantOverride("v_separation", 4);

        for (int i = 0; i < tokens.Count; i++)
        {
            if (i > 0)
            {
                var sep = new Label { Text = "·", MouseFilter = Control.MouseFilterEnum.Ignore };
                AstralUiKit.StyleMonoLabel(sep, 11, AstralPalette.TextDim, bold: true);
                summaryFlow.AddChild(sep);
            }

            var tokenLbl = new Label { Text = tokens[i].Text, MouseFilter = Control.MouseFilterEnum.Ignore };
            AstralUiKit.StyleMonoLabel(tokenLbl, 11, AnomalyShrinePalette.Of(tokens[i].Tone), bold: true, letterSpacing: 1);
            summaryFlow.AddChild(tokenLbl);
        }

        return summaryFlow;
    }

    private static Button AddButton(HBoxContainer row, ShrineChoiceModel choice, Action<int> choose)
    {
        Button chooseBtn = AstralUiKit.CreateSecondaryButton(choice.Button, minHeight: 38f, fontSize: 12);
        chooseBtn.CustomMinimumSize = new Vector2(136f, 38f);
        chooseBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        chooseBtn.Disabled = !choice.Affordable;
        chooseBtn.Pressed += () => choose(choice.Index);
        row.AddChild(chooseBtn);
        return chooseBtn;
    }
}
