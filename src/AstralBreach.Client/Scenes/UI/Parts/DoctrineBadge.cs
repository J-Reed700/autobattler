using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>
/// The encounter's name in the battle's top bar, and beside it the doctrine its squad fights by: the doctrine's name on
/// a badge, its description, its bearer and how to break it in the badge's tooltip. A broken doctrine, its bearer
/// dead, says so. The badge is placed beside the name the first time the name is shown, and hidden without a doctrine.
/// </summary>
public static class DoctrineBadge
{
    private const string BadgeName = "DoctrineBadge";

    public static void ShowEncounter(Label encounterLabel, BattleSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(encounterLabel);
        ArgumentNullException.ThrowIfNull(snapshot);
        encounterLabel.Text = snapshot.Encounter.Name;

        PanelContainer badge = BadgeBeside(encounterLabel);
        badge.Visible = snapshot.Encounter.Doctrine is not null;
        if (snapshot.Encounter.Doctrine is not DoctrineSnapshot doctrine)
        {
            return;
        }

        Color accent = doctrine.IsInForce ? AstralPalette.EnemyAccent : AstralPalette.TextDim;
        badge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(accent, 0.16f, 2));
        Label label = badge.GetChild<Label>(0);
        label.Text = doctrine.IsInForce ? $"DOCTRINE · {doctrine.Name.ToUpperInvariant()}" : $"{doctrine.Name.ToUpperInvariant()} · BROKEN";
        label.AddThemeColorOverride("font_color", accent);
        badge.TooltipText = $"{doctrine.Name}\n{doctrine.Description}\n{BearerLine(doctrine, snapshot.Battlefield)}";
    }

    private static string BearerLine(DoctrineSnapshot doctrine, BattlefieldSnapshot battlefield)
    {
        if (!doctrine.IsInForce)
        {
            return doctrine.BearerUnitId is null ? "Its bearer has not arrived." : "Its bearer has fallen: the doctrine is broken.";
        }

        string bearer = battlefield.Units.First(unit => unit.Id == doctrine.BearerUnitId).Profile.Name;
        return $"Borne by {bearer}. Kill it to break the doctrine.";
    }

    private static PanelContainer BadgeBeside(Label encounterLabel)
    {
        Node row = encounterLabel.GetParent()
            ?? throw new InvalidOperationException("The encounter's name is not in the top bar.");
        if (row.GetNodeOrNull<PanelContainer>(BadgeName) is PanelContainer badge)
        {
            return badge;
        }

        badge = new PanelContainer
        {
            Name = BadgeName,
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            Visible = false
        };
        var label = new Label { MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(label, 9, AstralPalette.EnemyAccent, bold: true, letterSpacing: 1);
        badge.AddChild(label);
        row.AddChild(badge);
        row.MoveChild(badge, encounterLabel.GetIndex() + 1);
        return badge;
    }
}
