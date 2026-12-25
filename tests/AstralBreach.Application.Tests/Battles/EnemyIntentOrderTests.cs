using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Battles;

/// <summary>
/// The forecast lists the enemies' intents in id order, and hands each enemy's targeting its allies in id order, as
/// the combat tick does.
/// </summary>
public sealed class EnemyIntentOrderTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void IntentsAndTheAlliesHandedToTargetingComeInIdOrder()
    {
        BattleAggregate battle = SkirmishBattle();
        var targeting = new RecordingTargeting();
        var builder = new BattleSnapshotBuilder(battle, targeting, _catalog.Units, _catalog.Augments);

        BattleSnapshot snapshot = builder.Build(TacticalMode());

        List<UnitId> enemyIds = [.. battle.GetAliveUnits(Faction.Enemy).Select(unit => unit.Id).Order()];
        Assert.True(enemyIds.Count >= 3, "The encounter opens with at least three enemies, so an order shows.");
        Assert.NotNull(snapshot.Forecast.EnemyIntents);
        Assert.Equal(enemyIds, snapshot.Forecast.EnemyIntents.Select(intent => intent.EnemyUnitId));
        Assert.Equal(enemyIds, targeting.Calls.Select(call => call.ActorId));
        Assert.All(targeting.Calls, call => Assert.Equal(enemyIds.Where(id => id != call.ActorId), call.AllyIds));
    }

    private BattleAggregate SkirmishBattle()
    {
        var rng = new DeterministicRng(23UL);
        EncounterDefinition encounter = _catalog.GetEncounter(TestHelpers.SkirmishEncounterId);
        UnitDefinition vaelis = _catalog.GetUnit(TestHelpers.CommanderVaelisId);
        return new BattleAggregate(
            new BattleServices(new BattlefieldGrid(encounter.BoardLayout), new DeckAggregate([], rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, BreachDepth: 0, SectorModifier.None),
                new BattleCommander(vaelis, vaelis.BaseStats.MaxHp, null, []),
                Relics: [],
                _catalog.Units,
                _catalog.Augments));
    }

    private static TacticalPulseModeController TacticalMode()
    {
        var effects = new EffectExecutor();
        return new TacticalPulseModeController(
            new CardPlayService(effects),
            new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), effects),
            BattleAggregate.DefaultPulseDurationTicks);
    }

    /// <summary>The real targeting, noting for each call the actor and the ids of the allies it was handed, in order.</summary>
    private sealed class RecordingTargeting : ITargetingPolicy
    {
        private readonly TargetingPolicyResolver _resolver = new();

        public List<(UnitId ActorId, List<UnitId> AllyIds)> Calls { get; } = [];

        public TargetSelection? SelectTarget(TargetingContext context)
        {
            Calls.Add((context.Actor.Unit.Id, [.. context.Allies.Select(ally => ally.Unit.Id)]));
            return _resolver.SelectTarget(context);
        }
    }
}
