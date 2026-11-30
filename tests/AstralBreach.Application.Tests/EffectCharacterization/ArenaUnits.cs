using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Synthetic units for the effect arena. They carry no abilities or triggers, so the only effects that run are
/// the one under test and whatever real content it cascades into. A unit without traits gets null traits, as the
/// content loader produces.
/// </summary>
internal static class ArenaUnits
{
    public static readonly EncounterDefId EncounterId = new("zz_fx_arena");
    public static readonly UnitDefId Commander = new("zz_fx_commander");
    public static readonly UnitDefId Adept = new("zz_fx_adept");
    public static readonly UnitDefId Smith = new("zz_fx_smith");
    public static readonly UnitDefId Banner = new("zz_fx_banner");
    public static readonly UnitDefId Frail = new("zz_fx_frail");
    public static readonly UnitDefId Brute = new("zz_fx_brute");
    public static readonly UnitDefId Warden = new("zz_fx_warden");
    public static readonly UnitDefId Sentinel = new("zz_fx_sentinel");

    /// <summary>
    /// As many distinct units as a synergy's top tier needs (<see cref="TraitSynergyService.Tier2Threshold"/>),
    /// each carrying every trait, so every trait synergy reaches its top tier at once.
    /// </summary>
    public static IReadOnlyList<UnitDefId> Adherents => [new("zz_fx_adherent_a"), new("zz_fx_adherent_b"), new("zz_fx_adherent_c"), new("zz_fx_adherent_d")];

    /// <summary>The real construct that forge effects build or reinforce.</summary>
    public static readonly UnitDefId Construct = new("forge_colossus_construct");

    public static void AddTo(SyntheticContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        Add(catalog, Commander, UnitClass.Commander, MovementArchetype.Bulwark, new UnitStats(100, 6, 8, 1.0, 2, 0, 0.0, 0.0, 1.5, 0.0, 1, 10));
        Add(catalog, Adept, UnitClass.Champion, MovementArchetype.Skirmisher, new UnitStats(60, 8, 10, 1.0, 1, 100, 0.0, 0.1, 1.5, 0.05, 2, 10));
        Add(catalog, Smith, UnitClass.Champion, MovementArchetype.Bulwark, new UnitStats(70, 6, 4, 0.8, 3, 50, 0.0, 0.0, 1.5, 0.0, 1, 12), UnitTrait.Forge);
        Add(catalog, Banner, UnitClass.Banner, MovementArchetype.Anchor, new UnitStats(40, 0, 0, 0.0, 0, 0, 0.0, 0.0, 1.5, 0.0, 0, 0));
        Add(catalog, Frail, UnitClass.Swarm, MovementArchetype.Swarm, new UnitStats(30, 4, 2, 1.2, 0, 40, 0.0, 0.0, 1.5, 0.0, 1, 8));
        Add(catalog, Brute, UnitClass.Champion, MovementArchetype.Vanguard, new UnitStats(90, 9, 0, 0.9, 4, 60, 0.0, 0.0, 1.5, 0.0, 1, 10));
        Add(catalog, Warden, UnitClass.Boss, MovementArchetype.Anchor, new UnitStats(300, 12, 10, 0.7, 5, 100, 0.0, 0.0, 1.5, 0.0, 2, 0));
        Add(catalog, Sentinel, UnitClass.Champion, MovementArchetype.Anchor, new UnitStats(100, 5, 0, 0.8, 0, 0, 0.0, 0.0, 1.5, 0.0, 1, 0));
        foreach (UnitDefId adherent in Adherents)
        {
            Add(catalog, adherent, UnitClass.Champion, MovementArchetype.Vanguard, new UnitStats(50, 7, 6, 1.0, 1, 0, 0.0, 0.0, 1.5, 0.0, 1, 10), Enum.GetValues<UnitTrait>());
        }

        catalog.Put(new EncounterDefinition(EncounterId, "Effect arena", false, []));
    }

    private static void Add(SyntheticContentCatalog catalog, UnitDefId id, UnitClass unitClass, MovementArchetype movement, UnitStats stats, params UnitTrait[] traits)
    {
        var definition = new UnitDefinition(
            Id: id,
            Name: id.Value,
            UnitClass: unitClass,
            MovementArchetype: movement,
            TargetingPriority: TargetingPriority.Nearest,
            BaseStats: stats,
            Reforming: false,
            Traits: traits.Length > 0 ? traits : null, InnateTriggers: []);
        catalog.PutUnderKey(id, definition);
    }
}
