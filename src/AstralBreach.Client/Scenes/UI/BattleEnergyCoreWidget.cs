using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Tactile bottom-left Command Dock module displaying the glowing circular Energy Core,
/// 10-crystal pip bar, colored pile counters, and crisp status prompt.
/// </summary>
internal sealed partial class BattleEnergyCoreWidget : VBoxContainer
{
    private const int MaxDisplayPips = 10;

    private readonly Label _energyValueLabel;
    private readonly Label _energyMaxLabel;
    private readonly Label _energyMetaLabel;
    private readonly PanelContainer[] _pipCells = new PanelContainer[MaxDisplayPips];
    private readonly Label[] _pileValueLabels = new Label[4];
    private readonly Label _toastLabel;
    private readonly StyleBoxFlat _litPipStyle;
    private readonly StyleBoxFlat _unlitPipStyle;

    public BattleEnergyCoreWidget()
    {
        _litPipStyle = AstralUiKit.MakeTacticalPanel(AstralPalette.AccentBrassBright, AstralPalette.AccentBrass, cornerRadius: 2, borderWidth: 1, shadowSize: 3);
        _unlitPipStyle = AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceInset, AstralPalette.Hairline, cornerRadius: 2, borderWidth: 1, shadowSize: 0);

        CustomMinimumSize = new Vector2(258f, 0f);
        AddThemeConstantOverride("separation", 8);

