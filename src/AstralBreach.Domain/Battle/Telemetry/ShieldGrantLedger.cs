using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Telemetry;

/// <summary>
/// Tracks each active shield layer on a unit in FIFO order. Unit-sourced shields record their grantor so absorbed hits
/// credit that grantor; ambient, self, and starting shields record a null grantor so they absorb in order without
/// crediting any unit. Any absorbed shield without matching tracked grants throws loudly.
/// </summary>
internal sealed class ShieldGrantLedger
{
    private readonly Dictionary<UnitId, Queue<(UnitId? Grantor, int Amount)>> _pools = [];

    /// <summary>Records <paramref name="amount"/> shield on <paramref name="beneficiary"/> from <paramref name="grantor"/> (null for unattributed shields).</summary>
    public void RecordGrant(UnitId beneficiary, UnitId? grantor, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        if (!_pools.TryGetValue(beneficiary, out Queue<(UnitId? Grantor, int Amount)>? queue))
        {
            queue = new Queue<(UnitId?, int)>();
            _pools[beneficiary] = queue;
        }

        queue.Enqueue((grantor, amount));
    }

    /// <summary>
    /// Consumes <paramref name="absorbed"/> shield from <paramref name="beneficiary"/> in FIFO order, invokes
    /// <paramref name="credit"/> for each unit-attributed share, and returns the total credited to unit grantors.
    /// </summary>
    /// <exception cref="InvalidOperationException">Tracked shield grants on <paramref name="beneficiary"/> are missing or smaller than <paramref name="absorbed"/>.</exception>
    public int ConsumeAbsorbed(UnitId beneficiary, int absorbed, Action<UnitId, int> credit)
    {
        if (absorbed <= 0)
        {
            return 0;
        }

        if (!_pools.TryGetValue(beneficiary, out Queue<(UnitId? Grantor, int Amount)>? queue))
        {
            throw new InvalidOperationException($"Unit {beneficiary.Value} absorbed {absorbed} shield with no tracked shield grants.");
        }

        int remaining = absorbed;
        int credited = 0;
        while (remaining > 0 && queue.Count > 0)
        {
            (UnitId? grantor, int available) = queue.Dequeue();
            int used = Math.Min(remaining, available);
            if (grantor.HasValue)
            {
                credit(grantor.Value, used);
                credited += used;
            }

            remaining -= used;
            if (available > used)
            {
                RequeueFront(queue, (grantor, available - used));
            }
        }

        if (remaining > 0)
        {
            throw new InvalidOperationException($"Unit {beneficiary.Value} absorbed {absorbed} shield, exceeding tracked shield grants by {remaining}.");
        }

        return credited;
    }

    /// <summary>Clears tracked shield grants when a unit's shield is stripped or it falls.</summary>
    public void Clear(UnitId beneficiary) => _pools.Remove(beneficiary);

    private static void RequeueFront(Queue<(UnitId? Grantor, int Amount)> queue, (UnitId? Grantor, int Amount) head)
    {
        var rest = new List<(UnitId?, int)>(queue.Count);
        while (queue.Count > 0)
        {
            rest.Add(queue.Dequeue());
        }

        queue.Enqueue(head);
        foreach ((UnitId?, int) entry in rest)
        {
            queue.Enqueue(entry);
        }
    }
}
