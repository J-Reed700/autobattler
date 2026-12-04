using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>The DRAFT GEAR tab's page: the gear modules on offer side by side, or a line saying there are none.</summary>
internal sealed class ArmoryGearPage
{
    private readonly ArtLibrary _art;
    private readonly Action<ItemDefId> _claim;
    private readonly Label _empty;
    private readonly HBoxContainer _row;

    /// <summary>
    /// Adds the page to <paramref name="workspace"/> as the DRAFT GEAR tab's. A module's CLAIM MODULE calls
    /// <paramref name="claim"/> with the module's id.
    /// </summary>
    public ArmoryGearPage(ArtLibrary art, Control workspace, SegmentedTabs<ArmoryTab> tabs, Action<ItemDefId> claim)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(claim);
        _claim = claim;
        (VBoxContainer page, _empty) = ArmoryTabPage.Create(
            workspace,
            tabs,
            ArmoryTab.DraftGear,
            "CYBERNETIC GEAR MODULES — CLAIM ONE TO STASH",
            "No Cybernetic Gear modules available at this Armory Relay.");
        _row = ArmoryTabPage.AddCenteredRow(page, separation: 18);
    }

    /// <summary>Replaces the modules on show with <paramref name="gear"/>.</summary>
    public void Show(IReadOnlyList<ArmoryGearModel> gear)
    {
        ArgumentNullException.ThrowIfNull(gear);
        NodeChildren.Clear(_row);
        _empty.Visible = gear.Count == 0;
        foreach (ArmoryGearModel module in gear)
        {
            _row.AddChild(ArmoryGearCard.Build(_art, module, () => _claim(module.Id)));
        }
    }
}
