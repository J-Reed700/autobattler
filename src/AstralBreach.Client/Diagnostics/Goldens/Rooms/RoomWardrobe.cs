using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// GameApp's part in a room golden's cosmetics: the player's progression, which collected every trophy the run's
/// battles dropped, and the redraw GameApp's ShowMetaProgress gives the room's screen whenever the commander's dress
/// changes, from that screen or from any other.
/// </summary>
internal sealed class RoomWardrobe
{
    private readonly MetaProgression _meta;
    private readonly IContentCatalog _catalog;
    private readonly Action<HeroCosmeticsSnapshot> _redraw;

    /// <param name="meta">The player's progression.</param>
    /// <param name="catalog">The content the cosmetics come from.</param>
    /// <param name="redraw">The screen's redraw of the cosmetics, as ShowMetaProgress calls it.</param>
    public RoomWardrobe(MetaProgression meta, IContentCatalog catalog, Action<HeroCosmeticsSnapshot> redraw)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(redraw);
        _meta = meta;
        _catalog = catalog;
        _redraw = redraw;
    }

    /// <summary>The cosmetics the player owns and the commanders wear, as GameApp's HeroCosmetics reads them.</summary>
    public HeroCosmeticsSnapshot Cosmetics => _meta.GetSnapshot().Cosmetics;

    /// <summary>GameApp's answer to an equip request from any screen: the profile dresses the commander, then the redraw.</summary>
    public void Dress(CommanderDefId commander, CosmeticSlot slot, CosmeticDefId? cosmetic)
    {
        CosmeticRequest.Apply(_meta, _catalog, commander, slot, cosmetic);
        Redraw();
    }

    /// <summary>GameApp's ShowMetaProgress, as far as the screen hears of it: its cosmetics redrawn as the commander now wears them.</summary>
    public void Redraw() => _redraw(Cosmetics);
}
