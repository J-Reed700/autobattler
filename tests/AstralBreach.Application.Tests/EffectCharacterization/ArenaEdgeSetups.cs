using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Application.Tests.EffectCharacterization.ArenaPlacement;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Places the layouts built to decide close calls: tied and shield-decided selections, thresholds hit exactly,
/// odd arithmetic, forges on existing constructs, escalated enemies, every trait synergy at once, and a deck run
/// dry.
/// </summary>
internal static class ArenaEdgeSetups
{
    // One step of the spire's escalation, so an escalated stat rounds rather than staying whole.
    private const double SpireEscalation = 1.15;

    // A damage-then-execute card's hit takes a sentinel from this health to under the execute that follows it.
    private const int OneHitAboveExecuteHealth = 55;

    // A sentinel's health exactly at the most common execute threshold in content, so at-or-below shows.
    private const int AtExecuteThresholdHealth = 30;

    // Too little health for a card's health cost, so the card is refused.
    private const int TooHurtToPayHealth = 6;

    // A frail wounded and shielded by this much ties with an unhurt one on health plus shield.
    private const int TieShield = 10;

    // Above the lowest execute threshold in content and exactly at the next, so a threshold moved by a point shows.
    private const int BetweenExecuteThresholdsPercent = 24;

    // Under the commander's execute threshold and over half of it, so only a boss's halving of it spares the boss.
    private const int BossUnderHalvedExecutePercent = 15;

    public static ArenaRoster Contest(BattleAggregate battle)
    {
        Unit caster = Place(battle, ArenaUnits.Adept, Faction.Player, 1, 3);
        Unit frailAlly = Place(battle, ArenaUnits.Frail, Faction.Player, 2, 4);
        Unit construct = PlaceConstruct(battle, 0, 5, forges: 1);

        // Two frails tie on health; the shielded one has the least health but not the least health plus shield.
        Unit tiedFirst = Place(battle, ArenaUnits.Frail, Faction.Enemy, 3, 3);
        Place(battle, ArenaUnits.Frail, Faction.Enemy, 2, 3);
        Unit shielded = Place(battle, ArenaUnits.Frail, Faction.Enemy, 3, 4);
        Unit sentinel = Place(battle, ArenaUnits.Sentinel, Faction.Enemy, 4, 3);
        Unit threshold = Place(battle, ArenaUnits.Sentinel, Faction.Enemy, 5, 2);
        Unit casterEnemy = Place(battle, ArenaUnits.Adept, Faction.Enemy, 5, 4);
        Wound(battle, shielded, 10);
        battle.GrantShield(null, shielded.Id, 15);
        WoundTo(battle, sentinel, OneHitAboveExecuteHealth);
        battle.ApplyStatus(null, sentinel.Id, StatusType.PlasmaBurn, 1);
        WoundTo(battle, threshold, AtExecuteThresholdHealth);
        battle.GrantShield(null, threshold.Id, 5);
        Escalate(battle, SpireEscalation);

        battle.AddEmbers(2);
        battle.AddConduit(3);
        return new ArenaRoster
        {
            Battle = battle,
            Caster = caster,
            FrailAlly = frailAlly,
            Construct = construct,
            FrontEnemy = sentinel,
            FrailEnemy = threshold,
            CasterEnemy = casterEnemy,
            FlankEnemy = tiedFirst
        };
    }

    public static ArenaRoster Vigil(BattleAggregate battle)
    {
        Unit tiedFirst = Place(battle, ArenaUnits.Frail, Faction.Player, 1, 2);
        Place(battle, ArenaUnits.Frail, Faction.Player, 1, 4);
        Unit shieldedAlly = Place(battle, ArenaUnits.Frail, Faction.Player, 0, 1);
        Unit caster = Place(battle, ArenaUnits.Adept, Faction.Player, 2, 3);
        Unit construct = PlaceConstruct(battle, 0, 5, forges: 0);

        // The weak enemy has the lower id, so a cleave through both kills the first of the two it hits.
        Unit weak = Place(battle, ArenaUnits.Frail, Faction.Enemy, 3, 3);
        Unit brute = Place(battle, ArenaUnits.Brute, Faction.Enemy, 3, 4);
        Unit casterEnemy = Place(battle, ArenaUnits.Adept, Faction.Enemy, 5, 3);
        WoundTo(battle, battle.PlayerCommander, TooHurtToPayHealth);
        battle.GrantShield(null, battle.PlayerCommander.Id, 40);
        Wound(battle, shieldedAlly, 10);
        battle.GrantShield(null, shieldedAlly.Id, 15);
        WoundTo(battle, weak, 5);
        battle.ApplyStatus(null, brute.Id, StatusType.Blight, 2);
        battle.ApplyStatus(null, brute.Id, StatusType.PlasmaBurn, 2);
        battle.ApplyStatus(null, casterEnemy.Id, StatusType.Overload, 1);
        battle.ApplyStatus(null, casterEnemy.Id, StatusType.RiftBleed, 2);
        battle.ApplyStatus(null, caster.Id, StatusType.Blight, 1);
        battle.ShiftPolarity(0);
        battle.AddEmbers(2);
        battle.AddConduit(1);
        return new ArenaRoster
        {
            Battle = battle,
            Caster = caster,
            FrailAlly = tiedFirst,
            Construct = construct,
            FrontEnemy = brute,
            FrailEnemy = weak,
            CasterEnemy = casterEnemy
        };
    }

