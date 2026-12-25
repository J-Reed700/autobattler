using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Application.Tests.EffectCharacterization.ArenaPlacement;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Places and prepares the units of each <see cref="ArenaLayout"/>. Allies stand around the commander's spawn
/// hex and enemies across the middle of the board, near enough that radius, adjacency and line effects all find
/// targets, and far enough apart that each side's own selections differ.
/// </summary>
internal static class ArenaSetups
{
    public static ArenaRoster Crowded(BattleAggregate battle)
    {
        ArenaRoster arena = PlaceFullRoster(battle);
        Wound(battle, arena.Caster!, 25);
        battle.GrantMana(null, arena.Caster!.Id, 30);
        battle.ApplyStatus(null, arena.Caster.Id, StatusType.Blight, 2);
        battle.ApplyStatus(null, arena.Caster.Id, StatusType.PlasmaBurn, 1);
        RecordForges(arena.Smith!, 2);
        battle.GrantShield(null, arena.Smith!.Id, 6);
        Wound(battle, arena.FrailAlly!, 26);
        battle.GrantShield(null, arena.FrontEnemy!.Id, 12);
        battle.ApplyStatus(null, arena.FrontEnemy.Id, StatusType.Blight, 4);
        battle.ApplyStatus(null, arena.FrontEnemy.Id, StatusType.PlasmaBurn, 3);
        Wound(battle, arena.FrailEnemy!, 25);
        battle.GrantMana(null, arena.CasterEnemy!.Id, 60);
        battle.ApplyStatus(null, arena.CasterEnemy.Id, StatusType.Overload, 2);
        battle.ApplyStatus(null, arena.CasterEnemy.Id, StatusType.RiftBleed, 1);
        battle.ApplyStatus(null, arena.FlankEnemy!.Id, StatusType.Blight, 1);
        battle.GrantMana(null, arena.FlankEnemy.Id, 20);
        Wound(battle, arena.Boss!, 250);
        battle.AddEmbers(3);
        battle.AddConduit(4);
        return arena;
    }

    public static ArenaRoster Eclipse(BattleAggregate battle)
    {
        ArenaRoster arena = PlaceFullRoster(battle);
        PromoteToApex(battle, arena.Caster!);
        PromoteToApex(battle, arena.CasterEnemy!);
        battle.GrantMana(null, arena.Caster!.Id, 100);
        battle.ShiftPolarity(0);
        battle.AddEmbers(6);
        battle.AddConduit(9);
        return arena;
    }

    public static ArenaRoster Leaderless(BattleAggregate battle)
    {
        var arena = new ArenaRoster
        {
            Battle = battle,
            Caster = Place(battle, ArenaUnits.Adept, Faction.Player, 1, 3),
            FrailEnemy = Place(battle, ArenaUnits.Frail, Faction.Enemy, 4, 2),
            CasterEnemy = Place(battle, ArenaUnits.Adept, Faction.Enemy, 4, 3)
        };
        Wound(battle, arena.FrailEnemy, 25);
        return arena;
    }

    public static ArenaRoster Barren(BattleAggregate battle) => new() { Battle = battle };

    public static ArenaRoster Dusk(BattleAggregate battle)
    {
        var arena = new ArenaRoster
        {
            Battle = battle,
            Caster = Place(battle, ArenaUnits.Adept, Faction.Player, 1, 3)
        };
        battle.ShiftPolarity(0);
        return arena;
    }

    private static ArenaRoster PlaceFullRoster(BattleAggregate battle)
    {
        Unit fallenAlly = Place(battle, ArenaUnits.Adept, Faction.Player, 2, 1);
        Unit fallenEnemy = Place(battle, ArenaUnits.Frail, Faction.Enemy, 5, 1);
        var arena = new ArenaRoster
        {
            Battle = battle,
            Caster = Place(battle, ArenaUnits.Adept, Faction.Player, 1, 3),
            Smith = Place(battle, ArenaUnits.Smith, Faction.Player, 1, 2),
            Banner = Place(battle, ArenaUnits.Banner, Faction.Player, 2, 3),
            FrailAlly = Place(battle, ArenaUnits.Frail, Faction.Player, 1, 4),
            FrontEnemy = Place(battle, ArenaUnits.Brute, Faction.Enemy, 3, 3),
            FrailEnemy = Place(battle, ArenaUnits.Frail, Faction.Enemy, 4, 2),
            CasterEnemy = Place(battle, ArenaUnits.Adept, Faction.Enemy, 4, 3),
            FlankEnemy = Place(battle, ArenaUnits.Brute, Faction.Enemy, 5, 4),
            Boss = Place(battle, ArenaUnits.Warden, Faction.Enemy, 6, 3),
            FallenAlly = fallenAlly,
            FallenAllyHex = battle.Grid.GetUnitPosition(fallenAlly.Id),
            FallenEnemy = fallenEnemy
        };
        Kill(battle, fallenAlly);
        Kill(battle, fallenEnemy);
        return arena;
    }
}
