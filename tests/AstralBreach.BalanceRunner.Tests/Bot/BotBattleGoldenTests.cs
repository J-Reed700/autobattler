using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

/// <summary>
/// Golden master for the battle bot: its decisions drive every balance report, so each battle of
/// <see cref="BotBattleMatrix"/> must play out exactly as recorded. Regenerate with ASTRAL_UPDATE_GOLDEN=1 only for an
/// intended change to the bot.
/// </summary>
public sealed class BotBattleGoldenTests
{
    [Fact]
    public void EveryBattleOfTheMatrixPlaysOutAsRecorded()
    {
        List<string> lines =
        [
            .. BotBattleMatrix.Cases(ShippedCatalog.Instance)
                .AsParallel()
                .AsOrdered()
                .SelectMany(battle => BattleOutcomeLines.Of(battle, BotBattleRunner.Run(ShippedCatalog.Instance, battle.Request)))
        ];

        GoldenFile.AssertMatches("AstralBreach.BalanceRunner.Tests", "bot-battles", lines);
    }
}
