using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>
/// The armory's built scene: its backdrop, the top bar, and the dossier holding the three tabs' pages. It shows what the
/// armory's state holds, and forwards the player's claims, replications and departure as the armory's signals.
/// </summary>
internal sealed class LiveArmoryRelay
{
    private readonly ArmoryRelayState _state;
    private readonly ArmoryTopBar _topBar;
    private readonly ArmoryGearPage _gear;
    private readonly ArmoryRequisitionPage _requisitions;
    private readonly ArmoryReplicatePage _replicate;

    /// <summary>Builds the armory's scene into <paramref name="armory"/>, on the DRAFT GEAR tab.</summary>
    public LiveArmoryRelay(ArtLibrary art, Control armory, ArmoryRelayState state, ArmoryRelaySignals signals)
    {
        ArgumentNullException.ThrowIfNull(armory);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _state = state;
        VBoxContainer outerCol = AddBackdropAndColumn(art, armory);

        _topBar = new ArmoryTopBar(signals.Leave);
        outerCol.AddChild(_topBar.Panel);

        var tabs = new SegmentedTabs<ArmoryTab>();
        Control workspace = ArmoryDossier.Create(outerCol, tabs);
        _gear = new ArmoryGearPage(art, workspace, tabs, signals.ClaimGear);
        _requisitions = new ArmoryRequisitionPage(art, workspace, tabs, signals.ClaimCard);
        _replicate = new ArmoryReplicatePage(workspace, tabs, signals.ReplicateCard);

        tabs.Select(ArmoryTab.DraftGear);
    }

    /// <summary>Shows what the state holds.</summary>
    public void Show()
    {
        ArmoryRelayModel armory = _state.Shown;
        _topBar.Show(_state.Run, armory.DeckCount);
        _gear.Show(armory.Gear);
        _requisitions.Show(armory.Requisitions);
        _replicate.Show(armory.Replicate);
    }

    // The screen's backdrop, and over it the column the top bar and the dossier stack in.
    private static VBoxContainer AddBackdropAndColumn(ArtLibrary art, Control armory)
    {
        armory.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        armory.MouseFilter = Control.MouseFilterEnum.Stop;

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            art,
            "bg_forge_camp",
            AstralPalette.VoidBg,
            scrimAlpha: 0.42f);
        armory.AddChild(backdrop);

        var outerCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        outerCol.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        outerCol.AddThemeConstantOverride("separation", 0);
        armory.AddChild(outerCol);
        return outerCol;
    }
}
