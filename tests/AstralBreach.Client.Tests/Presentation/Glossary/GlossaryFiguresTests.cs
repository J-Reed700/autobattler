using System.Globalization;
using AstralBreach.Application.Rules;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Presentation.Glossary;

/// <summary>The glossary words the rules' own figures, so a rule that changes changes its text with it.</summary>
public sealed class GlossaryFiguresTests
{
    private static string BodyOf(string id) => GlossaryCatalog.Entries.Single(entry => entry.Id == id).Body;

    // Every expected figure is built from the Domain's own owner of it, never from RuleFigures or a copied literal.
    private static int Over(double multiplier) => (int)Math.Round((multiplier - 1.0) * 100.0);

    private static int Under(double multiplier) => (int)Math.Round((1.0 - multiplier) * 100.0);

    [Fact]
    public void PlasmaBurnStatesItsDamageIntervalAndDecay() =>
        Assert.Contains(
            string.Create(CultureInfo.InvariantCulture, $"Deals {PlasmaBurnHandler.DamagePerStack} Flux damage per stack every {(double)PlasmaBurnHandler.TickInterval / BattleTempo.TicksPerSecond:0.0}s, then decays by {PlasmaBurnHandler.StacksShedPerTick} stack"),
            BodyOf("plasma_burn"),
            StringComparison.Ordinal);

    [Fact]
    public void RiftBleedStatesWhatItDealsAndSheds() =>
        Assert.Contains(
            $"Deals {RiftBleedHandler.DamagePerStack} True Damage per stack whenever the afflicted unit moves or attacks, then sheds {RiftBleedHandler.StacksShedPerTrigger} stack",
            BodyOf("rift_bleed"),
            StringComparison.Ordinal);

    [Fact]
    public void OverloadStatesItsAmplificationAndItsArc() =>
        Assert.Contains(
            $"taken by {Over(Unit.OverloadDamageMultiplier)}%. The next ability hit consumes all stacks to arc {OverloadHandler.ArcDamagePerStack} Flux damage per stack to up to {OverloadHandler.MaxArcTargets} adjacent units on the target's side",
            BodyOf("overload"),
            StringComparison.Ordinal);

    [Fact]
    public void BlightStatesItsHealingCutAndItsDetonation() =>
        Assert.Contains(
            $"gains by {Under(Unit.BlightHealingMultiplier)}%. On death, detonates for {BlightHandler.DetonationDamagePerStack} Flux damage per stack",
            BodyOf("blight"),
            StringComparison.Ordinal);

    [Fact]
    public void PromoteStatesEveryFigureOfAPromotion() =>
        Assert.Contains(
            $"+{Over(UnitStats.PromotionMaxHpMultiplier)}% Max HP, +{Over(UnitStats.PromotionOffenseMultiplier)}% ATK & Flux, +{UnitStats.PromotionArmor} Armor, +{Over(UnitStats.PromotionHasteMultiplier)}% Haste",
            BodyOf("promote"),
            StringComparison.Ordinal);

    [Fact]
    public void PromoteExplainsMultiTierMergesAndLoadoutTransfer()
    {
        string body = BodyOf("promote");
        string veteranStars = PromotionStageText.Stars(PromotionTiers.Veteran);
        string apexStars = PromotionStageText.Stars(PromotionTiers.Apex);

        Assert.Contains("transfers its upgrades, Enchantment, and equipped gear", body, StringComparison.Ordinal);
        Assert.Contains($"{veteranStars} Veteran or {apexStars} Apex", body, StringComparison.Ordinal);
        Assert.Contains($"up to {apexStars} Apex", body, StringComparison.Ordinal);
    }

    [Fact]
    public void TauntAndBulwarkStateTheTauntRadius()
    {
        Assert.Contains($"within {ThreatTuning.BulwarkTauntRadius} hexes", BodyOf("taunt"), StringComparison.Ordinal);
        Assert.Contains($"{ThreatTuning.BulwarkTauntRadius}-HEX AURA", MetaOf("taunt"), StringComparison.Ordinal);
        Assert.Contains($"within {ThreatTuning.BulwarkTauntRadius} hexes", BodyOf("bulwark"), StringComparison.Ordinal);
        Assert.Contains($"within {ThreatTuning.BulwarkGuardRadius}", BodyOf("bulwark"), StringComparison.Ordinal);
        Assert.Contains($"{ThreatTuning.BulwarkThreatMultiplier:0.##}× combat threat", BodyOf("bulwark"), StringComparison.Ordinal);
    }

