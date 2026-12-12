using System.Security.Cryptography;
using System.Text;
using AstralBreach.Gate.Caching;

namespace AstralBreach.Gate.Running;

/// <summary>
/// The limits a run holds while it starts processes: the machine's job and Godot slots, and, per configuration, the
/// lock on this checkout's build output, which two builds in one checkout must never write at once.
/// </summary>
internal sealed class RunSlots(GateStore store, GateLimits limits, string worktreeRoot)
{
    private const int CheckoutKeyLength = 16;
    private readonly string _checkout = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(worktreeRoot)))[..CheckoutKeyLength];

    public SlotPool Jobs { get; } = new(store.Slots, "job", limits.Jobs);

    public SlotPool Godot { get; } = new(store.Slots, "godot", limits.GodotJobs);

    public SlotPool BuildOutput(string configuration) => new(store.Locks, $"build-{_checkout}-{configuration}", 1);
}
