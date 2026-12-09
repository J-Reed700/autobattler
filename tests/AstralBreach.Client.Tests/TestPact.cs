using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests;

/// <summary>The Awakened Boss pact's terms as the Domain sets them, for snapshots a test builds by hand.</summary>
internal static class TestPact
{
    public static BossPactTermsSnapshot Terms { get; } = new(BossPact.Sector, AwakenedBossBounty.SalvageInPlaceOfRelic);
}
