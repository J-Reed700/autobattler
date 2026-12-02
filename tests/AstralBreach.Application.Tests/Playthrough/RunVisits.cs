namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>Which kinds of room a played run has entered. The walker records each visit as it makes it.</summary>
internal sealed class RunVisits
{
    public bool ClaimedBattleReward { get; private set; }

    public bool VisitedForge { get; private set; }

    public bool VisitedMarket { get; private set; }

    public bool VisitedShrine { get; private set; }

    public bool CoversEveryKind => ClaimedBattleReward && VisitedForge && VisitedMarket && VisitedShrine;

    public void RecordBattleRewardClaimed() => ClaimedBattleReward = true;

    public void RecordForgeVisit() => VisitedForge = true;

    public void RecordMarketVisit() => VisitedMarket = true;

    public void RecordShrineVisit() => VisitedShrine = true;
}
