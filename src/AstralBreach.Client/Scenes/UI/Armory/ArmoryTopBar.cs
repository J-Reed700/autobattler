using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>The run's top bar, titled for the armory, with the deck's size and SKIP &amp; DEPART after its readouts.</summary>
internal sealed class ArmoryTopBar
{
    private readonly RunTopBar _bar;
    private readonly Label _deckCount;

    /// <summary>Builds the bar, whose SKIP &amp; DEPART button calls <paramref name="leave"/>.</summary>
    public ArmoryTopBar(Action leave)
    {
        ArgumentNullException.ThrowIfNull(leave);
        _bar = new RunTopBar("ARMORY RELAY OUTPOST");
        HBoxContainer row = _bar.Row;
        row.AddChild(AstralUiKit.CreateVerticalRule(24f));
        row.AddChild(AstralUiKit.CreateTelemetryCell("DECK", "0", out _deckCount, AstralPalette.PlayerAccent, 14));
        row.AddChild(AstralUiKit.CreateVerticalRule(24f));

        Button leaveBtn = AstralUiKit.CreateGhostButton("SKIP & DEPART", minHeight: 34f, fontSize: 12);
        leaveBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        leaveBtn.Pressed += leave;
        row.AddChild(leaveBtn);
    }

    /// <summary>The bar itself, for the screen to place.</summary>
    public PanelContainer Panel => _bar.Panel;

    /// <summary>Shows the act, hull and Salvage from <paramref name="run"/>, and the deck's size.</summary>
    public void Show(RunSnapshot run, string deckCount)
    {
        _bar.Show(run);
        _deckCount.Text = deckCount;
    }
}
