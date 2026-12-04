using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The rim color gallery's standees shown a changed unit where they stand: grown to every size and back, one made the
/// player's commander, which wears the commander's cosmetics, given a new portrait or none, statuses and a shield past
/// what the look shows, and no HP.
/// </summary>
internal sealed class BoardStandeeChanges
{
    // A battle fields one commander, the player's, which wears the commander's cosmetics: the third of the named units.
    private const int CommanderIndex = 2;

    private readonly BoardStage _stage;

    public BoardStandeeChanges(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        var gallery = new BoardGallery(_stage.Snapshot);
        IReadOnlyList<BoardGalleryUnit> named = BoardRimColors.Named();
        _stage.Bind(gallery.WithCommander(BoardRimColors.FirstNamedId, Grown(named), CommanderIndex));
        yield return GoldenCue.Checkpoint("standees grown, one made the commander, given new portraits and past the look's limits");
        _stage.Bind(gallery.WithCommander(BoardRimColors.FirstNamedId, ShrunkBack(named), CommanderIndex));
        yield return GoldenCue.Checkpoint("standees shrunk back, with the commander still in its cosmetics");
    }

    // The named units' first standees changed: up a size tier each way a unit grows, player commanders large, apex and
    // a hero, a portrait gained and one lost, statuses and a shield past where the look stops, and no HP.
    private static List<BoardGalleryUnit> Grown(IReadOnlyList<BoardGalleryUnit> named) =>
    [
        named[0] with { Tier = 3 },
        named[1] with { IsHero = true },
        named[2] with { Class = UnitClass.Commander, Tier = 3 },
        named[3] with { Class = UnitClass.Boss, Tier = 3 },
        named[4] with { IsHero = true },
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

    // The grown standees back to the smallest size, the commander still the commander.
    private static List<BoardGalleryUnit> ShrunkBack(IReadOnlyList<BoardGalleryUnit> named) =>
    [
        named[0],
        named[1],
        named[2] with { Class = UnitClass.Commander },
        named[3],
        named[4],
    ];
}
