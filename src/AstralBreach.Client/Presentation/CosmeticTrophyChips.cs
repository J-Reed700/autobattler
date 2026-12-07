using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>Compact worn trophy and active set resonance chip strip shared by Commander dossiers and trays.</summary>
public static class CosmeticTrophyChips
{
    public static void AddStrip(Control parent, CommanderCosmeticLook look)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(look);
        if (!look.HasAny && look.ActiveSet is null)
        {
            return;
        }

        var flow = new HFlowContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        flow.AddThemeConstantOverride("h_separation", 4);
        flow.AddThemeConstantOverride("v_separation", 4);
        parent.AddChild(flow);

        foreach (HeroCosmeticDefinition cosmetic in look.EquippedList())
        {
            flow.AddChild(BuildTrophyChip(cosmetic));
        }

        if (look.ActiveSet is { HasResonance: true } activeSet)
        {
            flow.AddChild(BuildSetChip(activeSet));
        }
    }

    private static PanelContainer BuildTrophyChip(HeroCosmeticDefinition cosmetic)
    {
        Color primary = CosmeticColor.Primary(cosmetic);
        var chip = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        chip.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(primary, cornerRadius: 2));

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 5);
        margin.AddThemeConstantOverride("margin_right", 6);
        margin.AddThemeConstantOverride("margin_top", 2);
        margin.AddThemeConstantOverride("margin_bottom", 2);
        chip.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 4);
        margin.AddChild(row);

        row.AddChild(CosmeticVisualBadge.Build(cosmetic, unlocked: true, worn: true, size: 13.0f));
        var label = new Label { Text = cosmetic.Name.ToUpperInvariant(), MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(label, 8, primary, bold: true);
        row.AddChild(label);
        return chip;
    }

    private static PanelContainer BuildSetChip(ActiveCosmeticSetSnapshot activeSet)
    {
        Color setColor = CosmeticColor.ForSet(activeSet.SetId);
        return AstralUiKit.CreateBadge(
            CosmeticText.SetResonanceLabel(activeSet),
            activeSet.IsComplete ? AstralPalette.TierApexGold : setColor,
            fontSize: 8);
    }
}
