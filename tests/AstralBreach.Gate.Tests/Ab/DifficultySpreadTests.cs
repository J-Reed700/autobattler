using AstralBreach.Gate.Ab;

namespace AstralBreach.Gate.Tests.Ab;

public sealed class DifficultySpreadTests
{
    private const string Header = "# Matrix\n| Commander | Mode | Act | Encounter | Tier | Win% | Status |\n| --- | --- | --- | --- | --- | --- | --- |\n";
    private static readonly SpreadGroup ActOneSkirmish = new("Tactical", "1", "Skirmish");

    [Fact]
    public void CountsEachGroupsFightsByTheirStatusAsItPrints()
    {
        DifficultySpread spread = DifficultySpread.Of(BalanceReportParser.Parse(Header
            + "| vaelis | Tactical | 1 | enc_01 | Skirmish | 99% | TOO EASY (>95%) |\n"
            + "| kaelen | Tactical | 1 | enc_01 | Skirmish | 60% | BALANCED |\n"
            + "| vaelis | Tactical | 1 | enc_02 | Skirmish | 99% | TOO EASY (>95%) |\n"
            + "| vaelis | Blitz | 1 | enc_01 | Skirmish | 10% | TOO HARD (<20%) |\n"));

        Assert.Equal(2, spread.CountOf(ActOneSkirmish, "TOO EASY (>95%)"));
        Assert.Equal(1, spread.CountOf(ActOneSkirmish, "BALANCED"));
        Assert.Equal(0, spread.CountOf(ActOneSkirmish, "TOO HARD (<20%)"));
        Assert.Equal(1, spread.CountOf(new SpreadGroup("Blitz", "1", "Skirmish"), "TOO HARD (<20%)"));
        Assert.Equal<string>(["TOO EASY (>95%)", "BALANCED", "TOO HARD (<20%)"], spread.Labels);
    }

    [Fact]
    public void ACategoryAGroupNoLongerHasIsVanishedAndOneItStillHasIsNot()
    {
        DifficultySpread baseSpread = DifficultySpread.Of(BalanceReportParser.Parse(Header
            + "| vaelis | Tactical | 1 | enc_01 | Skirmish | 10% | TOO HARD (<20%) |\n"
            + "| kaelen | Tactical | 1 | enc_01 | Skirmish | 60% | BALANCED |\n"));
        DifficultySpread tipSpread = DifficultySpread.Of(BalanceReportParser.Parse(Header
            + "| vaelis | Tactical | 1 | enc_01 | Skirmish | 50% | BALANCED |\n"
            + "| kaelen | Tactical | 1 | enc_01 | Skirmish | 60% | BALANCED |\n"));

        Assert.Equal<VanishedCategory>([new VanishedCategory(ActOneSkirmish, "TOO HARD (<20%)", 1)], baseSpread.VanishedIn(tipSpread));
        Assert.Empty(tipSpread.VanishedIn(baseSpread));
    }

    [Fact]
    public void ACategoryAGroupNeverHadDoesNotVanish()
    {
        DifficultySpread baseSpread = DifficultySpread.Of(BalanceReportParser.Parse(Header
            + "| vaelis | Tactical | 1 | enc_01 | Skirmish | 10% | TOO HARD (<20%) |\n"
            + "| vaelis | Tactical | 2 | enc_09 | Elite | 60% | BALANCED |\n"));

        Assert.Empty(baseSpread.VanishedIn(baseSpread));
        Assert.Equal([ActOneSkirmish], baseSpread.VanishedIn(DifficultySpread.Of(BalanceReportParser.Parse(Header
            + "| vaelis | Tactical | 2 | enc_09 | Elite | 60% | BALANCED |\n"))).Select(vanished => vanished.Group));
    }

    [Fact]
    public void AReportWithoutTheEncounterMatrixThrows() =>
        Assert.Throws<GateException>(() => DifficultySpread.Of(BalanceReportParser.Parse("# Cards\n| CardId | Status |\n| --- | --- |\n| ember | DEAD |\n")));
}
