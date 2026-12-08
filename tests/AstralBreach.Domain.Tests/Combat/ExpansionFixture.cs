using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.ExpansionContent;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>Builds the Expansion mechanics battles and records every event they dispatch.</summary>
internal sealed class ExpansionFixture
{
    public RecordingEventListener Events { get; } = new();

    public BattleAggregate CreateBattle(IEnumerable<CardInstance> cards, EncounterDefinition? encounter = null) =>
        TestBattle.Create(new TestBattleSpec
        {
            UnitCatalog = CreateUnitCatalog(),
            CommanderDefId = ExpansionContent.CommanderDefId,
            Encounter = encounter ?? new EncounterDefinition(
            new EncounterDefId("enc_expansion_test"),
            "Expansion Test",
            [new EnemySpawnSpec(EnemyDummyDefId, 6, 3, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Standard7x6),
            Cards = cards,
            AugmentCatalog = CreateAugmentCatalog(),
            Seed = 20260707UL,
            Listener = Events
        });
}
