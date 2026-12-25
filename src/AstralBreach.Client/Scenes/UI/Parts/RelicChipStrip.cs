using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// A top bar's relics: a chip per relic the run holds, edged in its rarity's color, in a horizontally scrollable strip.
/// </summary>
public sealed class RelicChipStrip
{
    private readonly HBoxContainer _strip;
    private RelicChipReading[]? _rendered;

    /// <summary>Builds the empty strip at the end of <paramref name="row"/>.</summary>
    public RelicChipStrip(HBoxContainer row)
    {
        ArgumentNullException.ThrowIfNull(row);
        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalScrollMode = ScrollContainer.ScrollMode.Disabled,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Auto,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        row.AddChild(scroll);

        _strip = new HBoxContainer { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter, MouseFilter = Control.MouseFilterEnum.Pass };
        _strip.AddThemeConstantOverride("separation", 6);
        scroll.AddChild(_strip);
    }

    /// <summary>Replaces the chips with one per relic of <paramref name="relics"/> when they differ from what is already shown.</summary>
    public void Show(IReadOnlyList<RelicChipReading> relics)
    {
        ArgumentNullException.ThrowIfNull(relics);
        if (_rendered is not null && Matches(_rendered, relics))
        {
            return;
        }

        _rendered = [.. relics];
        NodeChildren.Clear(_strip);
        foreach (RelicChipReading relic in _rendered)
        {
            _strip.AddChild(Chip(relic));
        }
    }

    private static bool Matches(RelicChipReading[] previous, IReadOnlyList<RelicChipReading> current)
    {
        if (previous.Length != current.Count)
        {
            return false;
        }

        for (int i = 0; i < previous.Length; i++)
        {
            if (previous[i] != current[i])
            {
                return false;
            }
        }

        return true;
    }

    // The relic's name in a hairline tray, edged on the left in its rarity's color, naming the relic in full on hover.
    private static PanelContainer Chip(RelicChipReading relic)
    {
        var chip = new PanelContainer
        {
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            TooltipText = relic.Tooltip
        };
        chip.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, 2));

        var chipRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        chipRow.AddThemeConstantOverride("separation", 0);
        chip.AddChild(chipRow);

        chipRow.AddChild(AstralUiKit.CreateAccentStrip(RelicRarityColor.For(relic.Rarity), 2f, vertical: true));

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 7);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 3);
        margin.AddThemeConstantOverride("margin_bottom", 3);
        chipRow.AddChild(margin);

        var name = new Label { Text = relic.Name, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(name, 10, AstralPalette.TextSecondary, bold: true);
        margin.AddChild(name);
        return chip;
    }
}
