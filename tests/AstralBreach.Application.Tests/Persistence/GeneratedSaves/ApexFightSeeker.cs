using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// How a run that seeks apex fights plays beside the golden master's <see cref="RunPolicy"/>, which never awakens a boss:
/// it awakens each act's boss as soon as it can, and travels to apex elites as <see cref="ApexEliteSeeker"/> does.
/// </summary>
internal static class ApexFightSeeker
{
    /// <returns>The action taken, or null when the run has no apex fight to seek now.</returns>
    public static string? TryAct(RunSession session, RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.Map.BossPact.CanAwaken
            ? RunPolicy.Do(session.AwakenActBoss(), "awaken the act's boss")
            : ApexEliteSeeker.TryEnter(session, snapshot);
    }
}
