using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Glossary;

/// <summary>Builds individual stacked glossary tooltip cards and their header, body, and related chips.</summary>
internal static class GlossaryCardBuilder
{
    public static PanelContainer Build(
        GlossaryEntry entry,
        bool isTop,
        Control.GuiInputEventHandler onBackInput,
        Action onPop,
        Action<string> onOpenKeyword)
    {
        const float contentWidth = GlossaryPalette.CardWidth - 40.0f;

        PanelContainer card = CreateCardPanel(isTop, onBackInput);
        VBoxContainer rootCol = AddRootColumn(card);
        rootCol.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 2.0f));
        rootCol.AddChild(BuildCardHeader(entry, isTop, onPop));

        VBoxContainer bodyCol = AddBodyColumn(rootCol);
        AddMetaAndBody(bodyCol, entry, isTop, contentWidth);

        List<GlossaryEntry> related = ResolveRelatedEntries(entry);
        if (related.Count > 0)
        {
            AddRelatedSection(bodyCol, related, isTop, contentWidth, onOpenKeyword);
        }

        return card;
    }

    private static PanelContainer CreateCardPanel(bool isTop, Control.GuiInputEventHandler onBackInput)
    {
        var card = new PanelContainer
        {
            CustomMinimumSize = new Vector2(GlossaryPalette.CardWidth, 0.0f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkBegin,
            ClipContents = true,
            MouseFilter = isTop ? Control.MouseFilterEnum.Stop : Control.MouseFilterEnum.Ignore
        };
        if (isTop)
        {
            card.GuiInput += onBackInput;
        }

        card.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                GlossaryPalette.CardBgColor,
                AstralPalette.HairlineStrong,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 18));
        return card;
    }

    private static VBoxContainer AddRootColumn(PanelContainer card)
    {
        var rootCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkBegin
        };
        rootCol.AddThemeConstantOverride("separation", 0);
        card.AddChild(rootCol);
        return rootCol;
    }

    private static VBoxContainer AddBodyColumn(VBoxContainer rootCol)
    {
        var contentMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkBegin
        };
        contentMargin.AddThemeConstantOverride("margin_left", 18);
        contentMargin.AddThemeConstantOverride("margin_right", 18);
        contentMargin.AddThemeConstantOverride("margin_top", 12);
        contentMargin.AddThemeConstantOverride("margin_bottom", 16);
        rootCol.AddChild(contentMargin);

        var bodyCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkBegin
        };
        bodyCol.AddThemeConstantOverride("separation", 10);
        contentMargin.AddChild(bodyCol);
        return bodyCol;
    }

    private static void AddMetaAndBody(VBoxContainer bodyCol, GlossaryEntry entry, bool isTop, float contentWidth)
    {
        var metaLabel = new Label
        {
            Text = entry.Meta.ToUpperInvariant(),
            CustomMinimumSize = new Vector2(contentWidth, 0.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleMonoLabel(metaLabel, 10, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        bodyCol.AddChild(metaLabel);

        bodyCol.AddChild(new ColorRect
        {
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            Color = AstralPalette.Hairline,
            MouseFilter = Control.MouseFilterEnum.Ignore
        });

        var richBody = new GlossaryRichText
        {
            Name = "GlossaryBodyRichText",
            CustomMinimumSize = new Vector2(contentWidth, 0.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkBegin,
            MouseFilter = isTop ? Control.MouseFilterEnum.Pass : Control.MouseFilterEnum.Ignore
        };
        richBody.SetGlossaryText(entry.Body, fontSize: 13, baseColor: AstralPalette.TextPrimary, excludeKeywordId: entry.Id);
        bodyCol.AddChild(richBody);
    }

    private static Control BuildCardHeader(GlossaryEntry entry, bool isTop, Action onPop)
    {
        var headerPanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        headerPanel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = AstralPalette.SurfaceElevated,
            BorderColor = AstralPalette.Hairline,
            BorderWidthBottom = 1
        });

        HBoxContainer row = AddHeaderFrame(headerPanel);
        row.AddChild(BuildHeaderTitleColumn(entry));

        Button closeBtn = GlossaryWidgets.MakeCardCloseButton();
        if (isTop)
        {
            closeBtn.Pressed += onPop;
        }

        row.AddChild(closeBtn);
        return headerPanel;
    }

    private static HBoxContainer AddHeaderFrame(PanelContainer headerPanel)
    {
        var headerMargin = new MarginContainer();
        headerMargin.AddThemeConstantOverride("margin_left", 18);
        headerMargin.AddThemeConstantOverride("margin_right", 14);
        headerMargin.AddThemeConstantOverride("margin_top", 12);
        headerMargin.AddThemeConstantOverride("margin_bottom", 12);
        headerPanel.AddChild(headerMargin);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        headerMargin.AddChild(row);
        return row;
    }

    private static VBoxContainer BuildHeaderTitleColumn(GlossaryEntry entry)
    {
        var titleCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        titleCol.AddThemeConstantOverride("separation", 3);

        var kindLabel = new Label { Text = BadgeText.For(entry.Kind), MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(kindLabel, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        titleCol.AddChild(kindLabel);

        var titleLabel = new Label { Text = entry.Title, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(titleLabel, 20, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        titleCol.AddChild(titleLabel);
        return titleCol;
    }

    private static void AddRelatedSection(
        VBoxContainer bodyCol,
        List<GlossaryEntry> relatedEntries,
        bool isTop,
        float contentWidth,
        Action<string> onOpenKeyword)
    {
        bodyCol.AddChild(new ColorRect
        {
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            Color = new Color(AstralPalette.PanelBorder.R, AstralPalette.PanelBorder.G, AstralPalette.PanelBorder.B, 0.35f),
            MouseFilter = Control.MouseFilterEnum.Ignore
        });

        var seeAlsoLabel = new Label { Text = "SEE ALSO" };
        seeAlsoLabel.AddThemeFontSizeOverride("font_size", 10);
        seeAlsoLabel.AddThemeColorOverride("font_color", AstralPalette.TextMuted);
        bodyCol.AddChild(seeAlsoLabel);

        var flow = new HFlowContainer
        {
            CustomMinimumSize = new Vector2(contentWidth, 0.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        flow.AddThemeConstantOverride("h_separation", 6);
        flow.AddThemeConstantOverride("v_separation", 6);
        bodyCol.AddChild(flow);

        foreach (GlossaryEntry related in relatedEntries)
        {
            Button chip = GlossaryWidgets.MakeRelatedChip(related);
            if (isTop)
            {
                string targetId = related.Id;
                chip.Pressed += () => onOpenKeyword(targetId);
            }

            flow.AddChild(chip);
        }
    }

    private static List<GlossaryEntry> ResolveRelatedEntries(GlossaryEntry entry)
    {
        var list = new List<GlossaryEntry>(entry.RelatedIds.Count);
        for (int i = 0; i < entry.RelatedIds.Count; i++)
        {
            GlossaryEntry related = GlossaryLookup.Get(entry.RelatedIds[i]);
            if (!string.Equals(related.Id, entry.Id, StringComparison.OrdinalIgnoreCase))
            {
                list.Add(related);
            }
        }

        return list;
    }
}
