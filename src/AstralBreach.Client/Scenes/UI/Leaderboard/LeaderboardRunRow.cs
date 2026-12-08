using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>One clickable row inside the Breach Leaderboard ranked table.</summary>
internal static class LeaderboardRunRow
{
    public static PanelContainer Create(
        ArtLibrary art,
        LeaderboardRowModel row,
        bool selected,
        bool highlighted,
        Action<RunId> select)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(select);

        Color rankColor = LeaderboardPalette.RankMedalColor(row.Rank);
        Color border = ResolveBorder(selected, highlighted);
        var panel = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                selected ? AstralPalette.SurfaceElevated : AstralPalette.SurfaceInset,
                border,
                cornerRadius: 2,
                borderWidth: selected || highlighted ? 2 : 1,
                shadowSize: 0));
        panel.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                select(row.RunId);
            }
        };

        HBoxContainer shell = BuildShell(panel, rankColor);
        AddIdentityColumns(art, shell, row, rankColor);
        AddFigureColumns(shell, row.Figures, selected, () => select(row.RunId));
        return panel;
    }

    private static HBoxContainer BuildShell(PanelContainer panel, Color stripColor)
    {
        var outer = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        outer.AddThemeConstantOverride("separation", 0);
        panel.AddChild(outer);

        outer.AddChild(AstralUiKit.CreateAccentStrip(stripColor, 3.0f, vertical: true));

        var margin = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 5);
        margin.AddThemeConstantOverride("margin_bottom", 5);
        outer.AddChild(margin);

        var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        row.AddThemeConstantOverride("separation", 8);
        margin.AddChild(row);
        return row;
    }

    private static void AddIdentityColumns(ArtLibrary art, HBoxContainer row, LeaderboardRowModel model, Color rankColor)
    {
        Label rankLbl = LeaderboardChrome.CreateColumnLabel(RunScoreText.RankBadge(model.Rank), 30.0f, HorizontalAlignment.Left, rankColor, 12);
        AstralUiKit.StyleMonoLabel(rankLbl, 12, rankColor, bold: true);
        row.AddChild(rankLbl);

        row.AddChild(AstralUiKit.CreateBadge(
            RunScoreText.GradeBadge(model.Grade),
            LeaderboardPalette.GradeColor(model.Grade),
            fontSize: 10));

        LeaderboardChrome.AddPortrait(art, row, model.CommanderUnitId, 28.0f, CommanderCosmeticLook.Empty);

        var nameCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        nameCol.AddThemeConstantOverride("separation", 1);
        row.AddChild(nameCol);

        var cmdLbl = new Label
        {
            Text = model.CommanderLabel,
            ClipText = true,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleBodyLabel(cmdLbl, 12, AstralPalette.TextPrimary, semiBold: true);
        nameCol.AddChild(cmdLbl);

        var featLbl = new Label { Text = model.FeatsTag };
        AstralUiKit.StyleMonoLabel(featLbl, 9, AstralPalette.TextDim, bold: true);
        nameCol.AddChild(featLbl);
    }

    private static void AddFigureColumns(HBoxContainer row, LeaderboardRowFiguresModel figures, bool selected, Action inspect)
    {
        Label scoreLbl = LeaderboardChrome.CreateColumnLabel(figures.Score, 58.0f, HorizontalAlignment.Right, AstralPalette.TierApexGold, 12);
        AstralUiKit.StyleMonoLabel(scoreLbl, 12, AstralPalette.TierApexGold, bold: true);
        row.AddChild(scoreLbl);

        row.AddChild(LeaderboardChrome.CreateColumnLabel(figures.Depth, 58.0f, HorizontalAlignment.Right, AstralPalette.TextSecondary, 10));
        row.AddChild(LeaderboardChrome.CreateColumnLabel(figures.Mode, 46.0f, HorizontalAlignment.Right, AstralPalette.TextMuted, 10));

        Color outcomeColor = figures.Victory ? AstralPalette.HpGreen : AstralPalette.EnemyAccent;
        Label outcomeLbl = LeaderboardChrome.CreateColumnLabel(figures.Outcome, 40.0f, HorizontalAlignment.Right, outcomeColor, 10);
        AstralUiKit.StyleMonoLabel(outcomeLbl, 10, outcomeColor, bold: true);
        row.AddChild(outcomeLbl);

        row.AddChild(LeaderboardChrome.CreateColumnLabel(figures.Record, 50.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 10));

        Button inspectBtn = LeaderboardChrome.CreatePillButton(
            selected ? "VIEWING" : "INSPECT",
            selected,
            inspect,
            AstralPalette.AccentBrass);
        inspectBtn.CustomMinimumSize = new Vector2(64.0f, 26.0f);
        row.AddChild(inspectBtn);
    }

    private static Color ResolveBorder(bool selected, bool highlighted)
    {
        if (selected)
        {
            return AstralPalette.AccentBrass;
        }

        return highlighted ? AstralPalette.PlayerAccent : AstralPalette.Hairline;
    }
}
