using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Commands;

/// <summary>
/// The bottom command dock, frosted obsidian under a crisp top hairline: the energy core and its toasts on the left,
/// the fanned card hand in the center, and on the right the secondary STEP COMMANDER and the primary brushed brass
/// START CLASH over their shortcuts.
/// </summary>
internal sealed class CommandDock
{
    private readonly Button _step;
    private readonly Button _clash;

    /// <summary>Builds the dock at the end of <paramref name="root"/>.</summary>
    public CommandDock(ArtLibrary art, VBoxContainer root)
    {
        var panel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0, BattleLayout.CommandDockHeight)
        };
        var style = new StyleBoxFlat
        {
            BgColor = BattleScreenPalette.CommandDock,
            BorderColor = AstralPalette.HairlineStrong,
            BorderWidthTop = 1
        };
        panel.AddThemeStyleboxOverride("panel", style);
        root.AddChild(panel);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 12);
        panel.AddChild(row);

        var leftMargin = new MarginContainer();
        leftMargin.AddThemeConstantOverride("margin_left", 16);
        leftMargin.AddThemeConstantOverride("margin_top", 12);
        leftMargin.AddThemeConstantOverride("margin_bottom", 12);
        row.AddChild(leftMargin);

        EnergyCore = new BattleEnergyCoreWidget();
        leftMargin.AddChild(EnergyCore);

        Hand = new CardHandView(art)
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        row.AddChild(Hand);

        (_step, _clash) = AddControls(row);
    }

    public event Action StepPressed { add => _step.Pressed += value; remove => _step.Pressed -= value; }

    public event Action ClashPressed { add => _clash.Pressed += value; remove => _clash.Pressed -= value; }

    public BattleEnergyCoreWidget EnergyCore { get; }

    public CardHandView Hand { get; }

    /// <summary>Shows <paramref name="message"/> as the toast under the energy core.</summary>
    public void Toast(string message) => EnergyCore.SetToast(message);

    /// <summary>Shows <paramref name="battle"/>'s energy and piles, and its buttons with the commander's step aimed or not.</summary>
    public void Show(BattleSnapshot battle, bool commanderStepMode)
    {
        EnergyCore.UpdateEnergy(battle.Resources, battle.Flow.Mode == BattleModeKind.RealtimeBlitz);
        EnergyCore.UpdatePiles(
            battle.Deck.DrawPileCount,
            battle.Deck.DiscardPileCount,
            battle.Deck.DeployedPileCount,
            battle.Deck.FracturedPileCount);

        CommandBarModel bar = CommandBarModel.For(battle, commanderStepMode);
        _clash.Disabled = bar.ClashDisabled;
        _clash.Text = bar.ClashText;
        _step.Disabled = bar.StepDisabled;
        _step.Text = bar.StepText;
        AstralUiKit.ApplySegmentedState(_step, bar.StepActive, AstralPalette.AccentBrass);
    }

    private static (Button Step, Button Clash) AddControls(HBoxContainer row)
    {
        var rightMargin = new MarginContainer();
        rightMargin.AddThemeConstantOverride("margin_right", 18);
        rightMargin.AddThemeConstantOverride("margin_top", 16);
        rightMargin.AddThemeConstantOverride("margin_bottom", 14);
        row.AddChild(rightMargin);

        var column = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(204, 0)
        };
        column.AddThemeConstantOverride("separation", 10);
        rightMargin.AddChild(column);

        Button step = AstralUiKit.CreateSecondaryButton("STEP COMMANDER (M)", minHeight: 40f, fontSize: 12);
        step.CustomMinimumSize = new Vector2(204, 40);
        column.AddChild(step);

        Button clash = AstralUiKit.CreatePrimaryButton("START CLASH", minHeight: 54f, fontSize: 15);
        clash.CustomMinimumSize = new Vector2(204, 54);
        clash.TooltipText = "Engage Clash Pulse [Space]";
        column.AddChild(clash);

        var hint = new Label
        {
            Text = "SPACE: CLASH / PAUSE  ·  1-4: SPEED",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(hint, 9, AstralPalette.TextDim, bold: false);
        column.AddChild(hint);
        return (step, clash);
    }
}
