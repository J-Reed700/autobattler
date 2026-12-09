using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BossAwakeningTextTests
{
    [Fact]
    public void TheTooltipAndRewardReadTheirFiguresFromThePactsSectorAndTheBounty()
    {
        BossPactTermsSnapshot pact = TestPact.Terms;
        string tooltip = BossAwakeningText.AwakenButtonTooltip(pact);
        string reward = BossAwakeningText.AwakenedReward(pact);

        Assert.Contains($"+{FigureText.PercentOver(pact.Sector.Combat.HpMultiplier)}% HP", tooltip);
        Assert.Contains($"+{FigureText.PercentOver(pact.Sector.Combat.DamageMultiplier)}% Attack", tooltip);
        Assert.Contains($"+{FigureText.PercentOver(pact.Sector.Salvage.Multiplier)}% Salvage", reward);
        Assert.Contains(SalvageAmountText.For(pact.SalvageInPlaceOfRelic), reward);
        Assert.EndsWith(reward, tooltip);
    }

    [Fact]
    public void FormattingTracksChangedDomainFiguresRatherThanHardcodedNumbers()
    {
        SectorModifierRule custom = SectorModifierRules.For(SectorModifier.Overclocked) with
        {
            Combat = SectorCombatEffect.Unchanged with { HpMultiplier = 1.35, DamageMultiplier = 1.25 },
            Salvage = new SalvageBonus(Multiplier: 1.75, Flat: 0)
        };

        string tooltip = BossAwakeningText.AwakenButtonTooltip(new BossPactTermsSnapshot(custom, SalvageInPlaceOfRelic: 321));

        Assert.Contains("+35% HP", tooltip);
        Assert.Contains("+25% Attack", tooltip);
        Assert.Contains("+75% Salvage", tooltip);
        Assert.Contains(SalvageAmountText.For(321), tooltip);
    }
}
