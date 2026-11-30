namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Keeps the walks' first steps apart, so the paths don't collapse into one bottleneck on the second floor: until
/// as many second-floor lanes are claimed as there are distinct starts, a walk steps onto an unclaimed lane when it
/// can.
/// </summary>
internal sealed class FirstStepSpread(int distinctStarts)
{
    private readonly HashSet<int> _claimed = [];

    public IReadOnlyList<int> Narrow(IReadOnlyList<int> targets)
    {
        if (_claimed.Count >= distinctStarts)
        {
            return targets;
        }

        List<int> unclaimed = [.. targets.Where(target => !_claimed.Contains(target))];
        return unclaimed.Count > 0 ? unclaimed : targets;
    }

    public void Claim(int lane) => _claimed.Add(lane);
}
