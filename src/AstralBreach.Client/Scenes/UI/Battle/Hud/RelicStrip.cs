using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The top bar's relic strip: a brass chip per relic the run holds, in a horizontally scrollable spacer.</summary>
internal sealed class RelicStrip
{
    private readonly HBoxContainer _strip;

    /// <summary>Builds the empty strip at the end of <paramref name="row"/>.</summary>
    public RelicStrip(HBoxContainer row)
    {
        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalScrollMode = ScrollContainer.ScrollMode.Disabled,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Auto,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        row.AddChild(scroll);

        _strip = new HBoxContainer
        {
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        _strip.AddThemeConstantOverride("separation", 6);
        scroll.AddChild(_strip);
    }

    /// <summary>
    /// Replaces the chips with one per relic in <paramref name="relics"/>. The old chips are queued for deletion and stay
    /// in the strip until the frame ends; unlike the other rebuilt lists here, they are not removed at once.
    /// </summary>
    public void Show(IReadOnlyList<RelicDefinition> relics)
    {
        foreach (Node child in _strip.GetChildren())
        {
            child.QueueFree();
        }

        foreach (RelicDefinition relic in relics)
        {
            _strip.AddChild(AstralUiKit.CreateBadge(
                relic.Name,
                AstralPalette.AccentBrass,
                fontSize: 9,
                tooltip: $"{relic.Name}\n{relic.Description}"));
        }
    }
}
