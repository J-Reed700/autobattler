using AstralBreach.Domain.Primitives;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>One sacrificeable card, gear item, or relic row in Step 3 of the Forge's Ascend Unit tab.</summary>
internal static class ForgeAscendSacrificeRow
{
    public static (PanelContainer Panel, Button Select) Build(
        ArtLibrary art,
        ForgeAscendSacrificeRowModel sacrifice,
        Action<ForgeSacrifice> pick)
    {
        ArgumentNullException.ThrowIfNull(sacrifice);
        ArgumentNullException.ThrowIfNull(pick);
        (PanelContainer panel, HBoxContainer content) = ForgeListRow.Create(70f);

        if (sacrifice.Portrait is { } portrait)
        {
            ForgeCardPortrait.AddFramed(art, content, portrait, 44f);
        }

        var textCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        textCol.AddThemeConstantOverride("separation", 4);
        content.AddChild(textCol);

        var hdrRow = new HBoxContainer();
        hdrRow.AddThemeConstantOverride("separation", 6);
        textCol.AddChild(hdrRow);

        var nameLbl = new Label
        {
            Text = sacrifice.Title,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 13, AstralPalette.TextPrimary, bold: true);
        hdrRow.AddChild(nameLbl);

        hdrRow.AddChild(AstralUiKit.CreateBadge(sacrifice.Badge, AstralPalette.EnemyAccent, 9));

        var descRich = new GlossaryRichText { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        descRich.SetGlossaryText(sacrifice.Description, fontSize: 11, baseColor: AstralPalette.TextSecondary);
        textCol.AddChild(descRich);

        ForgeSacrifice key = sacrifice.Key;
        Button selectBtn = ForgeListRow.AddSelect(content, () => pick(key));
        return (panel, selectBtn);
    }
}