    public static ArenaRoster Synergy(BattleAggregate battle)
    {
        Unit caster = Place(battle, ArenaUnits.Adept, Faction.Player, 1, 3);
        IReadOnlyList<UnitDefId> adherents = ArenaUnits.Adherents;
        Unit smith = Place(battle, adherents[0], Faction.Player, 1, 2);
        Place(battle, adherents[1], Faction.Player, 0, 2);
        Place(battle, adherents[2], Faction.Player, 2, 3);
        Place(battle, adherents[3], Faction.Player, 0, 4);
        Unit frailAlly = Place(battle, ArenaUnits.Frail, Faction.Player, 1, 4);
        Unit brute = Place(battle, ArenaUnits.Brute, Faction.Enemy, 3, 3);
        Unit frailEnemy = Place(battle, ArenaUnits.Frail, Faction.Enemy, 4, 2);
        Unit flankEnemy = Place(battle, ArenaUnits.Frail, Faction.Enemy, 4, 4);
        Unit casterEnemy = Place(battle, ArenaUnits.Adept, Faction.Enemy, 5, 3);
        WoundTo(battle, frailEnemy, 4);
        WoundTo(battle, flankEnemy, 4);
        WoundTo(battle, frailAlly, 6);
        battle.ApplyStatus(null, brute.Id, StatusType.Blight, 3);
        battle.AddEmbers(2);
        battle.AddConduit(2);
        return new ArenaRoster
        {
            Battle = battle,
            Caster = caster,
            Smith = smith,
            FrailAlly = frailAlly,
            FrontEnemy = brute,
            FrailEnemy = frailEnemy,
            CasterEnemy = casterEnemy,
            FlankEnemy = flankEnemy
        };
    }

    public static ArenaRoster Surge(BattleAggregate battle)
    {
        ArenaRoster arena = Synergy(battle);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        return arena;
    }

    public static ArenaRoster Brink(BattleAggregate battle, DeckAggregate deck)
    {
        Unit caster = Place(battle, ArenaUnits.Adept, Faction.Player, 1, 3);
        Unit frailAlly = Place(battle, ArenaUnits.Frail, Faction.Player, 1, 4);

        // A forge picks the older construct, whose next forge promotes it; the newer one has never been forged.
        Unit construct = PlaceConstruct(battle, 0, 5, forges: 1);
        PlaceConstruct(battle, 1, 5, forges: 0);

        // The unshielded frail has the lower id, so a tie broken by shield picks the other one.
        Unit unshielded = Place(battle, ArenaUnits.Frail, Faction.Enemy, 3, 3);
        Unit shielded = Place(battle, ArenaUnits.Frail, Faction.Enemy, 3, 4);
        Unit threshold = Place(battle, ArenaUnits.Sentinel, Faction.Enemy, 4, 2);
        Unit boss = Place(battle, ArenaUnits.Warden, Faction.Enemy, 4, 3);
        Unit casterEnemy = Place(battle, ArenaUnits.Adept, Faction.Enemy, 5, 4);
        Wound(battle, shielded, TieShield);
        battle.GrantShield(null, shielded.Id, TieShield);

        // The shield keeps the threshold sentinel out of the tie for the least health plus shield.
        WoundTo(battle, threshold, threshold.Stats.MaxHp * BetweenExecuteThresholdsPercent / 100);
        battle.GrantShield(null, threshold.Id, TieShield);
        WoundTo(battle, boss, boss.Stats.MaxHp * BossUnderHalvedExecutePercent / 100);
        EmptyDrawPile(battle, deck);
        return new ArenaRoster
        {
            Battle = battle,
            Caster = caster,
            FrailAlly = frailAlly,
            Construct = construct,
            FrontEnemy = boss,
            FrailEnemy = threshold,
            CasterEnemy = casterEnemy,
            FlankEnemy = unshielded,
            Boss = boss
        };
    }
}
