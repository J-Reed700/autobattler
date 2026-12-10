using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The floor under enemy variety: content can grow past it, but a later edit that quietly collapses the roster into a
/// few repeated fights fails here.
/// </summary>
public sealed class EnemyVarietyFloorTests
{
    private const int SkirmishesPerAct = 14;

    [Theory]
    [InlineData(1, EncounterTier.Skirmish, 12)]
    [InlineData(2, EncounterTier.Skirmish, 12)]
    [InlineData(3, EncounterTier.Skirmish, 12)]
    [InlineData(1, EncounterTier.Elite, 14)]
    [InlineData(2, EncounterTier.Elite, 14)]
    [InlineData(3, EncounterTier.Elite, 14)]
    [InlineData(1, EncounterTier.Boss, 10)]
    [InlineData(2, EncounterTier.Boss, 10)]
    [InlineData(3, EncounterTier.Boss, 10)]
    public void EachActAndTierFieldsManyDistinctEnemyTypes(int act, EncounterTier tier, int minimum)
    {
        List<EncounterDefinition> pool = PoolOf(ShippedContent.Catalog, act, tier);

        int types = pool.SelectMany(encounter => encounter.Spawns).Select(spawn => spawn.UnitDefId).Distinct().Count();
        Assert.True(types >= minimum, $"Act {act}'s {tier} fights use only {types} unit types.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void EachActsSkirmishPoolHoldsManyFights(int act)
    {
        int count = PoolOf(ShippedContent.Catalog, act, EncounterTier.Skirmish).Count;

        Assert.True(count >= SkirmishesPerAct, $"Act {act} has only {count} skirmishes.");
    }

    [Fact]
    public void NoTwoEncountersFieldTheSameComposition()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        IEnumerable<string[]> duplicates = catalog.Encounters.Values
            .GroupBy(encounter => string.Join(',', encounter.Spawns.Select(spawn => spawn.UnitDefId.Value).Order(StringComparer.Ordinal)))
            .Where(group => group.Count() > 1)
            .Select(group => group.Select(encounter => encounter.Id.Value).ToArray());

        Assert.Empty(duplicates);
    }

    [Fact]
    public void EveryEliteAndBossFightCarriesADoctrine()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        IEnumerable<string> bare = catalog.Encounters.Values
            .Where(encounter => encounter.Tier != EncounterTier.Skirmish && encounter.DoctrineId is null)
            .Select(encounter => encounter.Id.Value);

        Assert.Empty(bare);
    }

    [Fact]
    public void EveryDoctrineBearerSpawnsAtPulseOne()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        IEnumerable<string> late = catalog.Encounters.Values
            .Where(encounter => encounter.Spawns.Any(spawn => spawn.IsDoctrineBearer && spawn.SpawnPulse != 1))
            .Select(encounter => encounter.Id.Value);

        Assert.Empty(late);
    }

    [Fact]
    public void EveryEnemyOnlyUnitAppearsInAnEncounterOrIsSummoned()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        HashSet<UnitDefId> playable =
        [
            .. catalog.Cards.Values.Select(card => card.Play.DeployUnitDefId).OfType<UnitDefId>(),
            .. catalog.Cards.Values.SelectMany(static card => card.Play.ForgedConstructs()),
            .. catalog.Commanders.Values.Select(commander => commander.UnitDefId)
        ];
        HashSet<UnitDefId> reached =
        [
            .. catalog.Encounters.Values.SelectMany(encounter => encounter.Spawns).Select(spawn => spawn.UnitDefId),
            .. SummonedUnits(catalog),
            .. catalog.Units.Values.Where(unit => unit.Profile.SwarmSummonFor is not null).Select(unit => unit.Id),
        ];

        IEnumerable<string> unused = catalog.Units.Keys
            .Where(id => !playable.Contains(id) && !reached.Contains(id))
            .Select(id => id.Value);

        Assert.Empty(unused);
    }

    /// <summary>Every unit a unit ability or trigger summons.</summary>
    private static IEnumerable<UnitDefId> SummonedUnits(JsonContentCatalog catalog) =>
        catalog.Units.Values.Where(unit => unit.Kit.ActiveAbility is not null).SelectMany(unit => unit.Kit.ActiveAbility!.Effects)
            .Concat(catalog.Augments.Values.SelectMany(trigger => trigger.Reaction?.Effects ?? []))
            .SelectMany(step => step.Flatten())
            .OfType<SummonStep>()
            .Select(step => step.Unit);

    private static List<EncounterDefinition> PoolOf(JsonContentCatalog catalog, int act, EncounterTier tier) =>
        [.. catalog.Encounters.Values.Where(encounter => encounter.ActNumber == act && encounter.Tier == tier)];
}
