using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// One Unit card row on the Forge's Ascend tab: shows its promoted next-tier portrait, tier jump badge (★ → ★★ or
/// ★★ → ★★★), exact tribute cost, and SELECT button.
/// </summary>
internal static class ForgeAscendTargetRow
{
    public static (PanelContainer Panel, Button Select) Build(
        ArtLibrary art,
        ForgeAscendTargetModel target,
        Action<RunCardId> pick)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(pick);
        (PanelContainer panel, HBoxContainer content) = ForgeListRow.Create(78f);

        ForgeCardPortrait.AddFramed(art, content, target.Card.Portrait, 50f);

        var textCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        textCol.AddThemeConstantOverride("separation", 4);
        content.AddChild(textCol);
        AddHeader(textCol, target);

        var costLbl = new Label
        {
            Text = target.CostSummary,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleMonoLabel(
            costLbl,
            11,
            target.CanAscendNow ? AstralPalette.AccentBrassBright : AstralPalette.EnemyAccent,
            bold: true);
        textCol.AddChild(costLbl);

        RunCardId runCardId = target.Card.RunCardId;
        Button selectBtn = ForgeListRow.AddSelect(content, () => pick(runCardId));
        selectBtn.Disabled = !target.CanAscendNow;
        if (!target.CanAscendNow)
        {
            panel.Modulate = new Color(0.70f, 0.70f, 0.74f, 0.85f);
        }

        return (panel, selectBtn);
    }

    private static void AddHeader(VBoxContainer textCol, ForgeAscendTargetModel target)
    {
        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 6);
        textCol.AddChild(hdrRow);

        var nameLbl = new Label
        {
            Text = target.Name,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        hdrRow.AddChild(AstralUiKit.CreateBadge(target.TierJumpBadge, AstralPalette.AccentBrassBright, 10));
    }
}
