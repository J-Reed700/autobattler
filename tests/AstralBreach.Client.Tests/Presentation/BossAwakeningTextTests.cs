using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BossAwakeningTextTests
{
    [Fact]
    public void TooltipAndRewardBonusReadFiguresFromTheSuppliedSectorRule()
    {
        SectorModifierRule overclocked = SectorModifierRules.For(SectorModifier.Overclocked);
        string tooltip = BossAwakeningText.AwakenButtonTooltip(overclocked);
        string reward = BossAwakeningText.BossOverclockRewardBonus(overclocked);

        Assert.Contains($"+{FigureText.PercentOver(overclocked.Combat.HpMultiplier)}% HP", tooltip);
        Assert.Contains($"+{FigureText.PercentOver(overclocked.Combat.DamageMultiplier)}% Attack", tooltip);
        Assert.Contains($"+{FigureText.PercentOver(overclocked.Salvage.Multiplier)}% Salvage", reward);
        Assert.Contains("guaranteed bonus Relic", reward);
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

        string tooltip = BossAwakeningText.AwakenButtonTooltip(custom);

        Assert.Contains("+35% HP", tooltip);
        Assert.Contains("+25% Attack", tooltip);
        Assert.Contains("+75% Salvage", tooltip);
    }
}
