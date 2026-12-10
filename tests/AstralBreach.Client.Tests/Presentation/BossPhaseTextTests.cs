using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BossPhaseTextTests
{
    [Theory]
    [InlineData(BossSquadOrder.FocusWeakest, "Squad order: Focus your weakest unit")]
    [InlineData(BossSquadOrder.FocusCaster, "Squad order: Focus your highest-Mana unit")]
    [InlineData(BossSquadOrder.FocusAggressor, "Squad order: Focus top aggressor")]
    public void SquadOrdersReadFromThePlayersPointOfView(BossSquadOrder order, string expectedClause)
    {
        BossPhaseDefinition phase = Phase(order, abilityDescription: null);

        Assert.Contains(expectedClause, BossPhaseText.CardBody(phase), StringComparison.Ordinal);
    }

    [Fact]
    public void AnAbilityDescriptionEndingWithAPeriodDoesNotProduceADoublePeriod()
    {
        BossPhaseDefinition phase = Phase(BossSquadOrder.None, abilityDescription: "Deals 20 Flux damage.");

        string body = BossPhaseText.CardBody(phase);

        Assert.DoesNotContain("..", body, StringComparison.Ordinal);
        Assert.EndsWith("Deals 20 Flux damage.", body, StringComparison.Ordinal);
    }

    private static BossPhaseDefinition Phase(BossSquadOrder order, string? abilityDescription) => new(
        Name: "Overdrive",
        HpThresholdPercent: 0.5,
        MovementArchetype: MovementArchetype.Vanguard,
        TargetingPriority: TargetingPriority.Nearest,
        Transition: new BossPhaseTransition(SurgeNextWave: false, ClearThreat: false, SquadOrder: order),
        TransitionEffects: [],
        PhaseAbility: abilityDescription is null
            ? null
            : new AbilityDefinition(new AbilityDefId("ab_test"), "Pulse", abilityDescription, []));
}
