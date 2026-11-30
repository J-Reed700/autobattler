using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Close calls a standee's look must get right: a gallery standee shown a hero, then an apex unit, which stands a size
/// smaller though both stand a size above a plain unit, then another apex unit, whose portrait it shows in place of the
/// first's; then the commander handed one cosmetic of each slot, last slot first, which its standee puts on in the
/// order handed, and the same cosmetics in slot order, which it keeps on as they are.
/// </summary>
internal sealed class BoardCloseCalls
{
    // Ids above the standee moves' gallery's.
    private const int FirstId = 370;

    private readonly BoardStage _stage;

    public BoardCloseCalls(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        var gallery = new BoardGallery(_stage.Snapshot);
        BoardGalleryUnit trooper = BoardGalleryUnit.Named("breach_trooper");
        _stage.BindAfresh(gallery.With(FirstId, [trooper with { IsHero = true }]));
        yield return GoldenCue.Checkpoint("the battle rebound with a reset beside a gallery standee shown a hero");
        _stage.Bind(gallery.With(FirstId, [trooper with { Tier = 3 }]));
        yield return GoldenCue.Checkpoint("the hero's standee shown an apex unit instead, a size smaller");
        _stage.Bind(gallery.With(FirstId, [BoardGalleryUnit.Named("railgunner") with { Tier = 3 }]));
        yield return GoldenCue.Checkpoint("the apex unit's standee shown another, with a portrait of its own");

        List<HeroCosmeticDefinition> onePerSlot = BoardOpening.OnePerSlot(_stage.Catalog);
        _stage.Board.SetPlayerCommanderCosmetics([.. Enumerable.Reverse(onePerSlot)]);
        yield return GoldenCue.Checkpoint("the commander handed one cosmetic of each slot, last slot first");
        _stage.Board.SetPlayerCommanderCosmetics(onePerSlot);
        yield return GoldenCue.Checkpoint("the commander handed the same cosmetics in slot order, which its standee keeps on");
    }
}
