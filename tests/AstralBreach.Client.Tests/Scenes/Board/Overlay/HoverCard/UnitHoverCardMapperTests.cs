using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Overlay.HoverCard;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Overlay.HoverCard;

public sealed class UnitHoverCardMapperTests
{
    [Fact]
    public void MapsVitalsStatDeltasCooldownsStatusesTargetAndCommanderThreat()
    {
        (UnitSnapshot enemy, UnitSnapshot ally, BattlefieldSnapshot battlefield) = BuildCombatScene();

        UnitHoverCardModel model = UnitHoverCardMapper.Map(enemy, battlefield);

        Assert.Equal("Test Unit  ★", model.Header);
        Assert.Equal(ally.Position, model.TargetHex);
        Assert.Equal(2, model.AttackRange);
        Assert.Contains(model.Lines, l => l.Text.Contains("HP 14/20") && l.Text.Contains("SHD +5") && l.Text.Contains("MP 80/100 [SOON]"));
        Assert.Contains(model.Lines, l => l.Text.Contains("ATK 15(+10)") && l.Text.Contains("ARM 3(+3)") && l.Text.Contains("HST 1.50(+0.50)"));
        Assert.Contains(model.Lines, l => l.Text.Contains("ATK 0.5s/1.0s") && l.Text.Contains("MOVE 0.3s"));
        Assert.Contains(model.Lines, l => l.Text.Contains("TAUNTED") && l.Text.Contains("BURN ×3") && l.Text.Contains("OVERLOAD ×1"));
        Assert.Contains(model.Lines, l => l.Text.Contains("TARGET  Test Unit") && l.Text.Contains("[TAUNTED · IN RANGE]"));
        Assert.Contains(model.Lines, l => l.Text.Contains("HITTING COMMANDER"));
    }

    [Fact]
    public void MapsFrozenAndBlinkRecoveryAndReadyStates()
    {
        var allyId = new UnitId(1);
        UnitSnapshot unit = TestBattle.Unit(1, Faction.Player, HexCoord.FromOffset(1, 2)) with
        {
            Condition = new UnitConditionSnapshot(20, 0, 100.0, IsFrozen: true, new Dictionary<StatusType, int>(), CanReposition: false),
            Stats = new UnitStatsSnapshot(20, 100, Attack: 5, Flux: 0, Armor: 0, ThornsDamage: 0, new UnitStrikeSnapshot(Range: 1, Haste: 1.0))
        };
        var combat = new UnitCombatSnapshot(
            new UnitCooldownsSnapshot(0.0, 20.0, 0, 20, 10, 18),
            Target: null,
            EffectiveHaste: 0.0,
            EffectiveAttackDamage: 5,
            CanCastAbility: false,
            IsTaunted: false,
            CommanderThreat: 0.0);
        var battlefield = new BattlefieldSnapshot([unit], [], [], new Dictionary<UnitId, UnitCombatSnapshot> { [allyId] = combat });

        UnitHoverCardModel model = UnitHoverCardMapper.Map(unit, battlefield);

        Assert.Contains(model.Lines, l => l.Text.Contains("FROZEN 0.9s"));
        Assert.Contains(model.Lines, l => l.Text.Contains("ATK READY (1.0s)") && l.Text.Contains("DASH 1.0s") && l.Text.Contains("BLINK CD 0.5s"));
    }

    private static (UnitSnapshot Enemy, UnitSnapshot Ally, BattlefieldSnapshot Battlefield) BuildCombatScene()
    {
        var allyId = new UnitId(1);
        var enemyId = new UnitId(2);
        UnitSnapshot ally = TestBattle.Unit(1, Faction.Player, HexCoord.FromOffset(1, 2));
        UnitSnapshot enemy = TestBattle.Unit(2, Faction.Enemy, HexCoord.FromOffset(2, 2)) with
        {
            Condition = new UnitConditionSnapshot(
                CurrentHp: 14,
                Shield: 5,
                Mana: 80.0,
                IsFrozen: false,
                Statuses: new Dictionary<StatusType, int> { [StatusType.Overload] = 1, [StatusType.PlasmaBurn] = 3 },
                CanReposition: false),
            Stats = new UnitStatsSnapshot(20, 100, Attack: 12, Flux: 0, Armor: 3, ThornsDamage: 0, new UnitStrikeSnapshot(Range: 2, Haste: 1.25))
        };
        var combat = new UnitCombatSnapshot(
            new UnitCooldownsSnapshot(10.0, 20.0, 6, 0, 0, 0),
            new UnitTargetSnapshot(allyId, ally.Position, TargetReason.Taunted, IsLocked: false, IsInRange: true, WillCastAbilitySoon: true),
            EffectiveHaste: 1.50,
            EffectiveAttackDamage: 15,
            CanCastAbility: false,
            IsTaunted: true,
            CommanderThreat: 18.0);
        var battlefield = new BattlefieldSnapshot([ally, enemy], [], [], new Dictionary<UnitId, UnitCombatSnapshot> { [enemyId] = combat });
        return (enemy, ally, battlefield);
    }
}
