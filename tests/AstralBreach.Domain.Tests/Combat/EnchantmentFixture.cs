using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.EnchantmentContent;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>Builds the enchantment and Ossuary battles and records every event they dispatch.</summary>
internal sealed class EnchantmentFixture
{
    public RecordingEventListener Events { get; } = new();

    public static Unit UnitAt(BattleAggregate battle, int col, int row) =>
        battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(col, row))!.Value)!;

    public BattleAggregate CreateBattle(IEnumerable<CardInstance> cards, EncounterDefinition? encounter = null) =>
        TestBattle.Create(new TestBattleSpec
        {
            UnitCatalog = CreateUnitCatalog(),
            CommanderDefId = EnchantmentContent.CommanderDefId,
            Encounter = encounter ?? new EncounterDefinition(
            new EncounterDefId("enc_test"),
            "Test Encounter",
            [new EnemySpawnSpec(EnemyGruntDefId, 6, 3, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Standard7x6),
            Cards = cards,
            AugmentCatalog = CreateAugmentCatalog(),
            Seed = 12345UL,
            Listener = Events
        });
}