        AddChild(BuildEnergyHeader(out _energyValueLabel, out _energyMaxLabel, out _energyMetaLabel, _pipCells));
        AddChild(new ColorRect { Color = AstralPalette.Hairline, CustomMinimumSize = new Vector2(0f, 1f), MouseFilter = MouseFilterEnum.Ignore });
        AddChild(BuildPileChipsRow(_pileValueLabels));
        AddChild(BuildToastBox(out _toastLabel));
    }

    public void UpdateEnergy(PlayerResourcesSnapshot resources, bool isRealtime)
    {
        double energy = resources.ShownEnergy;
        _energyValueLabel.Text = isRealtime ? energy.ToString("F1", CultureInfo.InvariantCulture) : resources.WholeEnergy.ToString(CultureInfo.InvariantCulture);
        _energyValueLabel.AddThemeColorOverride("font_color", energy > 0.001 ? AstralPalette.AccentBrassBright : AstralPalette.TextDim);
        _energyMaxLabel.Text = $"/{resources.MaxEnergy}";

        UpdateEnergyMeta(resources.BankedEnergy, resources.PreserveUnspentEnergy);
        UpdateEnergyPips(resources.WholeEnergy, resources.MaxEnergy);
    }

    public void UpdatePiles(int drawCount, int discardCount, int fieldCount, int exileCount)
    {
        _pileValueLabels[0].Text = drawCount.ToString(CultureInfo.InvariantCulture);
        _pileValueLabels[1].Text = discardCount.ToString(CultureInfo.InvariantCulture);
        _pileValueLabels[2].Text = fieldCount.ToString(CultureInfo.InvariantCulture);
        _pileValueLabels[3].Text = exileCount.ToString(CultureInfo.InvariantCulture);
    }

    public void SetToast(string message)
    {
        _toastLabel.Text = message;
    }

    private void UpdateEnergyMeta(int bankedEnergy, bool carryEnergy)
    {
        if (bankedEnergy > 0 && carryEnergy)
        {
            _energyMetaLabel.Text = $"+{bankedEnergy} BANKED · CARRY";
            _energyMetaLabel.Visible = true;
            return;
        }

        if (bankedEnergy > 0)
        {
            _energyMetaLabel.Text = $"+{bankedEnergy} BANKED";
            _energyMetaLabel.Visible = true;
            return;
        }

        _energyMetaLabel.Text = carryEnergy ? "CARRY UNSPENT" : string.Empty;
        _energyMetaLabel.Visible = carryEnergy;
    }

    private void UpdateEnergyPips(int currentEnergy, int maxEnergy)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxEnergy);
        int visiblePips = Math.Min(maxEnergy, MaxDisplayPips);
        for (int i = 0; i < MaxDisplayPips; i++)
        {
            PanelContainer pip = _pipCells[i];
            pip.Visible = i < visiblePips;
            if (!pip.Visible)
            {
                continue;
            }

            bool lit = i < currentEnergy;
            pip.AddThemeStyleboxOverride("panel", lit ? _litPipStyle : _unlitPipStyle);
        }
    }

    private static HBoxContainer BuildEnergyHeader(
        out Label valueLabel,
        out Label maxLabel,
        out Label metaLabel,
        PanelContainer[] pipCells)
    {
        var topRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        topRow.AddThemeConstantOverride("separation", 10);

        topRow.AddChild(BuildEnergyOrb(out valueLabel, out maxLabel));

        var rightCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        rightCol.AddThemeConstantOverride("separation", 4);
        topRow.AddChild(rightCol);

        var labelRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        labelRow.AddThemeConstantOverride("separation", 6);
        rightCol.AddChild(labelRow);

        var eyebrow = new Label { Text = "ENERGY CORE", MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(eyebrow, 9, AstralPalette.TextDim, bold: true, letterSpacing: 2);
        labelRow.AddChild(eyebrow);

        metaLabel = new Label { Text = string.Empty, MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        AstralUiKit.StyleMonoLabel(metaLabel, 9, AstralPalette.AccentBrass, bold: true);
        labelRow.AddChild(metaLabel);

        var pipRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        pipRow.AddThemeConstantOverride("separation", 3);
        rightCol.AddChild(pipRow);

        for (int i = 0; i < MaxDisplayPips; i++)
        {
            var pip = new PanelContainer { CustomMinimumSize = new Vector2(14f, 10f), MouseFilter = MouseFilterEnum.Ignore };
            pipCells[i] = pip;
            pipRow.AddChild(pip);
        }

        return topRow;
    }

    private static PanelContainer BuildEnergyOrb(out Label valueLabel, out Label maxLabel)
    {
        var orb = new PanelContainer
        {
            CustomMinimumSize = new Vector2(48f, 48f),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        var orbStyle = new StyleBoxFlat
        {
            BgColor = AstralPalette.EnergyOrbBg,
            BorderColor = AstralPalette.AccentBrass,
            BorderWidthLeft = 2,
            BorderWidthRight = 2,
            BorderWidthTop = 2,
            BorderWidthBottom = 2,
            CornerRadiusTopLeft = 24,
            CornerRadiusTopRight = 24,
            CornerRadiusBottomLeft = 24,
            CornerRadiusBottomRight = 24,
            ShadowColor = AstralPalette.WithAlpha(AstralPalette.AccentBrass, 0.25f),
            ShadowSize = 8
        };
        orb.AddThemeStyleboxOverride("panel", orbStyle);

        var box = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        box.AddThemeConstantOverride("separation", -3);
        orb.AddChild(box);

        valueLabel = new Label { Text = "5", HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(valueLabel, 17, AstralPalette.AccentBrassBright, bold: true);
        box.AddChild(valueLabel);

        maxLabel = new Label { Text = "/10", HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(maxLabel, 9, AstralPalette.TextMuted, bold: false);
        box.AddChild(maxLabel);
        return orb;
    }

    private static HBoxContainer BuildPileChipsRow(Label[] valueLabels)
    {
        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 5);

        row.AddChild(CreatePileChip("DRAW", AstralPalette.PlayerAccent, out valueLabels[0]));
        row.AddChild(CreatePileChip("DISC", AstralPalette.TextSecondary, out valueLabels[1]));
        row.AddChild(CreatePileChip("FIELD", AstralPalette.HpGreen, out valueLabels[2]));
        row.AddChild(CreatePileChip("EXILE", AstralPalette.EnemyAccent, out valueLabels[3]));
        return row;
    }

    private static PanelContainer CreatePileChip(string caption, Color accent, out Label valLbl)
    {
        var chip = new PanelContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            MouseFilter = MouseFilterEnum.Ignore
        };
        chip.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 5);
        margin.AddThemeConstantOverride("margin_right", 5);
        margin.AddThemeConstantOverride("margin_top", 3);
        margin.AddThemeConstantOverride("margin_bottom", 3);
        chip.AddChild(margin);

        var col = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center, MouseFilter = MouseFilterEnum.Ignore };
        col.AddThemeConstantOverride("separation", 0);
        margin.AddChild(col);

        var cap = new Label { Text = caption, HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(cap, 10, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        col.AddChild(cap);

        valLbl = new Label { Text = "0", HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(valLbl, 12, accent, bold: true);
        col.AddChild(valLbl);
        return chip;
    }

    private static PanelContainer BuildToastBox(out Label toastLabel)
    {
        var panel = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ShrinkEnd };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceInset, AstralPalette.Hairline, cornerRadius: 3, borderWidth: 1, shadowSize: 4));

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 10);
        margin.AddThemeConstantOverride("margin_right", 10);
        margin.AddThemeConstantOverride("margin_top", 5);
        margin.AddThemeConstantOverride("margin_bottom", 5);
        panel.AddChild(margin);

        toastLabel = new Label { Text = "Select a card & click a hex.", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleBodyLabel(toastLabel, 11, AstralPalette.TextSecondary);
        margin.AddChild(toastLabel);
        return panel;
    }
}
