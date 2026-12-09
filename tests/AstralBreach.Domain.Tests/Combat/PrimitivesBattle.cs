using System.Collections.Immutable;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>A small battle for the boss-mechanics tests: a plain commander, trooper, broodling, egg and a colossal boss.</summary>
internal static class PrimitivesBattle
{
    public static readonly UnitDefId CmdId = new("prim_cmd");
    public static readonly UnitDefId TrooperId = new("prim_trooper");
    public static readonly UnitDefId BroodlingId = new("prim_broodling");
    public static readonly UnitDefId EggId = new("prim_egg");
    public static readonly UnitDefId BossId = new("prim_boss");

    public static Unit DeployPlayer(BattleAggregate battle, UnitDefId defId, HexCoord hex) =>
        battle.TryDeployUnitFromCard(defId, Faction.Player, hex, new CardInstanceId(50), DeployedCardLoadouts.Plain)
        ?? throw new InvalidOperationException($"Could not deploy at {hex}.");

    public static BattleAggregate BuildBattle(
        IReadOnlyList<EnemySpawnSpec> spawns,
        BattlefieldLayout layout,
        out RecordingEventListener events,
        TriggerDefinition? eggTrigger = null,
        IReadOnlyList<RelicDefinition>? relics = null)
    {
        UnitDefinition cmd = PlainUnit(CmdId, UnitClass.Commander, maxHp: 300);
        UnitDefinition trooper = PlainUnit(TrooperId, UnitClass.Champion, maxHp: 120);
        UnitDefinition broodling = PlainUnit(BroodlingId, UnitClass.Champion, maxHp: 60);
        UnitDefinition egg = PlainUnit(EggId, UnitClass.Champion, maxHp: 80, innate: eggTrigger is null ? [] : [eggTrigger]);
        UnitDefinition boss = PlainUnit(BossId, UnitClass.Boss, maxHp: 500, footprint: UnitFootprint.ColossalDiamond);

        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_prim"),
            "Primitives Test",
            spawns,
            layout,
            spawns.Any(s => s.UnitDefId == BossId) ? EncounterTier.Boss : EncounterTier.Skirmish);

        var bus = new SynchronousDomainEventBus();
        events = RecordingEventListener.AttachTo(bus);
        var rng = new DeterministicRng(11);
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(layout), new DeckAggregate([], rng), bus, rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, 0, SectorModifier.None),
                new BattleCommander(cmd, 300, 300, []),
                relics ?? [],
                new Dictionary<UnitDefId, UnitDefinition>
                {
                    [cmd.Id] = cmd,
                    [trooper.Id] = trooper,
                    [broodling.Id] = broodling,
                    [egg.Id] = egg,
                    [boss.Id] = boss
                },
                new Dictionary<AugmentDefId, TriggerDefinition>()));
    }

    public static UnitDefinition PlainUnit(
        UnitDefId id,
        UnitClass unitClass,
        int maxHp,
        UnitFootprint footprint = UnitFootprint.Single,
        IReadOnlyList<TriggerDefinition>? innate = null,
        ImmutableArray<UnitTrait> traits = default) =>
        new(
            id,
            id.Value,
            new UnitProfile(unitClass, MovementArchetype.Vanguard, TargetingPriority.Nearest, traits.IsDefault ? [] : traits, Footprint: footprint),
            new UnitStats(maxHp, new UnitOffense(15, 10, 1.0, 0.0, 1.5), 0, new UnitMana(100, 0), 0.0, 1, 5),
            Reforming: false,
            new UnitKit(InnateTriggers: innate ?? []));
}
