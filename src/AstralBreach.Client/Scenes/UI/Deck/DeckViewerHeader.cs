using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The drawer's header: its title, the run's counts and CLOSE [ESC], with the note that a battle is under way beneath
/// them, over a filigree divider.
/// </summary>
internal sealed class DeckViewerHeader
{
    private readonly HBoxContainer _summaryStrip;
    private readonly Label _battleNote;

    /// <summary>Builds the header at the foot of <paramref name="column"/>; its CLOSE button calls <paramref name="close"/>.</summary>
    public DeckViewerHeader(VBoxContainer column, Action close)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(close);
        var headerRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        headerRow.AddThemeConstantOverride("separation", 20);
        column.AddChild(headerRow);

        VBoxContainer sectionHeader = AstralUiKit.CreateSectionHeader(
            "TACTICAL MANIFEST",
            "DECK & ARMORY",
            AstralPalette.AccentBrass);
        sectionHeader.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        headerRow.AddChild(sectionHeader);

        var rightMetaCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        rightMetaCol.AddThemeConstantOverride("separation", 6);
        headerRow.AddChild(rightMetaCol);

        _summaryStrip = AddTopMetaRow(rightMetaCol, close);
        _battleNote = AddBattleNote(rightMetaCol);
        column.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.HairlineStrong, 0.70f));
    }

    /// <summary>Shows the run's counts, and the battle note while <paramref name="inBattle"/>.</summary>
    public void Show(DeckSummaryModel summary, bool inBattle)
    {
        ArgumentNullException.ThrowIfNull(summary);
        NodeChildren.Clear(_summaryStrip);
        AddSummaryCell(summary.Deck);
        _summaryStrip.AddChild(AstralUiKit.CreateVerticalRule(24f));
        foreach (SummaryCellModel cell in summary.Types)
        {
            AddSummaryCell(cell);
        }

        _summaryStrip.AddChild(AstralUiKit.CreateVerticalRule(24f));
        foreach (SummaryCellModel cell in summary.Holdings)
        {
            AddSummaryCell(cell);
        }

        _battleNote.Visible = inBattle;
    }

    // The row of the run's counts, with CLOSE [ESC] at its end; returns the strip the counts go in.
    private static HBoxContainer AddTopMetaRow(VBoxContainer rightMetaCol, Action close)
    {
        var topMetaRow = new HBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.End
        };
        topMetaRow.AddThemeConstantOverride("separation", 14);
        rightMetaCol.AddChild(topMetaRow);

        var summaryStrip = new HBoxContainer
        {
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        summaryStrip.AddThemeConstantOverride("separation", 14);
        topMetaRow.AddChild(summaryStrip);

        Button closeBtn = AstralUiKit.CreateGhostButton("CLOSE [ESC]", 34, 11);
        closeBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        closeBtn.Pressed += close;
        topMetaRow.AddChild(closeBtn);
        return summaryStrip;
    }

    private static Label AddBattleNote(VBoxContainer rightMetaCol)
    {
        var battleNote = new Label
        {
            Text = "BATTLE IN PROGRESS — ARMORY LOADOUT CHANGES APPLY NEXT ENCOUNTER",
            HorizontalAlignment = HorizontalAlignment.Right,
            Visible = false
        };
        AstralUiKit.StyleMonoLabel(battleNote, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        rightMetaCol.AddChild(battleNote);
        return battleNote;
    }

    private void AddSummaryCell(SummaryCellModel cell)
    {
        VBoxContainer telemetryCell = AstralUiKit.CreateTelemetryCell(cell.Eyebrow, cell.Value, out _, ToneColor(cell.Tone), valueFontSize: 13);
        _summaryStrip.AddChild(telemetryCell);
    }

    private static Color ToneColor(SummaryTone tone) => tone switch
    {
        SummaryTone.Primary => AstralPalette.TextPrimary,
        SummaryTone.Secondary => AstralPalette.TextSecondary,
        SummaryTone.Stocked => AstralPalette.AccentBrass,
        SummaryTone.Empty => AstralPalette.TextMuted,
        _ => throw new ArgumentOutOfRangeException(nameof(tone), tone, "No color for this tone.")
    };
}