    [Fact]
    public void ThreatEntryStatesItsBulwarkAndHysteresisMultipliers()
    {
        string body = BodyOf("threat");
        Assert.Contains($"{ThreatTuning.BulwarkThreatMultiplier:0.##}× threat", body, StringComparison.Ordinal);
        Assert.Contains($"+{Over(ThreatTuning.MeleePullMultiplier)}% more threat in melee", body, StringComparison.Ordinal);
        Assert.Contains($"+{Over(ThreatTuning.RangedPullMultiplier)}% at range", body, StringComparison.Ordinal);
    }

    [Fact]
    public void EveryTraitEntryNamesTheThresholdsOfItsTiers() =>
        Assert.All(
            GlossaryCatalog.Entries.Where(entry => entry.Id.StartsWith("trait_", StringComparison.Ordinal)),
            entry => Assert.Contains($"({TraitSynergyService.Tier1Threshold} / {TraitSynergyService.Tier2Threshold} UNIQUE ALLIES)", entry.Meta, StringComparison.Ordinal));

    [Fact]
    public void TheBlightTraitStatesItsBurnPerStackAndInterval()
    {
        BlightBonuses blight = TraitBonusTable.For(Faction.Player).Blight;

        Assert.Contains(
            $"burn for {blight.DamagePerStack.Tier1} Flux/stack every {BlightBonuses.BurnIntervalSeconds}.0s, ({TraitSynergyService.Tier2Threshold}) Burns for {blight.DamagePerStack.Tier2} Flux/stack every {BlightBonuses.BurnIntervalSeconds}.0s",
            BodyOf("trait_blight"),
            StringComparison.Ordinal);
    }

    [Fact]
    public void TheSwarmTraitNamesNoUnitAndStatesItsFigures()
    {
        SwarmBonuses swarm = TraitBonusTable.For(Faction.Player).Swarm;

        Assert.Contains($"+{swarm.Attack.Tier1} Swarm ATK & {swarm.DeathSummonsPerPulse.Tier1} summons/pulse", BodyOf("trait_swarm"), StringComparison.Ordinal);
        Assert.DoesNotContain("Skitterer", BodyOf("trait_swarm"), StringComparison.Ordinal);
    }

    [Fact]
    public void TheAegisTraitStatesItsShieldingAndPulseShield()
    {
        AegisBonuses aegis = TraitBonusTable.For(Faction.Player).Aegis;

        Assert.Contains($"+{Over(aegis.Shielding.Tier1)}% Shielding", BodyOf("trait_aegis"), StringComparison.Ordinal);
        Assert.Contains($"+{aegis.PulseTeamShield.Tier2} Team Shield at the start of every Clash Pulse", BodyOf("trait_aegis"), StringComparison.Ordinal);
    }

    [Fact]
    public void TheReaperTraitStatesItsCritFigures()
    {
        ReaperBonuses reaper = TraitBonusTable.For(Faction.Player).Reaper;

        Assert.Contains($"+{(int)Math.Round(reaper.CritChance.Tier1 * 100.0)}% Crit Chance", BodyOf("trait_reaper"), StringComparison.Ordinal);
        Assert.Contains($"+{Over(1.0 + reaper.CritMultiplier.Tier2)}% Crit Damage", BodyOf("trait_reaper"), StringComparison.Ordinal);
    }

    [Fact]
    public void TheForgeTraitStatesTier2ArmamentShield()
    {
        ForgeBonuses forge = TraitBonusTable.For(Faction.Player).Forge;

        Assert.Contains($"+{forge.ArmamentShield.Tier2} Forge Shield", BodyOf("trait_forge"), StringComparison.Ordinal);
    }

