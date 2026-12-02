using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Deck;

/// <summary>
/// GameApp's part in the deck viewer's golden. It places the drawer as GameApp does (see <see cref="ScreenPlacement"/>),
/// holds the run and the player's progression, opens the drawer on the run as GameApp's OpenDeckViewer does, and
/// answers the drawer as GameApp does: closing hides it, the armory's operations redraw it once the run has taken them,
/// and a cosmetic request dresses the commander through <see cref="CosmeticRequest"/> and redraws the open drawer.
/// </summary>
internal sealed class DeckStage
{
    private readonly DeckViewerOverlay _drawer;
    private readonly MetaProgression _meta;
    private readonly IContentCatalog _catalog;

    /// <param name="scene">The golden scene, which the stand-in for GameApp is added to.</param>
    /// <param name="drawer">The deck viewer, added to the stand-in as GameApp adds it.</param>
    /// <param name="run">The run the drawer shows.</param>
    /// <param name="meta">The player's progression, which owns the cosmetics the drawer shows.</param>
    /// <param name="catalog">The game's content.</param>
    public DeckStage(Node scene, DeckViewerOverlay drawer, RunSession run, MetaProgression meta, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(drawer);
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        _drawer = drawer;
        Run = run;
        _meta = meta;
        _catalog = catalog;
        ScreenPlacement.Place(scene, drawer);
    }

    /// <summary>The run the drawer shows.</summary>
    public RunSession Run { get; }

    /// <summary>GameApp's OpenDeckViewer: shows the drawer drawn from the run as it now stands.</summary>
    public void Open() => Show(Run.GetSnapshot());

    /// <summary>Shows the drawer a snapshot the golden made, the way opening it shows a real one.</summary>
    public void Show(RunSnapshot snapshot) => _drawer.ShowDeck(snapshot, _catalog, _meta.GetSnapshot().Cosmetics);

    /// <summary>GameApp's answer to the drawer's close request: it hides the drawer.</summary>
    public void Close() => _drawer.Visible = false;

    /// <summary>GameApp's answer to the armory's operations: the drawer is redrawn once the run has taken the operation.</summary>
    public void RedrawWhenTaken(RunOperationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        if (result.Succeeded)
        {
            Open();
        }
    }

    /// <summary>GameApp's answer to a cosmetic request: the commander is dressed, and the drawer redrawn while it shows.</summary>
    public void Dress(CommanderDefId commander, CosmeticSlot slot, CosmeticDefId? cosmetic)
    {
        CosmeticRequest.Apply(_meta, _catalog, commander, slot, cosmetic);
        if (_drawer.Visible)
        {
            Open();
        }
    }
}
