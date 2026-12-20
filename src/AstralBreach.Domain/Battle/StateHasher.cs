using System.Collections.Immutable;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Computes a deterministic hash of the complete BattleAggregate state for replay and determinism proofs. It applies
/// the 64-bit FNV-1a step once per whole 64-bit value rather than once per byte, so it is not the standard byte-wise
/// FNV-1a digest of the same data.
/// </summary>
public static class StateHasher
{
    private static readonly ImmutableArray<StatusType> AllStatuses = [.. Enum.GetValues<StatusType>()];

    public static ulong ComputeHash(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);

        ulong hash = Fnv1a.OffsetBasis;
        MixBattle(ref hash, battle);
        MixDeck(ref hash, battle);
        MixThreat(ref hash, battle);

        foreach (Unit unit in battle.GetAliveUnits())
        {
            MixUnit(ref hash, unit, battle.Grid.GetUnitPosition(unit.Id));
        }

        return hash;
    }

    private static void MixBattle(ref ulong hash, BattleAggregate battle)
    {
        Mix(ref hash, (ulong)battle.CurrentTick);
        Mix(ref hash, (ulong)battle.PulseNumber);
        Mix(ref hash, (ulong)battle.Phase);
        Mix(ref hash, (ulong)battle.Outcome);
        Mix(ref hash, (ulong)Math.Round(battle.Energy * 1000.0));
        Mix(ref hash, (ulong)battle.BankedEnergyForNextPhase);
        Mix(ref hash, (ulong)battle.Stars);
        Mix(ref hash, (ulong)battle.Polarity);
        Mix(ref hash, (ulong)battle.Conduit);
        Mix(ref hash, battle.Rng.State);
    }

    private static void MixDeck(ref ulong hash, BattleAggregate battle)
    {
        Mix(ref hash, (ulong)battle.Deck.DrawPile.Count);
        Mix(ref hash, (ulong)battle.Deck.Hand.Count);
        Mix(ref hash, (ulong)battle.Deck.DiscardPile.Count);
        Mix(ref hash, (ulong)battle.Deck.DeployedPile.Count);
        Mix(ref hash, (ulong)battle.Deck.ExhaustedPile.Count);
        Mix(ref hash, (ulong)battle.Deck.FracturedPile.Count);
    }

    private static void MixUnit(ref ulong hash, Unit unit, HexCoord? pos)
    {
        Mix(ref hash, (ulong)unit.Id.Value);
        Mix(ref hash, (ulong)unit.CurrentHp);
        Mix(ref hash, (ulong)unit.Shield);
        Mix(ref hash, (ulong)unit.Tier);
        Mix(ref hash, (ulong)Math.Round(unit.Mana * 100.0));
        Mix(ref hash, (ulong)Math.Round(unit.AttackCooldownTicks * 100.0));
        Mix(ref hash, (ulong)unit.MoveCooldownTicks);
        Mix(ref hash, (ulong)unit.SkirmishDashCooldownTicks);
        Mix(ref hash, (ulong)unit.BlinkRecoveryTicks);
        Mix(ref hash, (ulong)Math.Round(unit.EscalationMultiplier * 1000.0));
        Mix(ref hash, (ulong)unit.AttachedAugments.Count);
        Mix(ref hash, (ulong)unit.EquippedItems.Count);
        if (unit.ActivePhaseIndex > 0)
        {
            Mix(ref hash, (ulong)unit.ActivePhaseIndex);
        }
        if (pos.HasValue)
        {
            Mix(ref hash, (ulong)(uint)pos.Value.Q);
            Mix(ref hash, (ulong)(uint)pos.Value.R);
        }

        Mix(ref hash, (ulong)unit.Statuses.FreezeRemainingTicks);
        for (int i = 0; i < AllStatuses.Length; i++)
        {
            Mix(ref hash, (ulong)unit.Statuses.GetStacks(AllStatuses[i]));
        }
    }

    private static void MixThreat(ref ulong hash, BattleAggregate battle)
    {
        foreach ((UnitId actorId, UnitId targetId) in battle.Threat.OrderedLocks())
        {
            Mix(ref hash, (ulong)actorId.Value);
            Mix(ref hash, (ulong)targetId.Value);
        }

        foreach ((UnitId actorId, UnitId opponentId, double value) in battle.Threat.OrderedEntries())
        {
            Mix(ref hash, (ulong)actorId.Value);
            Mix(ref hash, (ulong)opponentId.Value);
            Mix(ref hash, (ulong)Math.Round(value * 100.0));
        }

        foreach ((Faction commanderFaction, UnitId attackerId, double value) in battle.Threat.OrderedCommanderThreats())
        {
            Mix(ref hash, (ulong)commanderFaction);
            Mix(ref hash, (ulong)attackerId.Value);
            Mix(ref hash, (ulong)Math.Round(value * 100.0));
        }
    }

    private static void Mix(ref ulong hash, ulong value)
    {
        hash = Fnv1a.Step(hash, value);
    }
}
