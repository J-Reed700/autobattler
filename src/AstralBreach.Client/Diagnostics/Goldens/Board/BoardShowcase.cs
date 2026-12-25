using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;
using System.Collections.Frozen;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The seeded battle's snapshot with content units it never fields added beside its own: legendary heroes, a weapon of
/// every kind the board draws, every promotion tier, every status, a freeze and a shield.
/// </summary>
internal sealed class BoardShowcase
{
    /// <summary>A legendary hero with the Eclipse trait, frozen, shielded and under every status.</summary>
    public const string Oracle = "eclipse_astral_oracle";

    /// <summary>A legendary hero whose ossuary weapon fires bio bolts, standing next to the boss.</summary>
    public const string Sovereign = "morthos_ossuary_sovereign";

    /// <summary>A Kinetic unit, whose weapon fires needle bolts, promoted past the highest tier the stars show.</summary>
    public const string KineticDrone = "kinetic_thruster_drone";

    /// <summary>A unit whose weapon fires bio bolts, with a status that has run out of stacks.</summary>
    public const string BoneDrone = "bone_drone";

    /// <summary>A unit whose weapon fires chrono beams.</summary>
    public const string Archon = "chronos4_temporal_archon";

    /// <summary>An enemy swarm unit, whose weapon fires needle bolts.</summary>
    public const string Hound = "rift_hound";

    /// <summary>A unit with none of the weapon traits, whose weapon its id names solar.</summary>
    public const string Vanguard = "seraphina_solar_vanguard";

    /// <summary>A unit whose id names no weapon, so it fires the player's plain beam.</summary>
    public const string Brawler = "neutral_scrap_brawler";

    /// <summary>An enemy boss with none of the weapon traits, whose weapon its id names forge.</summary>
    public const string Colossus = "forge_colossus";

    /// <summary>An enemy boss whose id names no weapon, so it fires the boss's plain beam.</summary>
    public const string Warden = "obsidian_warden";

    /// <summary>A unit id no unit has, for events about a unit the board doesn't show.</summary>
    public static readonly UnitId UnknownUnit = new(900);

    // Ids above any the seeded battle hands out.
    private const int FirstId = 100;

    private static readonly FrozenDictionary<StatusType, int> NoStatuses = FrozenDictionary<StatusType, int>.Empty;

    private readonly IContentCatalog _catalog;
    private readonly List<UnitSnapshot> _units;
    private int _nextId = FirstId;

    public BoardShowcase(IContentCatalog catalog, BattleSession session)
    {
        _catalog = catalog;
        Board = session.Board;
        BattleSnapshot battle = session.GetSnapshot();
        _units = [.. battle.Battlefield.Units];
        UnitSnapshot boss = BoardHexes.Unit(battle, "boss", u => u.Profile.UnitClass == UnitClass.Boss);
        Add(Oracle, Faction.Player, 3, new UnitConditionSnapshot(60, 30, 40.0, IsFrozen: true, EveryStatus(), CanReposition: false, BossPhase: null));
        Add(Sovereign, Faction.Player, 2, Healthy(), hex => hex.DistanceTo(boss.Position) == 1);
        Add(KineticDrone, Faction.Player, 5, Healthy());
        Add(BoneDrone, Faction.Player, 1, Healthy() with { Statuses = new Dictionary<StatusType, int> { [StatusType.Blight] = 0 } });
        Add(Archon, Faction.Player, 1, Healthy() with { Mana = 30.0 });
        Add(Hound, Faction.Enemy, 1, Healthy() with { CurrentHp = 20 });
        Add(Vanguard, Faction.Player, 1, Healthy());
        Add(Brawler, Faction.Player, 1, Healthy());
        Add(Colossus, Faction.Enemy, 1, Healthy());
        Add(Warden, Faction.Enemy, 1, Healthy());
        Snapshot = battle with { Battlefield = battle.Battlefield with { Units = _units } };
    }

    /// <summary>The board of the battle the showcase stands its units on.</summary>
    public BattleBoardSnapshot Board { get; }

    /// <summary>The battle's snapshot with the showcase units added.</summary>
    public BattleSnapshot Snapshot { get; }

    /// <summary>The player's commander on the showcase battlefield.</summary>
    public UnitSnapshot Commander => BoardHexes.Commander(Snapshot);

    /// <summary>The first unit of the content unit <paramref name="defId"/> on the showcase battlefield.</summary>
    public UnitSnapshot Unit(string defId) => BoardHexes.Unit(Snapshot, defId, u => u.Profile.DefId.Value == defId);

    /// <summary>The first unit on the showcase battlefield that satisfies <paramref name="match"/>.</summary>
    public UnitSnapshot Unit(string what, Func<UnitSnapshot, bool> match) => BoardHexes.Unit(Snapshot, what, match);

    private static UnitConditionSnapshot Healthy() => new(80, 0, 0.0, IsFrozen: false, NoStatuses, CanReposition: false, BossPhase: null);

    private static Dictionary<StatusType, int> EveryStatus() =>
        Enum.GetValues<StatusType>().ToDictionary(status => status, StatusStackCount);

    private static int StatusStackCount(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => 1,
        StatusType.RiftBleed => 2,
        StatusType.Stasis => 3,
        StatusType.Overload => 4,
        StatusType.Blight => 5,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unsupported status type.")
    };

    private void Add(string defId, Faction faction, int tier, UnitConditionSnapshot condition) =>
        Add(defId, faction, tier, condition, hex => Board.IsInStartingZone(faction, hex));

    private void Add(string defId, Faction faction, int tier, UnitConditionSnapshot condition, Func<HexCoord, bool> where)
    {
        UnitDefinition definition = _catalog.Units[new UnitDefId(defId)];
        UnitProfile profile = definition.Profile;
        UnitStats stats = definition.BaseStats;
        HexCoord position = BoardHexes.FirstOn(Board, $"open hex for {defId}", hex => where(hex) && _units.All(u => u.Position != hex));
        _units.Add(new UnitSnapshot(
            new UnitId(_nextId++),
            faction,
            position,
            new UnitProfileSnapshot(definition.Id, definition.Name, profile.UnitClass, new UnitBehaviorSnapshot(profile.MovementArchetype, profile.TargetingPriority, definition.Kit.ActiveAbility), profile.Traits, profile.IsLegendaryHero, new UnitLookSnapshot(profile.Footprint, profile.WeaponVfx!.Value)),
            condition,
            new UnitStatsSnapshot(
                stats.MaxHp,
                stats.Mana.Max,
                stats.Offense.Attack,
                stats.Offense.Flux,
                stats.Armor,
                ThornsDamage: 0,
                new UnitStrikeSnapshot(stats.Range, stats.Offense.Haste)),
            new UnitLoadoutSnapshot(
                tier,
                UnlockedTierBonuses: UnlockedTierBonuses.None,
                new UnitTierBaselineSnapshot(stats.Offense.Attack, stats.Offense.Flux, stats.Armor, stats.Range, stats.Offense.Haste),
                AttachedAugments: [],
                EquippedItemIds: [],
                ShownPromotion: PromotionTiers.StageOf(tier))));
    }
}
