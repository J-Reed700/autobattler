namespace AstralBreach.Client.Presentation;

/// <summary>
/// Where a cosmetic stands for the commander a wardrobe dresses, which its card shows: the title screen's wardrobe
/// and the deck viewer's read it alike.
/// </summary>
public enum WardrobeWear
{
    /// <summary>Not unlocked yet: dimmed, with where it drops and no button.</summary>
    Locked,

    /// <summary>Unlocked and not worn: EQUIP puts it on.</summary>
    Owned,

    /// <summary>Worn by the commander: UNEQUIP empties its slot.</summary>
    Worn,
}
