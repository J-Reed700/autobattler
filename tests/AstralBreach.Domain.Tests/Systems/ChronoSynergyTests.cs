using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class ChronoSynergyTests
{
    private const int MaxTicksToFirstAttack = 15;

    private readonly CombatTickService _tickService = SystemsBattle.TickService();

    [Fact]
    public void ChronoTierOneRaisesTheAlliedHasteMultiplierByFifteenPercent()
    {
        (BattleAggregate battle, _, _) = DeployChronoPair();

        Assert.Equal(1, TraitSynergyService.GetTier(battle.SynergiesOf(Faction.Player).Active, UnitTrait.Chrono));
        Assert.Equal(1.15, battle.SynergiesOf(Faction.Player).HasteMultiplier, precision: 6);
    }

    [Fact]
    public void ChronoTierOneShortensTheAttackCooldownAfterTheOpeningAttack()
    {
        (BattleAggregate battle, UnitId u1, _) = DeployChronoPair();
        RecordingEventListener recorded = RecordingEventListener.AttachTo(battle.EventBus);

        int firstAttackTick = StepToFirstAttack(battle, recorded, u1);

        Assert.True(firstAttackTick > 0, "Expected attacker to execute opening basic attack.");

        // AttackCooldownTicks = 20 / (1.0 * 1.15) ≈ 17.3913 (faster than base 20.0).
        Assert.Equal(20.0 / 1.15, battle.GetUnit(u1)!.AttackCooldownTicks, precision: 4);
    }

    [Fact]
    public void ChronoTierOneLetsAnAttackerStrikeAgainWithinEighteenTicks()
    {
        (BattleAggregate battle, UnitId u1, UnitId u2) = DeployChronoPair();
        RecordingEventListener recorded = RecordingEventListener.AttachTo(battle.EventBus);
        StepToFirstAttack(battle, recorded, u1);

        // Advancing 18 ticks (< 20 base ticks) triggers a 2nd attack thanks to Chrono Tier 1 +15% Haste.
        for (int t = 0; t < 18; t++)
        {
            _tickService.StepTick(battle);
        }

        int attackCount = recorded.Events.OfType<AttackExecutedEvent>().Count(e => e.AttackerId == u1);
        Assert.Equal(2, attackCount);
        Assert.True(battle.GetUnit(u2)!.IsAlive);
    }

    private int StepToFirstAttack(BattleAggregate battle, RecordingEventListener recorded, UnitId attacker)
    {
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        for (int t = 1; t <= MaxTicksToFirstAttack; t++)
        {
            _tickService.StepTick(battle);
            if (recorded.Events.OfType<AttackExecutedEvent>().Any(e => e.AttackerId == attacker))
            {
                return t;
            }
        }

        return 0;
    }

    private static (BattleAggregate Battle, UnitId First, UnitId Second) DeployChronoPair()
    {
        var chronoUnit1Id = new UnitDefId("chrono_warden");
        var chronoUnit2Id = new UnitDefId("flux_siphon");
        UnitStats chronoStats = DefaultStats with { Mana = DefaultStats.Mana with { Max = 0 }, Range = 6 };
        Dictionary<UnitDefId, UnitDefinition> units = BaseUnitCatalog();
        units[chronoUnit1Id] = UnitDef(chronoUnit1Id, UnitClass.Champion, chronoStats, traits: [UnitTrait.Chrono]);
        units[chronoUnit2Id] = UnitDef(chronoUnit2Id, UnitClass.Champion, chronoStats, traits: [UnitTrait.Chrono]);

        CardDefinition c1 = DeployCard("c_chrono_1", chronoUnit1Id);
        CardDefinition c2 = DeployCard("c_chrono_2", chronoUnit2Id);
        BattleAggregate battle = SystemsBattle.Create(new()
        {
            Cards = [CardInstance.Unmodified(new CardInstanceId(1), c1), CardInstance.Unmodified(new CardInstanceId(2), c2)],
            UnitCatalog = units
        });
        battle.BeginCommandPhase();

        CardPlayService cardPlay = SystemsBattle.CardPlay();
        CardInstance cardOne = battle.Deck.Hand.First(c => c.Definition.Id == c1.Id);
        CardInstance cardTwo = battle.Deck.Hand.First(c => c.Definition.Id == c2.Id);
        UnitId u1 = cardPlay.PlayCard(battle, cardOne.Id, HexCoord.FromOffset(1, 2)).AffectedUnitId!.Value;
        UnitId u2 = cardPlay.PlayCard(battle, cardTwo.Id, HexCoord.FromOffset(1, 3)).AffectedUnitId!.Value;
        return (battle, u1, u2);
    }
}
