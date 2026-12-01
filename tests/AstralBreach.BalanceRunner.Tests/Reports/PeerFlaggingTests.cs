using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Reports;
using AstralBreach.BalanceRunner.Statistics;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Reports;

public sealed class PeerFlaggingTests
{
    private static readonly CommanderDefId Crowded = new("crowded");
    private static readonly CommanderDefId Sparse = new("sparse");
    private static readonly ImmutableArray<double> CrowdedImpacts = [6.0, 8.0, 10.0, 12.0, 14.0, 40.0];
    private static readonly ImmutableArray<double> SparseImpacts = [1.0, 2.0, 3.0, 4.0];

    [Fact]
    public void ACardIsFlaggedAgainstThePlayedCardsOfItsOwnCommanderAlone()
    {
        // The crowded commander's played impacts are 6, 8, 10, 12, 14 and 40: median 11, MAD 3, so 40 is above 11 + 3.5 * 1.4826 * 3.
        // Six unplayed cards at 500 would pull the median and MAD up until nothing was an outlier, if the pool took them in.
        List<MeasuredCard> measured =
        [
            .. CrowdedImpacts.Select((impact, i) => Card(Crowded, $"played_{i}", playRate: 80.0, impact)),
            .. Enumerable.Range(0, 6).Select(i => Card(Crowded, $"unplayed_{i}", playRate: 5.0, impact: 500.0)),
            .. SparseImpacts.Select((impact, i) => Card(Sparse, $"sparse_{i}", playRate: 80.0, impact)),
            Card(Sparse, "sparse_big", playRate: 80.0, impact: 900.0),
        ];

        Dictionary<string, string> flags = PeerFlagging.Flag(measured).ToDictionary(r => r.Card.CardId, r => r.Flag);

        Assert.Equal("**OP**", flags["played_5"]);
        Assert.Equal("OK", flags["played_3"]);
        Assert.All(Enumerable.Range(0, 6), i => Assert.Equal("**DEAD**", flags[$"unplayed_{i}"]));
    }

    [Fact]
    public void ACommanderWithFewerThanFivePlayedCardsHasNoOpCardsWhateverAnotherCommandersPoolHolds()
    {
        List<MeasuredCard> measured =
        [
            .. CrowdedImpacts.Select((impact, i) => Card(Crowded, $"played_{i}", playRate: 80.0, impact)),
            .. SparseImpacts.Select((impact, i) => Card(Sparse, $"sparse_{i}", playRate: 80.0, impact)),
            Card(Sparse, "sparse_unplayed", playRate: 0.0, impact: 900.0),
        ];

        Dictionary<string, string> flags = PeerFlagging.Flag(measured).ToDictionary(r => r.Card.CardId, r => r.Flag);

        Assert.All(Enumerable.Range(0, 4), i => Assert.Equal(CardAuditVerdict.NotJudged, flags[$"sparse_{i}"]));
        Assert.Equal("**DEAD**", flags["sparse_unplayed"]);
    }

    private static MeasuredCard Card(CommanderDefId commander, string id, double playRate, double impact) =>
        new(
            commander,
            new AuditedCard(id, "test", CardType.Order, CardRarity.Common, "1"),
            new CardImpactMeasure(playRate, WinDelta: 0.0, HpPercentDelta: 0.0, PulsesDelta: 0.0, ImpactScore: impact));
}
