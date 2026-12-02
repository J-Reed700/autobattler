using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The moves arena setups make to put units into a known state. Each goes through the battle's or the deck's own
/// public operations, except two that no battle operation does alone: a forge count is recorded on the unit, as
/// <see cref="BattleAggregate.ForgeConstruct"/> records it without its buffs and promotion, and an escalation
/// multiplier is set on each enemy, as the spire's escalation sets it without the clash pulses that lead to it.
/// </summary>
internal static class ArenaPlacement
{
    // True damage this far past a unit's health and shield kills it whatever reduces the hit.
    private const int LethalMargin = 1000;

    /// <summary>Spawns a unit on exactly the given hex, failing loudly when it lands anywhere else.</summary>
    public static Unit Place(BattleAggregate battle, UnitDefId definition, Faction faction, int column, int row)
    {
        HexCoord hex = HexCoord.FromOffset(column, row);
        Unit unit = battle.SummonUnitNear(definition, faction, hex)
            ?? throw new HarnessFaultException($"Could not place {definition} at {hex}.");
        return battle.Grid.GetUnitPosition(unit.Id) == hex
            ? unit
            : throw new HarnessFaultException($"{definition} landed away from {hex}.");
    }

    public static void Wound(BattleAggregate battle, Unit unit, int amount) =>
        battle.DealDamage(null, unit.Id, amount, DamageType.True);

    /// <summary>Wounds a unit down to exactly the given health.</summary>
    public static void WoundTo(BattleAggregate battle, Unit unit, int health) => Wound(battle, unit, unit.CurrentHp - health);

    public static void Kill(BattleAggregate battle, Unit unit) =>
        battle.DealDamage(null, unit.Id, unit.CurrentHp + unit.Shield + LethalMargin, DamageType.True);

    public static void PromoteToApex(BattleAggregate battle, Unit unit)
    {
        while (unit.Tier < 3)
        {
            if (!battle.PromoteUnit(unit.Id))
            {
                throw new HarnessFaultException($"Could not promote {unit.Id}.");
            }
        }
    }

    /// <summary>A forge construct that has already been forged the given number of times.</summary>
    public static Unit PlaceConstruct(BattleAggregate battle, int column, int row, int forges)
    {
        Unit construct = Place(battle, ArenaUnits.Construct, Faction.Player, column, row);
        RecordForges(construct, forges);
        return construct;
    }

    public static void RecordForges(Unit unit, int forges)
    {
        for (int i = 0; i < forges; i++)
        {
            unit.RecordForge();
        }
    }

    public static void Escalate(BattleAggregate battle, double multiplier)
    {
        foreach (Unit enemy in battle.GetAliveUnits(Faction.Enemy))
        {
            enemy.SetEscalationMultiplier(multiplier);
        }
    }

    /// <summary>
    /// Draws the whole draw pile and discards what it drew, so the next draw reshuffles the discard pile. The hand
    /// keeps what it held, and no shuffle runs, so this takes no randomness.
    /// </summary>
    public static void EmptyDrawPile(BattleAggregate battle)
    {
        foreach (CardInstance card in battle.Deck.Draw(battle.Deck.DrawPile.Count, battle.Rng))
        {
            if (!battle.Deck.MoveFromHandToDiscard(card.Id))
            {
                throw new HarnessFaultException($"Drawn card {card.Id} is not in the hand.");
            }
        }
    }
}
