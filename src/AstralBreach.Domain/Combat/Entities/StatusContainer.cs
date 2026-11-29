using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Entities;

/// <summary>
/// Tracks active status stacks and freeze duration for a single unit.
/// </summary>
public sealed class StatusContainer
{
    public const int StasisFreezeThreshold = 10;
    public const int StasisFreezeDurationTicks = 30; // 1.5s at 20Hz

    private readonly Dictionary<StatusType, int> _stacks = [];

    public int FreezeRemainingTicks { get; private set; }
    public bool IsFrozen => FreezeRemainingTicks > 0;

    public int GetStacks(StatusType status) =>
        _stacks.TryGetValue(status, out int count) ? count : 0;

    public IReadOnlyDictionary<StatusType, int> AllStacks => _stacks;

    /// <summary>
    /// Adds stacks and returns true if Stasis threshold triggered a Freeze.
    /// </summary>
    public bool AddStacks(StatusType status, int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        int current = GetStacks(status) + amount;
        if (status == StatusType.Stasis && current >= StasisFreezeThreshold)
        {
            _stacks.Remove(StatusType.Stasis);
            FreezeRemainingTicks = Math.Max(FreezeRemainingTicks, StasisFreezeDurationTicks);
            return true;
        }

        _stacks[status] = current;
        return false;
    }

    public int ConsumeStacks(StatusType status, int amount)
    {
        if (amount <= 0 || !_stacks.TryGetValue(status, out int current) || current <= 0)
        {
            return 0;
        }

        int removed = Math.Min(current, amount);
        int remaining = current - removed;
        if (remaining <= 0)
        {
            _stacks.Remove(status);
        }
        else
        {
            _stacks[status] = remaining;
        }

        return removed;
    }

    public int ConsumeAll(StatusType status)
    {
        if (!_stacks.Remove(status, out int current))
        {
            return 0;
        }

        return current;
    }

    public void TickFreeze()
    {
        if (FreezeRemainingTicks > 0)
        {
            FreezeRemainingTicks--;
        }
    }

    public void ClearFreeze()
    {
        FreezeRemainingTicks = 0;
    }
}
