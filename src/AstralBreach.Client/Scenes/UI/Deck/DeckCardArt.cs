using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// A deck card's art on its tile: a banner of its own art for a card that deploys no unit, or the unit it deploys,
/// framed beside the unit's stats.
/// </summary>
internal static class DeckCardArt
{
    /// <summary>Adds <paramref name="art"/> to <paramref name="col"/>; a banner takes <paramref name="typeColor"/>.</summary>
    public static void Add(VBoxContainer col, DeckCardArtModel art, Color typeColor)
    {
        ArgumentNullException.ThrowIfNull(col);
        ArgumentNullException.ThrowIfNull(art);
        if (art.Banner is { } banner)
        {
            Texture2D? texture = CardArtResolver.ResolveCardArtwork(
                banner.Type,
                banner.DeployUnit,
                null,
                banner.Name,
                banner.Description);
            col.AddChild(CardBannerBuilder.CreateArtBanner(texture, typeColor, height: 54f, fadeColor: AstralPalette.SurfaceElevated));
        }

        if (art.Unit is { } unit)
        {
            AddUnitInset(col, unit);
        }
    }

    // The unit's portrait, where the art has one, beside its stats, where the content has them; nothing without either.
    private static void AddUnitInset(VBoxContainer col, DeckUnitInsetModel unit)
    {
        Texture2D? portrait = ArtRegistry.GetUnitPortrait(unit.Unit);
        if (portrait is null && unit.Stats is null)
        {
            return;
        }

        var unitInset = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        unitInset.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        col.AddChild(unitInset);

        var unitPad = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        unitPad.AddThemeConstantOverride("margin_left", 6);
        unitPad.AddThemeConstantOverride("margin_right", 6);
        unitPad.AddThemeConstantOverride("margin_top", 5);
        unitPad.AddThemeConstantOverride("margin_bottom", 5);
        unitInset.AddChild(unitPad);

        var unitRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        unitRow.AddThemeConstantOverride("separation", 8);
        unitPad.AddChild(unitRow);

        if (portrait is not null)
        {
            unitRow.AddChild(new TextureRect
            {
                Texture = portrait,
                CustomMinimumSize = new Vector2(44f, 44f),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = Control.MouseFilterEnum.Ignore
            });
        }

        if (unit.Stats is { } stats)
        {
            AddStats(unitRow, stats);
        }
    }

    private static void AddStats(HBoxContainer unitRow, DeckUnitStatsModel stats)
    {
        var statsCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        statsCol.AddThemeConstantOverride("separation", 2);
        unitRow.AddChild(statsCol);

        var primaryStatsLbl = new Label
        {
            Text = stats.Primary,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(primaryStatsLbl, 10, AstralPalette.TextPrimary, bold: true);
        statsCol.AddChild(primaryStatsLbl);

        var secondaryStatsLbl = new Label
        {
            Text = stats.Secondary,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(secondaryStatsLbl, 9, AstralPalette.TextDim);
        statsCol.AddChild(secondaryStatsLbl);
    }
}