    [Fact]
    public void BreachDepthStatesTheDepthsTheActsAndTheWaveReduction()
    {
        string body = BodyOf("breach_depth");

        Assert.Contains($"({BreachDepthModifiers.MinBreachDepth}–{BreachDepthModifiers.MaxBreachDepth}) across Acts {RunActs.First}–{RunActs.Total}", body, StringComparison.Ordinal);
        Assert.Contains($"by {BreachDepthModifiers.ForDepth(BreachDepthModifiers.MaxBreachDepth).Enemies.WavePulseReduction} Clash Pulse", body, StringComparison.Ordinal);
        Assert.Contains($"DEPTH {BreachDepthModifiers.MinBreachDepth}–{BreachDepthModifiers.MaxBreachDepth}", MetaOf("breach_depth"), StringComparison.Ordinal);
    }

    [Fact]
    public void VoidMarketStatesTheDeepestDepthsPriceRise()
    {
        double price = BreachDepthModifiers.ForDepth(BreachDepthModifiers.MaxBreachDepth).ShopPriceMultiplier;

        Assert.Contains($"raises market prices by {(int)Math.Round((price - 1.0) * 100.0)}%", BodyOf("void_market"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("elite")]
    [InlineData("boss")]
    public void EliteAndBossStateTheDepthAndBoostOfAstralSingularity(string id)
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(BreachDepthModifiers.MaxBreachDepth);
        int hp = (int)Math.Round((depth.Enemies.EliteBossHpBonusMultiplier - 1.0) * 100.0);
        int cooldown = (int)Math.Round((1.0 - depth.Enemies.EliteBossCooldownMultiplier) * 100.0);

        Assert.Contains($"Breach Depth {BreachDepthModifiers.MaxBreachDepth}", BodyOf(id), StringComparison.Ordinal);
        Assert.Contains($"+{hp}% HP and {cooldown}% shorter attack cooldowns", BodyOf(id), StringComparison.Ordinal);
    }

    [Fact]
    public void BossStatesTheActsAndThatExecuteThresholdsAreHalved()
    {
        string body = BodyOf("boss");

        Assert.Contains($"Acts {RunActs.First}–{RunActs.Total}", body, StringComparison.Ordinal);
        Assert.Contains("Execute thresholds are halved against Bosses", body, StringComparison.Ordinal);
        Assert.Equal(ExecuteRule.BossThresholdShare, RuleFigures.Current.Combat.ExecuteBossThresholdShare);
        Assert.Contains("(halved vs Bosses)", BodyOf("execute"), StringComparison.Ordinal);
    }

    [Fact]
    public void StasisStatesItsSlowItsDeepestSlowItsFreezeThresholdAndItsFreezeFromTheDomainsOwners()
    {
        string body = BodyOf("stasis");

        Assert.Contains($"by {Math.Round(StatusContainer.StasisSlowPerStack * 100)}% per stack", body, StringComparison.Ordinal);
        Assert.Contains($"up to {Math.Round(StatusContainer.StasisDeepestSlow * 100)}%", body, StringComparison.Ordinal);
        Assert.Contains($"At {StatusContainer.StasisFreezeThreshold} stacks", body, StringComparison.Ordinal);
        Assert.Contains(
            string.Create(CultureInfo.InvariantCulture, $"for {(double)StatusContainer.StasisFreezeDurationTicks / BattleTempo.TicksPerSecond:0.0}s"),
            body,
            StringComparison.Ordinal);
    }

    [Fact]
    public void TheSkirmisherStatesItsDashFromTheMovementPolicy() =>
        Assert.Contains($"dashes {SkirmisherMovementPolicy.DashHexes} hex away", BodyOf("skirmisher"), StringComparison.Ordinal);

    [Fact]
    public void TemperStatesItsPromotionCadenceFromForgeConstructTuning() =>
        Assert.Contains($"every {ForgeConstructTuning.TempersPerPromotion} Tempers", BodyOf("temper"), StringComparison.Ordinal);

    [Fact]
    public void GuardStatesItsRadiusFromThreatTuning()
    {
        Assert.Contains($"within {ThreatTuning.BulwarkGuardRadius} ", BodyOf("guard"), StringComparison.Ordinal);
        Assert.Contains($"{ThreatTuning.BulwarkGuardRadius}-HEX INTERCEPT", MetaOf("guard"), StringComparison.Ordinal);
    }

    private static string MetaOf(string id) => GlossaryCatalog.Entries.Single(entry => entry.Id == id).Meta;
}
