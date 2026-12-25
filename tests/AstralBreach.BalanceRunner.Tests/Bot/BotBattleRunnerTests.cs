using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class BotBattleRunnerTests
{
    [Fact]
    public void AnUndefinedBattleModeThrows()
    {
        EncounterDefinition encounter = GauntletEncounters.Resolve(ShippedContent.Catalog)[0];
        BattleRunRequest request = RealBattle.ProfileBuilder
            .Build(RealBattle.Vaelis, actNumber: 1)
            .RequestFor(TrialEncounters.AtTierFloor(encounter, RealBattle.Depth), RealBattle.Vaelis.UnitDefId, (BattleModeKind)99, seed: 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => BotBattleRunner.Run(ShippedContent.Catalog, request));
    }
}
