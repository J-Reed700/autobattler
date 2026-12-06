using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Scrollable right-hand inspector showing full score breakdown, feats, telemetry, relics, and deck.</summary>
internal sealed class LeaderboardDossierView
{
    private readonly ArtLibrary _art;
    private readonly VBoxContainer _content;
    private readonly Action<CommanderDefId, BattleModeKind, ulong, int> _loadSeed;

    public LeaderboardDossierView(
        ArtLibrary art,
        Control parent,
        Action<CommanderDefId, BattleModeKind, ulong, int> loadSeed)
    {
        ArgumentNullException.ThrowIfNull(art);
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(loadSeed);
        _art = art;
        _loadSeed = loadSeed;

        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(400.0f, 0.0f)
        };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, 2));
        parent.AddChild(panel);

        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        panel.AddChild(scroll);

        var margin = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        margin.AddThemeConstantOverride("margin_left", 14);
        margin.AddThemeConstantOverride("margin_right", 14);
        margin.AddThemeConstantOverride("margin_top", 12);
        margin.AddThemeConstantOverride("margin_bottom", 12);
        scroll.AddChild(margin);

        _content = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _content.AddThemeConstantOverride("separation", 10);
        margin.AddChild(_content);
    }

    public void Show(LeaderboardDossierModel? dossier)
    {
        NodeChildren.Clear(_content);
        if (dossier is null)
        {
            AddEmpty();
            return;
        }

        AddHeader(dossier.Header, dossier.Meta);
        AddTelemetry(dossier.Telemetry);
        AddScoreLedger(dossier.Lines, dossier.Meta);
        AddFeats(dossier.Feats);
        AddRelics(dossier.Build.Relics);
        AddDeck(dossier.DeckSummary, dossier.Build.DeckGroups);
        AddSeedButton(dossier.Meta, dossier.Build);
    }

    public void Clear() => NodeChildren.Clear(_content);

    private void AddEmpty()
    {
        var label = new Label
        {
            Text = "Select an expedition to inspect its itemized score ledger, earned tactical feats, recovered relics, and final deck.",
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleBodyLabel(label, 12, AstralPalette.TextMuted);
        _content.AddChild(label);
    }

    private void AddHeader(LeaderboardDossierHeaderModel header, LeaderboardDossierMetaModel meta)
    {
        HBoxContainer row = LeaderboardChrome.AddHorizontalTray(_content, AstralPalette.ForFaction(header.FactionTag), padX: 10, padY: 8, separation: 10);
        LeaderboardChrome.AddPortrait(_art, row, header.CommanderUnitId, 52.0f);

        var info = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        info.AddThemeConstantOverride("separation", 2);
        row.AddChild(info);

        string rankTag = header.Rank > 0 ? $"RANK {RunScoreText.RankBadge(header.Rank)}  ·  " : "RECENT  ·  ";
        var topTag = new Label { Text = $"{rankTag}{meta.OutcomeBadge}  ·  {meta.ModeBadge}" };
        AstralUiKit.StyleMonoLabel(topTag, 10, meta.Victory ? AstralPalette.HpGreen : AstralPalette.EnemyAccent, bold: true);
        info.AddChild(topTag);

        var nameLbl = new Label { Text = header.CommanderName, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleBodyLabel(nameLbl, 13, AstralPalette.TextPrimary, semiBold: true);
        info.AddChild(nameLbl);

        var subLbl = new Label { Text = $"{meta.DepthLabel}  ·  {meta.CompletedAtUtc}" };
        AstralUiKit.StyleMonoLabel(subLbl, 9, AstralPalette.TextDim);
        info.AddChild(subLbl);

        var scoreCol = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        scoreCol.AddThemeConstantOverride("separation", 3);
        row.AddChild(scoreCol);

        scoreCol.AddChild(AstralUiKit.CreateBadge(RunScoreText.GradeBadge(header.Grade), LeaderboardPalette.GradeColor(header.Grade), fontSize: 12));
        var scoreLbl = new Label { Text = header.Score, HorizontalAlignment = HorizontalAlignment.Right };
        AstralUiKit.StyleMonoLabel(scoreLbl, 15, AstralPalette.TierApexGold, bold: true);
        scoreCol.AddChild(scoreLbl);
    }

    private void AddTelemetry(LeaderboardDossierTelemetryModel telemetry)
    {
        AddSectionLabel("EXPEDITION TELEMETRY");
        var grid = new GridContainer { Columns = 3, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 6);
        grid.AddThemeConstantOverride("v_separation", 6);
        _content.AddChild(grid);

        AddTile(grid, "ACT", telemetry.Act);
        AddTile(grid, "FLOORS", telemetry.Floors);
        AddTile(grid, "BATTLES", telemetry.Battles);
        AddTile(grid, "ELITES", telemetry.Elites);
        AddTile(grid, "HULL", telemetry.Hull);
        AddTile(grid, "SALVAGE", telemetry.Salvage);

        VBoxContainer deckTray = LeaderboardChrome.AddTray(_content, AstralPalette.Hairline, padX: 10, padY: 6, separation: 2);
        var eyebrow = new Label { Text = "DECK & GEAR TELEMETRY" };
        AstralUiKit.StyleMonoLabel(eyebrow, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        deckTray.AddChild(eyebrow);
        var val = new Label { Text = telemetry.DeckAndGear };
        AstralUiKit.StyleMonoLabel(val, 11, AstralPalette.TextPrimary, bold: true);
        deckTray.AddChild(val);
    }

    private void AddScoreLedger(IReadOnlyList<LeaderboardScoreLineModel> lines, LeaderboardDossierMetaModel meta)
    {
        AddSectionLabel($"SCORE LEDGER  ({meta.Multiplier} DEPTH)");
        VBoxContainer tray = LeaderboardChrome.AddTray(_content, AstralPalette.Hairline, padX: 10, padY: 8, separation: 4);
        if (lines.Count == 0)
        {
            var empty = new Label { Text = "No scoring milestones recorded." };
            AstralUiKit.StyleBodyLabel(empty, 11, AstralPalette.TextDim);
            tray.AddChild(empty);
            return;
        }

        foreach (LeaderboardScoreLineModel line in lines)
        {
            var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            row.AddThemeConstantOverride("separation", 8);
            tray.AddChild(row);

            var lbl = new Label { Text = line.Label, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            AstralUiKit.StyleBodyLabel(lbl, 11, AstralPalette.TextSecondary);
            row.AddChild(lbl);

            row.AddChild(LeaderboardChrome.CreateColumnLabel(line.Detail, 72.0f, HorizontalAlignment.Right, AstralPalette.TextDim, 10));
            row.AddChild(LeaderboardChrome.CreateColumnLabel(line.Points, 60.0f, HorizontalAlignment.Right, AstralPalette.AccentBrass, 11));
        }
    }

    private void AddFeats(IReadOnlyList<LeaderboardFeatModel> feats)
    {
        AddSectionLabel($"TACTICAL FEATS ({feats.Count})");
        if (feats.Count == 0)
        {
            var none = new Label { Text = "No tactical feats earned on this run." };
            AstralUiKit.StyleBodyLabel(none, 11, AstralPalette.TextDim);
            _content.AddChild(none);
            return;
        }

        var wrap = new HFlowContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        wrap.AddThemeConstantOverride("h_separation", 6);
        wrap.AddThemeConstantOverride("v_separation", 6);
        _content.AddChild(wrap);

        foreach (LeaderboardFeatModel feat in feats)
        {
            wrap.AddChild(AstralUiKit.CreateBadge($"{feat.Name} {feat.Points}", AstralPalette.TierApexGold, 9, feat.Description));
        }
    }

    private void AddRelics(IReadOnlyList<RelicChipReading> relics)
    {
        AddSectionLabel($"RECOVERED RELICS ({relics.Count})");
        if (relics.Count == 0)
        {
            var none = new Label { Text = "No relics carried." };
            AstralUiKit.StyleBodyLabel(none, 11, AstralPalette.TextDim);
            _content.AddChild(none);
            return;
        }

        var stripRow = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _content.AddChild(stripRow);
        var strip = new RelicChipStrip(stripRow);
        strip.Show(relics);
    }

    private void AddDeck(string deckSummary, IReadOnlyList<LeaderboardDeckGroupModel> deckGroups)
    {
        AddSectionLabel($"FINAL DECK ({deckSummary})");
        VBoxContainer tray = LeaderboardChrome.AddTray(_content, AstralPalette.Hairline, padX: 10, padY: 8, separation: 3);
        foreach (LeaderboardDeckGroupModel card in deckGroups)
        {
            var row = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            row.AddThemeConstantOverride("separation", 6);
            tray.AddChild(row);

            Label qty = LeaderboardChrome.CreateColumnLabel($"×{card.Count}", 26.0f, HorizontalAlignment.Left, AstralPalette.AccentBrass, 10);
            AstralUiKit.StyleMonoLabel(qty, 10, AstralPalette.AccentBrass, bold: true);
            row.AddChild(qty);

            row.AddChild(LeaderboardChrome.CreateColumnLabel(card.TypeBadge, 56.0f, HorizontalAlignment.Left, AstralPalette.ForCardType(card.Type), 9));

            var nameLbl = new Label { Text = card.Name, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, ClipText = true };
            AstralUiKit.StyleBodyLabel(nameLbl, 11, AstralUiKit.ForCardRarity(card.Rarity));
            row.AddChild(nameLbl);
        }
    }

    private void AddSeedButton(LeaderboardDossierMetaModel meta, LeaderboardDossierBuildModel build)
    {
        Button seedBtn = AstralUiKit.CreateSecondaryButton($"LOAD SEED {meta.Seed} ON TITLE", minHeight: 36.0f, fontSize: 11);
        seedBtn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        seedBtn.Pressed += () => _loadSeed(build.CommanderId, build.Mode, meta.Seed, build.BreachDepth);
        _content.AddChild(seedBtn);
    }

    private void AddSectionLabel(string text)
    {
        var label = new Label { Text = text };
        AstralUiKit.StyleMonoLabel(label, 9, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        _content.AddChild(label);
    }

    private static void AddTile(GridContainer grid, string eyebrow, string valueText)
    {
        VBoxContainer tray = LeaderboardChrome.AddTray(grid, AstralPalette.Hairline, padX: 8, padY: 5, separation: 1);
        var top = new Label { Text = eyebrow };
        AstralUiKit.StyleMonoLabel(top, 8, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        tray.AddChild(top);
        var val = new Label { Text = valueText };
        AstralUiKit.StyleMonoLabel(val, 11, AstralPalette.TextPrimary, bold: true);
        tray.AddChild(val);
    }
}
