using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>The REQUISITION CARD tab's page: the schematics on offer side by side, or a line saying there are none.</summary>
internal sealed class ArmoryRequisitionPage
{
    private readonly ArtLibrary _art;
    private readonly Action<CardDefId> _draft;
    private readonly Label _empty;
    private readonly HBoxContainer _row;

    /// <summary>
    /// Adds the page to <paramref name="workspace"/> as the REQUISITION CARD tab's. A schematic's DRAFT SCHEMATIC calls
    /// <paramref name="draft"/> with the card's id.
    /// </summary>
    public ArmoryRequisitionPage(ArtLibrary art, Control workspace, SegmentedTabs<ArmoryTab> tabs, Action<CardDefId> draft)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(draft);
        _draft = draft;
        (VBoxContainer page, _empty) = ArmoryTabPage.Create(
            workspace,
            tabs,
            ArmoryTab.RequisitionCard,
            "HIGH-TIER SCHEMATICS — DRAFT ONE INTO YOUR DECK",
            "No tactical schematics available for requisition.");
        _row = ArmoryTabPage.AddCenteredRow(page, separation: 14);
    }

    /// <summary>Replaces the schematics on show with <paramref name="requisitions"/>.</summary>
    public void Show(IReadOnlyList<ArmoryRequisitionModel> requisitions)
    {
        ArgumentNullException.ThrowIfNull(requisitions);
        NodeChildren.Clear(_row);
        _empty.Visible = requisitions.Count == 0;
        foreach (ArmoryRequisitionModel offer in requisitions)
        {
            _row.AddChild(ArmoryRequisitionTile.Build(_art, offer, () => _draft(offer.Id)));
        }
    }
}
