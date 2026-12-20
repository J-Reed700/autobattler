using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>
/// The status stacks and freeze duration of a single unit. Only the unit changes them, so everything else reads them
/// through <see cref="IStatusReadout"/>.
/// </summary>
public sealed class StatusContainer : IStatusReadout
{
    public const int StasisFreezeThreshold = 10;

    /// <summary>The share of haste and mana regeneration each Stasis stack takes away.</summary>
    public const double StasisSlowPerStack = 0.06;

    /// <summary>
    /// The deepest slow Stasis gives. Stacks are spent on a freeze the moment they reach the freeze threshold, so a unit
    /// never bears more than one stack fewer.
    /// </summary>
    public const double StasisDeepestSlow = (StasisFreezeThreshold - 1) * StasisSlowPerStack;

    /// <summary>How long a freeze lasts, in ticks.</summary>
    public static readonly int StasisFreezeDurationTicks = BattleTempo.Ticks(1.5);

    private static readonly ImmutableArray<StatusType> AllStatuses = [.. Enum.GetValues<StatusType>()];

    private readonly Dictionary<StatusType, int> _stacks = [];

    public StatusContainer()
    {
        AllStacks = _stacks.AsReadOnly();
    }

    public int FreezeRemainingTicks { get; private set; }

    public bool IsFrozen => FreezeRemainingTicks > 0;

    public bool HasNegativeStatus
    {
        get
        {
            if (IsFrozen)
            {
                return true;
            }

            foreach (KeyValuePair<StatusType, int> pair in _stacks)
            {
                if (pair.Value > 0 && IsNegative(pair.Key))
                {
                    return true;
                }
            }

            return false;
        }
    }

    public int GetStacks(StatusType status) =>
        _stacks.TryGetValue(status, out int count) ? count : 0;

    public IReadOnlyDictionary<StatusType, int> AllStacks { get; }

    public double StasisSlowFactor => 1.0 - (GetStacks(StatusType.Stasis) * StasisSlowPerStack);

    /// <summary>Stasis never rests at the freeze threshold: reaching it spends the stacks on a freeze.</summary>
    public bool WouldFreeze(StatusType status, int stacks) =>
        status == StatusType.Stasis && stacks > 0 && GetStacks(status) + stacks >= StasisFreezeThreshold;

    /// <summary>Adds stacks; Stasis that reaches the freeze threshold is consumed in the same call and freezes the unit.</summary>
    internal void AddStacks(StatusType status, int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (WouldFreeze(status, amount))
        {
            _stacks.Remove(StatusType.Stasis);
            FreezeRemainingTicks = Math.Max(FreezeRemainingTicks, StasisFreezeDurationTicks);
            return;
        }

        _stacks[status] = GetStacks(status) + amount;
    }

    /// <summary>Removes up to <paramref name="amount"/> stacks of <paramref name="status"/>; a unit bearing fewer loses them all.</summary>
    internal void ConsumeStacks(StatusType status, int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        int remaining = GetStacks(status) - amount;
        if (remaining > 0)
        {
            _stacks[status] = remaining;
        }
        else
        {
            _stacks.Remove(status);
        }
    }

    internal void ConsumeAll(StatusType status) => _stacks.Remove(status);

    internal void CleanseNegative()
    {
        for (int i = 0; i < AllStatuses.Length; i++)
        {
            StatusType status = AllStatuses[i];
            if (IsNegative(status))
            {
                _stacks.Remove(status);
            }
        }

        ClearFreeze();
    }

    internal void TickFreeze()
    {
        if (FreezeRemainingTicks > 0)
        {
            FreezeRemainingTicks--;
        }
    }

    internal void ClearFreeze() => FreezeRemainingTicks = 0;

    private static bool IsNegative(StatusType status) => status switch
    {
        StatusType.PlasmaBurn or StatusType.RiftBleed or StatusType.Stasis or
            StatusType.Overload or StatusType.Blight => true,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown status type.")
    };
}
