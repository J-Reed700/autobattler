using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// A standee of each rim color a unit's look picks, stood beside the battle's units: first the colors its class,
/// faction, hero flag and traits pick, then those the words of its id pick when it has no trait to go by.
/// </summary>
internal sealed class BoardRimColors
{
    /// <summary>The first id of the units whose rim only the words of their ids pick.</summary>
    public const int FirstNamedId = 320;

    // Ids above the showcase's.
    private const int FirstId = 300;

    private readonly BoardStage _stage;

    public BoardRimColors(BoardStage stage)
    {
        _stage = stage;
    }

    /// <summary>Units with no traits, each picking its rim by the words of its id; an id no content unit has shows no portrait.</summary>
    public static IReadOnlyList<BoardGalleryUnit> Named() =>
    [
        .. new[]
        {
            "forge_anvil_smith", "commander_solarius", "eclipse_sun_acolyte", "commander_selene", "seraphina_solar_vanguard",
            "gallery_umbral_wraith", "kinetic_ram_trooper", "commander_varek", "gallery_vector_skiff", "chrono_warden",
            "commander_vexia", "temporal_executioner", "rift_obelisk", "ossuary_behemoth", "blight_spitter",
            "plague_harvester", "chitin_reaver", "void_leech", "nanite_wisp", "GALLERY_NANITE_HUSK",
        }.Select(BoardGalleryUnit.Named),
    ];

    public IEnumerable<GoldenCue> Play()
    {
        var gallery = new BoardGallery(_stage.Snapshot);
        _stage.Bind(gallery.With(FirstId, ByProfile()));
        yield return GoldenCue.Checkpoint("rim colors picked by class, faction, hero flag and traits");
        _stage.Bind(gallery.With(FirstNamedId, Named()));
        yield return GoldenCue.Checkpoint("rim colors picked by the words of an id");
    }

    // A boss or commander on either side, an enemy hero, a hero with a trait, each trait with a color, traits in
    // either order with and without a color, no traits at all, and classes whose rim an id's words can override.
    private static List<BoardGalleryUnit> ByProfile() =>
    [
        new("forge_colossus", UnitClass.Boss, Faction.Player, [UnitTrait.Forge]),
        new("commander_vaelis", UnitClass.Commander, Faction.Enemy, []),
        new("eclipse_astral_oracle", UnitClass.Champion, Faction.Enemy, [UnitTrait.Eclipse]) { IsHero = true },
        new("seraphina_solar_vanguard", UnitClass.Champion, Faction.Player, [UnitTrait.Forge]) { IsHero = true },
        new("forge_anvil_smith", UnitClass.Champion, Faction.Player, [UnitTrait.Forge]),
        new("eclipse_sun_acolyte", UnitClass.Champion, Faction.Player, [UnitTrait.Eclipse]),
        new("kinetic_ram_trooper", UnitClass.Champion, Faction.Player, [UnitTrait.Kinetic]),
        new("chrono_warden", UnitClass.Champion, Faction.Player, [UnitTrait.Chrono]),
        new("chitin_reaver", UnitClass.Champion, Faction.Player, [UnitTrait.Swarm]),
        new("blight_spitter", UnitClass.Champion, Faction.Player, [UnitTrait.Blight]),
        new("flux_battery", UnitClass.Champion, Faction.Player, [UnitTrait.Flux, UnitTrait.Chrono]),
        new("breach_trooper", UnitClass.Champion, Faction.Player, [UnitTrait.Eclipse, UnitTrait.Forge]),
        new("breach_trooper", UnitClass.Champion, Faction.Player, [UnitTrait.Aegis, UnitTrait.Flux, UnitTrait.Reaper]),
        new("breach_trooper", UnitClass.Champion, Faction.Player, Traits: null),
        new("rift_hound", UnitClass.Swarm, Faction.Player, []),
        new("forge_ember_drone", UnitClass.Swarm, Faction.Player, []),
        new("ossuary_mire_totem", UnitClass.Banner, Faction.Player, []),
        new("hardlight_pylon", UnitClass.Banner, Faction.Player, []),
    ];
}
