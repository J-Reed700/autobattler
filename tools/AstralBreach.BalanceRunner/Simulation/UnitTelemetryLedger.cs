using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>The combat telemetry of many battles, summed per player unit.</summary>
internal sealed class UnitTelemetryLedger
{
    private readonly Dictionary<UnitDefId, UnitBattleTelemetry> _totals = [];

    /// <summary>The ledger of <paramref name="battles"/>, each given as the telemetry of its units.</summary>
    public static UnitTelemetryLedger OfBattles(IEnumerable<IReadOnlyDictionary<UnitDefId, UnitBattleTelemetry>> battles)
    {
        ArgumentNullException.ThrowIfNull(battles);

        var ledger = new UnitTelemetryLedger();
        foreach (IReadOnlyDictionary<UnitDefId, UnitBattleTelemetry> battle in battles)
        {
            ledger.AddUnits(battle);
        }

        return ledger;
    }

    /// <summary>A new ledger that holds everything <paramref name="ledgers"/> hold, added together.</summary>
    public static UnitTelemetryLedger Sum(IEnumerable<UnitTelemetryLedger> ledgers)
    {
        ArgumentNullException.ThrowIfNull(ledgers);

        var total = new UnitTelemetryLedger();
        foreach (UnitTelemetryLedger ledger in ledgers)
        {
            total.AddUnits(ledger._totals);
        }

        return total;
    }

    /// <summary>The unit's summed telemetry, or null when it never appeared in a battle.</summary>
    public UnitBattleTelemetry? Find(UnitDefId unitDefId) => _totals.GetValueOrDefault(unitDefId);

    private void AddUnits(IReadOnlyDictionary<UnitDefId, UnitBattleTelemetry> units)
    {
        foreach (KeyValuePair<UnitDefId, UnitBattleTelemetry> unit in units)
        {
            TotalFor(unit.Key).AddFrom(unit.Value);
        }
    }

    private UnitBattleTelemetry TotalFor(UnitDefId unitDefId)
    {
        if (!_totals.TryGetValue(unitDefId, out UnitBattleTelemetry? total))
        {
            total = new UnitBattleTelemetry(unitDefId);
            _totals[unitDefId] = total;
        }

        return total;
    }
}
