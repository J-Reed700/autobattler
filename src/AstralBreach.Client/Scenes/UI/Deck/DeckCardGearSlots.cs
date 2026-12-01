using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// The gear slots at the foot of a deck card's tile: the items the card carries and the armed module's offer, or a
/// note that the card carries nothing.
/// </summary>
internal static class DeckCardGearSlots
{
    /// <summary>Adds <paramref name="gear"/>'s slots to <paramref name="col"/>; their buttons raise <paramref name="signals"/>.</summary>
    public static void Add(VBoxContainer col, CardGearModel gear, DeckViewerSignals signals)
    {
        ArgumentNullException.ThrowIfNull(col);
        ArgumentNullException.ThrowIfNull(gear);
        col.AddChild(new HSeparator());

        var gearHdr = new Label
        {
            Text = gear.Header
        };
        AstralUiKit.StyleMonoLabel(gearHdr, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        col.AddChild(gearHdr);

        if (gear.Mounted.Count > 0 || gear.Offer is not null)
        {
            var gearFlow = new HFlowContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            gearFlow.AddThemeConstantOverride("h_separation", 6);
            gearFlow.AddThemeConstantOverride("v_separation", 4);
            col.AddChild(gearFlow);
            GearButtons.AddCardGear(gearFlow, gear, signals);
        }
        else
        {
            var emptyGearLbl = new Label { Text = "NO GEAR MOUNTED" };
            AstralUiKit.StyleMonoLabel(emptyGearLbl, 10, AstralPalette.TextDim);
            col.AddChild(emptyGearLbl);
        }
    }
}
