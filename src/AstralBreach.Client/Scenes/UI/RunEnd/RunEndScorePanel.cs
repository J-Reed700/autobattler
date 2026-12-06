using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>Displays the finished expedition's grade seal, score, depth multiplier, rank badge, and tactical feats.</summary>
internal sealed class RunEndScorePanel
{
    private readonly VBoxContainer _root;
    private readonly Label _scoreValue;
    private readonly Label _multiplier;
    private readonly HBoxContainer _badgesRow;
    private readonly HFlowContainer _featsRow;

    public RunEndScorePanel(VBoxContainer parent)
    {
        ArgumentNullException.ThrowIfNull(parent);

        _root = BuildRoot(parent);
        var topRow = AddTopRow(_root);
        _scoreValue = topRow.Score;
        _multiplier = topRow.Multiplier;
        _badgesRow = topRow.Badges;

        _featsRow = new HFlowContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, Visible = false };
        _featsRow.AddThemeConstantOverride("h_separation", 6);
        _featsRow.AddThemeConstantOverride("v_separation", 4);
        _root.AddChild(_featsRow);
    }

    private static VBoxContainer BuildRoot(VBoxContainer parent)
    {
        var panel = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, 2));
        parent.AddChild(panel);

        var margin = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        panel.AddChild(margin);

        var root = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        root.AddThemeConstantOverride("separation", 6);
        margin.AddChild(root);
        return root;
    }

    private static (Label Score, Label Multiplier, HBoxContainer Badges) AddTopRow(VBoxContainer root)
    {
        var topRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        topRow.AddThemeConstantOverride("separation", 10);
        root.AddChild(topRow);

        var heading = new Label { Text = "EXPEDITION SCORE", VerticalAlignment = VerticalAlignment.Center };
        AstralUiKit.StyleMonoLabel(heading, 10, AstralPalette.TextDim, bold: true, letterSpacing: 2);
        topRow.AddChild(heading);

        var score = new Label { Text = "0", VerticalAlignment = VerticalAlignment.Center };
        AstralUiKit.StyleMonoLabel(score, 18, AstralPalette.TierApexGold, bold: true);
        topRow.AddChild(score);

        var multiplier = new Label { Text = "×1.00", VerticalAlignment = VerticalAlignment.Center };
        AstralUiKit.StyleMonoLabel(multiplier, 11, AstralPalette.TextSecondary);
        topRow.AddChild(multiplier);

        var badges = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, Alignment = BoxContainer.AlignmentMode.End };
        badges.AddThemeConstantOverride("separation", 6);
        topRow.AddChild(badges);
        return (score, multiplier, badges);
    }

    public void Show(RunEndScoreModel score)
    {
        ArgumentNullException.ThrowIfNull(score);
        _scoreValue.Text = score.ScoreText;
        _multiplier.Text = $"{score.MultiplierText} DEPTH";

        NodeChildren.Clear(_badgesRow);
        _badgesRow.AddChild(AstralUiKit.CreateBadge(
            $"{RunScoreText.GradeBadge(score.Grade)} · {RunScoreText.GradeTitle(score.Grade)}",
            LeaderboardPalette.GradeColor(score.Grade),
            fontSize: 10));

        if (score.RankText is { } rankText)
        {
            Color rankColor = score.IsNewTopRecord ? AstralPalette.TierApexGold : AstralPalette.PlayerAccent;
            _badgesRow.AddChild(AstralUiKit.CreateBadge(rankText, rankColor, fontSize: 10));
        }

        NodeChildren.Clear(_featsRow);
        _featsRow.Visible = score.Feats.Count > 0;
        foreach ((string badgeText, string tooltip) in score.Feats)
        {
            _featsRow.AddChild(AstralUiKit.CreateBadge(badgeText, AstralPalette.AccentBrass, fontSize: 9, tooltip));
        }
    }
}
