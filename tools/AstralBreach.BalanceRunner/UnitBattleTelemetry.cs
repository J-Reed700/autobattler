using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner;

/// <summary>
/// Per-battle telemetry accumulator for a single player <see cref="UnitDefId"/>. Counters only grow, through the
/// <c>Add</c> methods.
/// </summary>
internal sealed class UnitBattleTelemetry
{
    // One counter for every status, so a status the telemetry doesn't know is a fault rather than a count lost.
    private readonly Dictionary<StatusType, int> _statusStacks = Enum.GetValues<StatusType>().ToDictionary(status => status, _ => 0);

    public UnitBattleTelemetry(UnitDefId unitDefId)
    {
        UnitDefId = unitDefId;
    }

    public UnitDefId UnitDefId { get; }
    public int Deployments { get; private set; }
    public long TotalDamageDealt { get; private set; }
    public int TotalKills { get; private set; }
    public int TotalAbilityCasts { get; private set; }
    public long TotalShieldGranted { get; private set; }
    public long TotalHealApplied { get; private set; }
    public long TotalDamageTaken { get; private set; }
    public int Deaths { get; private set; }

    /// <summary>The stacks of every status the unit applied.</summary>
    public int TotalStatusStacks => _statusStacks.Values.Sum();

    /// <summary>The stacks of <paramref name="status"/> the unit applied.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="status"/> is not a status.</exception>
    public int StatusStacks(StatusType status) =>
        _statusStacks.TryGetValue(status, out int stacks) ? stacks : throw UnknownStatus(status);

    public void AddDeployments(int count) => Deployments += count;

    public void AddDamageDealt(long amount) => TotalDamageDealt += amount;

    public void AddKills(int count) => TotalKills += count;

    public void AddAbilityCasts(int count) => TotalAbilityCasts += count;

    public void AddShieldGranted(long amount) => TotalShieldGranted += amount;

    public void AddHealApplied(long amount) => TotalHealApplied += amount;

    public void AddDamageTaken(long amount) => TotalDamageTaken += amount;

    public void AddDeaths(int count) => Deaths += count;

    /// <exception cref="ArgumentOutOfRangeException"><paramref name="status"/> is not a status.</exception>
    public void AddStatusStacks(StatusType status, int stacks)
    {
        if (!_statusStacks.ContainsKey(status))
        {
            throw UnknownStatus(status);
        }

        _statusStacks[status] += stacks;
    }

    public void AddFrom(UnitBattleTelemetry other)
    {
        AddDeployments(other.Deployments);
        AddDamageDealt(other.TotalDamageDealt);
        AddKills(other.TotalKills);
        AddAbilityCasts(other.TotalAbilityCasts);
        AddShieldGranted(other.TotalShieldGranted);
        AddHealApplied(other.TotalHealApplied);
        foreach ((StatusType status, int stacks) in other._statusStacks)
        {
            AddStatusStacks(status, stacks);
        }

        AddDamageTaken(other.TotalDamageTaken);
        AddDeaths(other.Deaths);
    }

    private static ArgumentOutOfRangeException UnknownStatus(StatusType status) =>
        new(nameof(status), status, "The telemetry has no counter for this status.");
}
