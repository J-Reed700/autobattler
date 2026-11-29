using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Computes a deterministic 64-bit FNV-1a hash of the complete BattleAggregate state for replay & determinism proofs.
/// </summary>
public static class StateHasher
{
    private const ulong FnvOffset = 14695981039346656037UL;
    private const ulong FnvPrime = 1099511628211UL;

    public static ulong ComputeHash(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);

        ulong hash = FnvOffset;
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
        Mix(ref hash, (ulong)battle.Deck.DrawPile.Count);
        Mix(ref hash, (ulong)battle.Deck.Hand.Count);
        Mix(ref hash, (ulong)battle.Deck.DiscardPile.Count);
        Mix(ref hash, (ulong)battle.Deck.DeployedPile.Count);
        Mix(ref hash, (ulong)battle.Deck.FracturedPile.Count);

        foreach (Unit unit in battle.GetAliveUnits().OrderBy(u => u.Id))
        {
            HexCoord? pos = battle.Grid.GetUnitPosition(unit.Id);
            Mix(ref hash, (ulong)unit.Id.Value);
            Mix(ref hash, (ulong)unit.CurrentHp);
            Mix(ref hash, (ulong)unit.Shield);
            Mix(ref hash, (ulong)unit.Tier);
            Mix(ref hash, (ulong)Math.Round(unit.Mana * 100.0));
            Mix(ref hash, (ulong)unit.EquippedItems.Count);
            if (pos.HasValue)
            {
                Mix(ref hash, (ulong)(uint)pos.Value.Q);
                Mix(ref hash, (ulong)(uint)pos.Value.R);
            }

            foreach (StatusType st in Enum.GetValues<StatusType>())
            {
                Mix(ref hash, (ulong)unit.Statuses.GetStacks(st));
            }
        }

        return hash;
    }

    private static void Mix(ref ulong hash, ulong value)
    {
        hash ^= value;
        hash *= FnvPrime;
    }
}
