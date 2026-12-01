using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The configuration strip's combat protocol: a button for each battle mode, and what the picked one plays like.</summary>
internal sealed class CombatProtocolColumn
{
    private readonly Button _tactical;
    private readonly Button _blitz;
    private readonly Label _description;

    /// <summary>Builds the column into the configuration <paramref name="strip"/>; a mode's button calls <paramref name="select"/> with it.</summary>
    public CombatProtocolColumn(HBoxContainer strip, Action<BattleModeKind> select)
    {
        ArgumentNullException.ThrowIfNull(strip);
        ArgumentNullException.ThrowIfNull(select);

        // Column 1: Combat Protocol
        var modeCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        modeCol.AddThemeConstantOverride("separation", 8);
        strip.AddChild(modeCol);

        var modeTitle = new Label { Text = "COMBAT PROTOCOL" };
        AstralUiKit.StyleEyebrowLabel(modeTitle, AstralPalette.TextDim, fontSize: 10);
        modeCol.AddChild(modeTitle);

        var modeBtnRow = new HBoxContainer();
        modeBtnRow.AddThemeConstantOverride("separation", 8);
        modeCol.AddChild(modeBtnRow);

        _tactical = AddModeButton(modeBtnRow, "Tactical Clash", BattleModeKind.TacticalClash, select);
        _blitz = AddModeButton(modeBtnRow, "Real-Time Blitz", BattleModeKind.RealtimeBlitz, select);

        _description = new Label
        {
            Text = string.Empty,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(_description, fontSize: 12, color: AstralPalette.TextMuted);
        modeCol.AddChild(_description);
    }

    /// <summary>Lights the picked mode's button and says what that mode plays like.</summary>
    public void Show(CombatProtocolModel protocol)
    {
        ArgumentNullException.ThrowIfNull(protocol);
        AstralUiKit.ApplySegmentedState(_tactical, protocol.TacticalSelected, AstralPalette.AccentBrass);
        AstralUiKit.ApplySegmentedState(_blitz, !protocol.TacticalSelected, AstralPalette.AccentBrass);
        _description.Text = protocol.Description;
    }

    private static Button AddModeButton(HBoxContainer row, string text, BattleModeKind mode, Action<BattleModeKind> select)
    {
        Button button = AstralUiKit.CreateSecondaryButton(text, minHeight: 36, fontSize: 12);
        button.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        button.Pressed += () => select(mode);
        row.AddChild(button);
        return button;
    }
}
