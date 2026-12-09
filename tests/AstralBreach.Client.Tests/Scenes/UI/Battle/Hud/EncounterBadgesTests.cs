using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class EncounterBadgesTests
{
    private readonly EncounterSnapshot _encounter = TestBattle.With().Encounter;

    [Fact]
    public void ABossEncounterIsTaggedBoss()
    {
        Assert.Equal(
            new EncounterBadge("BOSS", BattleTone.EnemyAccent, 0.18f, Tooltip: null),
            EncounterBadges.TierOf(_encounter with { BossFight = new BossFightSnapshot(AwakenedBy: null) }));
    }

    [Fact]
    public void AnEliteEncounterIsTaggedElite()
    {
        Assert.Equal(
            new EncounterBadge("ELITE", BattleTone.AccentBrass, 0.16f, Tooltip: null),
            EncounterBadges.TierOf(_encounter with { Tier = EncounterTier.Elite }));
    }

    [Fact]
    public void ASkirmishHasNoTierTag()
    {
        Assert.Null(EncounterBadges.TierOf(_encounter with { Tier = EncounterTier.Skirmish }));
    }

    [Fact]
    public void AnOrdinarySectorHasNoTag()
    {
        Assert.Null(EncounterBadges.SectorOf(_encounter));
    }

    [Fact]
    public void AScaledSectorWithoutAModifierReadsAsAThreat()
    {
        Assert.Equal(
            new EncounterBadge("THREAT +20% HP", BattleTone.TextSecondary, 0.13f, "Sector Hostile Scaling: +20% HP, +10% ATK"),
            EncounterBadges.SectorOf(_encounter with { EnemyScaling = new EnemyScalingSnapshot(HpBonusPercent: 20, DamageBonusPercent: 10) }));
    }

    [Fact]
    public void AModifiedSectorReadsItsModifier()
    {
        SectorModifierInfo storm = SectorModifierInfo.For(SectorModifierRules.For(SectorModifier.IonStorm));

        Assert.Equal(
            new EncounterBadge(
                storm.ShortTag,
                BattleTone.AccentBrass,
                0.13f,
                $"{storm.Title}\n{storm.CombatRule}\nBonus: {storm.RewardBonus}\nHostile Scaling: +0% HP, +0% ATK"),
            EncounterBadges.SectorOf(_encounter with { Sector = SectorModifierRules.For(SectorModifier.IonStorm) }));
    }

    [Fact]
    public void AnAwakenedBossFightPromisesItsBountyNotTheSectorsSpoils()
    {
        SectorModifierInfo pact = SectorModifierInfo.For(TestPact.Terms.Sector);
        EncounterSnapshot encounter = _encounter with { BossFight = new BossFightSnapshot(AwakenedBy: TestPact.Terms), Sector = TestPact.Terms.Sector };

        Assert.Equal(
            $"{pact.Title}\n{pact.CombatRule}\nBonus: {BossAwakeningText.AwakenedReward(TestPact.Terms)}\nHostile Scaling: +0% HP, +0% ATK",
            EncounterBadges.SectorOf(encounter)?.Tooltip);
        Assert.NotEqual(BossAwakeningText.AwakenedReward(TestPact.Terms), pact.RewardBonus);
    }

    [Fact]
    public void TheApexModifierReadsInTheEnemysColorWithItsScaling()
    {
        SectorModifierInfo apex = SectorModifierInfo.For(SectorModifierRules.For(SectorModifier.Overclocked));
        EncounterSnapshot encounter = _encounter with
        {
            Sector = SectorModifierRules.For(SectorModifier.Overclocked),
            EnemyScaling = new EnemyScalingSnapshot(HpBonusPercent: 25, DamageBonusPercent: 15)
        };

        Assert.Equal(
            new EncounterBadge(
                $"{apex.ShortTag} · +25% HP",
                BattleTone.EnemyAccent,
                0.22f,
                $"{apex.Title}\n{apex.CombatRule}\nBonus: {apex.RewardBonus}\nHostile Scaling: +25% HP, +15% ATK"),
            EncounterBadges.SectorOf(encounter));
    }
}
