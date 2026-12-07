using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Bottom-right Tactical Sector Dossier displayed on Star-Chart node hover (or pinned for the Boss Sanctum), featuring
/// sector badges, hostile squad mini-portraits, threat telemetry, encounter rules, and the Awakened Boss pact action.
/// </summary>
internal sealed partial class StarChartDossierPanel : PanelContainer
{
    private readonly ArtLibrary _art;
    private readonly ColorRect _accentStrip;
    private readonly HBoxContainer _badgeSlot;
    private readonly Label _titleLabel;
    private readonly HBoxContainer _squadStrip;
    private readonly GlossaryRichText _detailText;
    private readonly Label _statusLabel;
    private readonly Button _awakenButton;

    public event Action? AwakenBossRequested;

    public StarChartDossierPanel(ArtLibrary art)
    {
        _art = art;
        Visible = false;
        SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
        CustomMinimumSize = new Vector2(410f, 0f);
        MouseFilter = MouseFilterEnum.Ignore;

        AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.HairlineStrong, cornerRadius: 4, borderWidth: 1, shadowSize: 16));

        var stack = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        stack.AddThemeConstantOverride("separation", 0);
        AddChild(stack);

        _accentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2f);
        stack.AddChild(_accentStrip);

        var margin = BuildContentMargin();
        stack.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 14);
        margin.AddChild(row);

        row.AddChild(BuildTextColumn(out _badgeSlot, out _titleLabel, out _squadStrip, out _detailText));
        row.AddChild(BuildActionColumn(out _statusLabel, out _awakenButton));
        _awakenButton.Pressed += OnAwakenPressed;
    }

    public void ShowNode(StarChartNodeView? node)
    {
        if (node is null)
        {
            Visible = false;
            MouseFilter = MouseFilterEnum.Ignore;
            return;
        }

        Color typeColor = StarChartTheme.GetNodeColor(node.NodeType);
        _accentStrip.Color = node.IsReachable ? AstralPalette.AccentBrassBright : typeColor;

        RebuildBadges(node, typeColor);
        RebuildSquadPortraits(node);

        _titleLabel.Text = node.Headline;
        _detailText.SetGlossaryText(node.Detail, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        _statusLabel.Text = node.StatusText;
        _statusLabel.AddThemeColorOverride("font_color", node.StatusColor);
        UpdateAwakenButton(node.CanAwaken);
        Visible = true;
    }

    public override void _ExitTree()
    {
        _awakenButton.Pressed -= OnAwakenPressed;
        base._ExitTree();
    }

    private void UpdateAwakenButton(bool canAwaken)
    {
        _awakenButton.Visible = canAwaken;
        MouseFilter = canAwaken ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore;
        if (canAwaken)
        {
            _awakenButton.TooltipText = BossAwakeningText.AwakenButtonTooltip(SectorModifierRules.For(SectorModifier.Overclocked));
        }
    }

    private void OnAwakenPressed() => AwakenBossRequested?.Invoke();

    private void RebuildBadges(StarChartNodeView node, Color typeColor)
    {
        NodeChildren.Clear(_badgeSlot);

        string typeName = StarChartTheme.FormatNodeType(node.NodeType);
        PanelContainer badge = AstralUiKit.CreateBadge($"FLOOR {node.Floor + 1:00} • {typeName}", typeColor, 10);
        badge.MouseFilter = MouseFilterEnum.Ignore;
        _badgeSlot.AddChild(badge);

        if (node.Modifier != SectorModifier.None)
        {
            bool awakenedBoss = node.NodeType == MapNodeType.Boss && node.Sector.IsApex;
            string badgeTitle = awakenedBoss ? BossAwakeningText.AwakenedBadgeLabel : SectorModifierInfo.For(node.Sector).Title;
            Color modColor = awakenedBoss ? AstralPalette.TierApexGold : StarChartTheme.GetModifierColor(node.Modifier);
            PanelContainer modBadge = AstralUiKit.CreateBadge(badgeTitle, modColor, 10);
            modBadge.MouseFilter = MouseFilterEnum.Ignore;
            _badgeSlot.AddChild(modBadge);
        }
    }

    private void RebuildSquadPortraits(StarChartNodeView node)
    {
        NodeChildren.Clear(_squadStrip);
        if (node.SquadUnitDefIds.Count == 0)
        {
            _squadStrip.Visible = false;
            return;
        }

        int shown = Math.Min(5, node.SquadUnitDefIds.Count);
        for (int i = 0; i < shown; i++)
        {
            UnitDefId unitId = node.SquadUnitDefIds[i];
            bool isFeatured = node.FeaturedUnitDefId.HasValue && node.FeaturedUnitDefId.Value == unitId;
            PromotionStage stage = isFeatured ? node.FeaturedUnitStage : PromotionStage.Base;
            Texture2D tex = _art.GetUnitPortrait(unitId, stage);
            bool isLead = node.BossUnitDefId.HasValue && node.BossUnitDefId.Value == unitId;
            Color frameBorder = isLead ? AstralPalette.EnemyAccent : AstralPalette.HairlineStrong;

            var frame = new PanelContainer
            {
                CustomMinimumSize = new Vector2(34f, 34f),
                MouseFilter = MouseFilterEnum.Ignore
            };
            frame.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceInset, frameBorder, cornerRadius: 2, borderWidth: 1, shadowSize: 0));
            frame.AddChild(new TextureRect
            {
                Texture = tex,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore
            });
            _squadStrip.AddChild(frame);
        }

        _squadStrip.Visible = true;
    }

    private static MarginContainer BuildContentMargin()
    {
        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        return margin;
    }

    private static VBoxContainer BuildActionColumn(out Label statusLabel, out Button awakenButton)
    {
        var col = new VBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        col.AddThemeConstantOverride("separation", 6);

        statusLabel = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(statusLabel, 11, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        col.AddChild(statusLabel);

        awakenButton = AstralUiKit.CreateActionButton(
            BossAwakeningText.AwakenButtonLabel,
            AstralPalette.EnemyAccent,
            minHeight: 30f,
            fontSize: 11,
            primary: true);
        awakenButton.Visible = false;
        col.AddChild(awakenButton);
        return col;
    }

    private static VBoxContainer BuildTextColumn(
        out HBoxContainer badgeSlot,
        out Label titleLabel,
        out HBoxContainer squadStrip,
        out GlossaryRichText detailText)
    {
        var col = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(320f, 0f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        col.AddThemeConstantOverride("separation", 5);

        badgeSlot = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        badgeSlot.AddThemeConstantOverride("separation", 6);
        col.AddChild(badgeSlot);

        titleLabel = new Label
        {
            Text = string.Empty,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(titleLabel, 14, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        col.AddChild(titleLabel);

        squadStrip = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        squadStrip.AddThemeConstantOverride("separation", 5);
        col.AddChild(squadStrip);

        detailText = new GlossaryRichText { MouseFilter = MouseFilterEnum.Ignore };
        col.AddChild(detailText);
        return col;
    }
}
