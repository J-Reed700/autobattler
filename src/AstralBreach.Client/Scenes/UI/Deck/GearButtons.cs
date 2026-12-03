using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The buttons of a gear slot: one that unequips a mounted item, and one that mounts the armed module.</summary>
internal static class GearButtons
{
    /// <summary>
    /// Adds to <paramref name="flow"/> a button for each item <paramref name="gear"/>'s card carries, then the armed
    /// module's "+ EQUIP" when the card has a slot for it.
    /// </summary>
    public static void AddCardGear(HFlowContainer flow, CardGearModel gear, DeckViewerSignals signals)
    {
        ArgumentNullException.ThrowIfNull(flow);
        ArgumentNullException.ThrowIfNull(gear);
        ArgumentNullException.ThrowIfNull(signals);
        RunCardId runCardId = gear.RunCardId;
        foreach (MountedModuleModel module in gear.Mounted)
        {
            flow.AddChild(Mounted(module, () => signals.UnequipFromCard(runCardId, module.Item)));
        }

        if (gear.Offer is { } offer)
        {
            flow.AddChild(Offer("+ EQUIP", offer, () => signals.EquipOnCard(runCardId, offer.Item)));
        }
    }

    /// <summary>The button of a mounted item, which calls <paramref name="unequip"/> when pressed.</summary>
    public static Button Mounted(MountedModuleModel module, Action unequip)
    {
        ArgumentNullException.ThrowIfNull(module);
        Button btn = AstralUiKit.CreateGhostButton(module.Label, minHeight: 28f, fontSize: 10);
        btn.TooltipText = module.Tooltip;
        btn.Pressed += unequip;
        return btn;
    }

    /// <summary>The button reading <paramref name="text"/> that offers the armed module, which calls <paramref name="equip"/> when pressed.</summary>
    public static Button Offer(string text, MountOfferModel offer, Action equip)
    {
        ArgumentNullException.ThrowIfNull(offer);
        Button btn = AstralUiKit.CreatePrimaryButton(text, minHeight: 28f, fontSize: 11);
        btn.TooltipText = offer.Tooltip;
        btn.Pressed += equip;
        return btn;
    }
}
