using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The rim color gallery's standees shown a changed unit where they stand: grown to every size and back, made player
/// commanders, which wear the commander's cosmetics, then turned enemy or champion with the cosmetics still on, given a
/// new portrait or none, statuses and a shield past what the look shows, and no HP.
/// </summary>
internal sealed class BoardStandeeChanges
{
    private readonly BoardStage _stage;

    public BoardStandeeChanges(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        var gallery = new BoardGallery(_stage.Snapshot);
        IReadOnlyList<BoardGalleryUnit> named = BoardRimColors.Named();
        _stage.Bind(gallery.With(BoardRimColors.FirstNamedId, Grown(named)));
        yield return GoldenCue.Checkpoint("standees grown, made commanders, given new portraits and past the look's limits");
        _stage.Bind(gallery.With(BoardRimColors.FirstNamedId, ShrunkBack(named)));
        yield return GoldenCue.Checkpoint("standees shrunk back, and commanders turned enemy or champion with their cosmetics on");
    }

    // The named units' first standees changed: up a size tier each way a unit grows, player commanders large, apex and
    // a hero, a portrait gained and one lost, statuses and a shield past where the look stops, and no HP.
    private static List<BoardGalleryUnit> Grown(IReadOnlyList<BoardGalleryUnit> named) =>
    [
        named[0] with { Tier = 3 },
        named[1] with { IsHero = true },
        named[2] with { Class = UnitClass.Commander, Tier = 3 },
        named[3] with { Class = UnitClass.Boss, Tier = 3 },
        named[4] with { Class = UnitClass.Commander, IsHero = true },
        named[5] with { DefId = "aegis_bulwark" },
        named[6] with { DefId = "gallery_unportrayed_trooper" },
        named[7] with
        {
            Shield = 200,
            Statuses = new Dictionary<StatusType, int>
            {
                [StatusType.Blight] = 9,
                [StatusType.PlasmaBurn] = 9,
                [StatusType.RiftBleed] = 9,
                [StatusType.Overload] = 9,
            },
        },
        named[8] with { MaxHp = 0, Shield = 10 },
    ];

    // The grown standees back to the smallest size, the commanders that kept the commander's cosmetics turned enemy
    // and champion.
    private static List<BoardGalleryUnit> ShrunkBack(IReadOnlyList<BoardGalleryUnit> named) =>
    [
        named[0],
        named[1],
        named[2] with { Class = UnitClass.Commander, Faction = Faction.Enemy },
        named[3],
        named[4],
    ];
}
