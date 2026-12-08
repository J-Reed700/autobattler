using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Systems;

/// <summary>Builds the battles and services the Systems tests drive; a spec names only what it changes.</summary>
internal static class SystemsBattle
{
    public static BattleAggregate Create(SystemsBattleSpec? spec = null)
    {
        spec ??= new SystemsBattleSpec();
        return TestBattle.Create(new TestBattleSpec
        {
            UnitCatalog = spec.UnitCatalog ?? SystemsContent.BaseUnitCatalog(),
            CommanderDefId = SystemsContent.CommanderUnitId,
            Encounter = spec.Encounter ?? SystemsContent.EnemiesAt("enc_test", (5, 2)),
            Cards = spec.Cards?.ToList() ?? FillerCards(),
            AugmentCatalog = spec.AugmentCatalog,
            Relics = spec.Relics,
            CommanderStartingHp = spec.CommanderStartingHp,
            CommanderItems = spec.CommanderItems,
            Seed = spec.Seed
        });
    }

    public static CardPlayService CardPlay() => new(new EffectExecutor());

    public static CombatTickService TickService() =>
        new(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor());

    private static List<CardInstance> FillerCards() => Enumerable.Range(1, 12)
        .Select(i => CardInstance.Unmodified(
            new CardInstanceId(i),
            new CardDefinition(new CardDefId($"card_filler_{i}"), $"Filler {i}", "Order", FactionTags.Neutral, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None))))
        .ToList();
}
