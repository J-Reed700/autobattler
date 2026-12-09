using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Unit tests for <see cref="ThreatRanking"/> and zero-threat filtering in <see cref="ThreatTable"/>.
/// </summary>
public sealed class ThreatRankingTests
{
    [Fact]
    public void SelectTopSkipsZeroAndNegativeThreatAndReturnsNullWhenNoneIsPositive()
    {
        (string Label, double Threat, int Key)[] nonePositive =
        [
            ("zero", 0.0, 1),
            ("negative", -5.0, 0)
        ];
        Assert.Null(ThreatRanking.SelectTop(nonePositive, static c => c.Threat, static c => c.Key));

        (string Label, double Threat, int Key)[] mixed =
        [
            ("zero", 0.0, 0),
            ("positive", 2.0, 5),
            ("negative", -1.0, 1)
        ];
        Assert.Equal("positive", ThreatRanking.SelectTop(mixed, static c => c.Threat, static c => c.Key)?.Item.Label);
    }

    [Fact]
    public void SelectTopPrefersHigherThreatAndBreaksEpsilonTiesByAscendingKey()
    {
        double baseThreat = 10.0;
        double withinEps = baseThreat + (ThreatTuning.ThreatTieEpsilon * 0.5);
        double aboveEps = baseThreat + (ThreatTuning.ThreatTieEpsilon * 2.0);

        (string Label, double Threat, int Key)[] tied =
        [
            ("highKeySlightlyHigher", withinEps, 2),
            ("lowKey", baseThreat, 1)
        ];
        Assert.Equal("lowKey", ThreatRanking.SelectTop(tied, static c => c.Threat, static c => c.Key)?.Item.Label);

        (string Label, double Threat, int Key)[] clearWinner =
        [
            ("lowKey", baseThreat, 1),
            ("clearHigher", aboveEps, 9)
        ];
        Assert.Equal("clearHigher", ThreatRanking.SelectTop(clearWinner, static c => c.Threat, static c => c.Key)?.Item.Label);
    }

    [Fact]
    public void HighestThreatOpponentOfReturnsNullWhenNoLivingCandidateHasPositiveThreat()
    {
        var threat = new ThreatTable();
        Unit boss = new PolicyUnitBuilder(1, Faction.Enemy).OfClass(UnitClass.Boss).Build();
        Unit playerA = new PolicyUnitBuilder(2, Faction.Player).Build();
        Unit playerB = new PolicyUnitBuilder(3, Faction.Player).Build();

        Assert.Null(threat.HighestThreatOpponentOf(boss.Id, [playerA, playerB]));
    }
}
