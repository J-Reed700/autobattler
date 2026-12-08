using System.Collections.Immutable;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Synergies;

/// <summary>
/// Builds a battle in which each side may field a squad of different units that share one trait: the player's
/// deployed on its back column around the commander, the enemy's down the board's eastern edge. Beside the squads
/// stand each side's plain unit, which carries no trait: the commander on (0,3) and one enemy on (6,4), each on its
/// side's edge. Every unit is unarmoured, so a hit lands as dealt, and the catalog holds each side's Swarm summon.
/// </summary>
internal sealed class SquadBattle
{
    public static readonly UnitDefId PlainEnemyId = BattleBuilder.EnemyId;
    public static readonly UnitDefId MiteId = new("enemy_swarm_mite");
    public static readonly UnitDefId DroneId = new("bone_drone");

    private static readonly HexCoord PlainEnemyHex = HexCoord.FromOffset(6, 4);

    // The player's back column, but for the commander's (0,3); the enemy's squad stands on rows 0 to 3 of column 6.
    private static readonly ImmutableArray<HexCoord> PlayerSquadHexes =
        [HexCoord.FromOffset(0, 0), HexCoord.FromOffset(0, 1), HexCoord.FromOffset(0, 2), HexCoord.FromOffset(0, 4)];

    private readonly List<UnitDefId> _playerSquad = [];
    private readonly List<EnemySpawnSpec> _enemySpawns = [new(PlainEnemyId, 6, 4, StartingTier: PromotionTiers.Base)];

    public SquadBattle()
    {
        Builder
            .WithUnit(Unarmoured(BattleBuilder.CommanderId, "Net Commander").OfClass(UnitClass.Commander).Build())
            .WithUnit(Unarmoured(PlainEnemyId, "Net Enemy").Build())
            .WithUnit(Unarmoured(MiteId, "Net Mite").SummonedBySwarmOf(Faction.Enemy).Build())
            .WithUnit(Unarmoured(DroneId, "Net Drone").SummonedBySwarmOf(Faction.Player).Build());
        foreach (TriggerDefinition unlock in PromotionUnlocks.Inert())
        {
            Builder.WithAugment(unlock.Id, unlock);
        }
    }

    /// <summary>The battle's builder, for what a test sets besides the squads.</summary>
    public BattleBuilder Builder { get; } = new();

    /// <summary>Fields <paramref name="size"/> different <paramref name="trait"/> units, at most four, for <paramref name="side"/>.</summary>
    public SquadBattle WithSquad(Faction side, UnitTrait trait, int size)
    {
        for (int i = 0; i < size; i++)
        {
            UnitDefId id = new($"unit_net_{side}_{trait}_{i}".ToLowerInvariant());
            Builder.WithUnit(Unarmoured(id, $"Net {side} {trait} {i}").WithTraits(trait).Build());
            switch (side)
            {
                case Faction.Player:
                    _playerSquad.Add(id);
                    break;
                case Faction.Enemy:
                    _enemySpawns.Add(new EnemySpawnSpec(id, 6, i, StartingTier: PromotionTiers.Base));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(side), side, "A squad fights for the player or the enemy.");
            }
        }

        return this;
    }

    /// <summary>Opens the battle and deploys the player's squad.</summary>
    public FieldedSquads Build()
    {
        BattleAggregate battle = Builder.WithSpawns([.. _enemySpawns]).Build();
        var playerSquad = new List<Unit>();
        for (int i = 0; i < _playerSquad.Count; i++)
        {
            Unit? deployed = battle.TryDeployUnitFromCard(_playerSquad[i], Faction.Player, PlayerSquadHexes[i], new CardInstanceId(i + 1), DeployedCardLoadouts.Plain);
            playerSquad.Add(deployed ?? throw new InvalidOperationException($"{_playerSquad[i]} was not deployed."));
        }

        List<Unit> enemySquad = [.. battle.GetAliveUnits(Faction.Enemy).Where(enemy => enemy.Definition.Id != PlainEnemyId)];
        Unit plainEnemy = battle.GetAliveUnits(Faction.Enemy).Single(enemy => enemy.Definition.Id == PlainEnemyId);
        Assert.Equal(PlainEnemyHex, battle.Grid.GetUnitPosition(plainEnemy.Id));
        return new FieldedSquads(battle, playerSquad, enemySquad, plainEnemy);
    }

    private static UnitDefinitionBuilder Unarmoured(UnitDefId id, string name) =>
        new UnitDefinitionBuilder().Named(id, name).WithArmor(0);
}
