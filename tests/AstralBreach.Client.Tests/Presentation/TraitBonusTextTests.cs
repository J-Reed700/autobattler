using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

/// <summary>
/// The bonus text of every trait at every tier, written out as the game has always shown it: the client writes it from
/// the bonus values, so a changed value that would make it lie changes the text here first.
/// </summary>
public sealed class TraitBonusTextTests
{
    [Theory]
    [InlineData(UnitTrait.Aegis, -1, "(2) +25% Shield  (4) +60% & +12 Pulse Shield")]
    [InlineData(UnitTrait.Aegis, 0, "(2) +25% Shield  (4) +60% & +12 Pulse Shield")]
    [InlineData(UnitTrait.Aegis, 1, "+25% Allied Shielding")]
    [InlineData(UnitTrait.Aegis, 2, "+60% Shielding & +12 Team Shield/Pulse")]
    [InlineData(UnitTrait.Aegis, 3, "+60% Shielding & +12 Team Shield/Pulse")]
    [InlineData(UnitTrait.Flux, -1, "(2) +30% Mana/+15% Flux DMG  (4) +65%/+35%")]
    [InlineData(UnitTrait.Flux, 0, "(2) +30% Mana/+15% Flux DMG  (4) +65%/+35%")]
    [InlineData(UnitTrait.Flux, 1, "+30% Mana Regen & +15% Flux DMG")]
    [InlineData(UnitTrait.Flux, 2, "+65% Mana Regen & +35% Flux DMG")]
    [InlineData(UnitTrait.Flux, 3, "+65% Mana Regen & +35% Flux DMG")]
    [InlineData(UnitTrait.Swarm, -1, "(2) +4 ATK & 2 Spore Skitterers  (4) +10 ATK & 4 Spore Skitterers")]
    [InlineData(UnitTrait.Swarm, 0, "(2) +4 ATK & 2 Spore Skitterers  (4) +10 ATK & 4 Spore Skitterers")]
    [InlineData(UnitTrait.Swarm, 1, "+4 Swarm ATK & 2 Spore Skitterer Respawns/Pulse")]
    [InlineData(UnitTrait.Swarm, 2, "+10 Swarm ATK & 4 Spore Skitterer Respawns/Pulse")]
    [InlineData(UnitTrait.Swarm, 3, "+10 Swarm ATK & 4 Spore Skitterer Respawns/Pulse")]
    [InlineData(UnitTrait.Blight, -1, "(2) 3 Flux/stack DoT  (4) 5 Flux/stack DoT")]
    [InlineData(UnitTrait.Blight, 0, "(2) 3 Flux/stack DoT  (4) 5 Flux/stack DoT")]
    [InlineData(UnitTrait.Blight, 1, "Blight burns 3 Flux/stack/s (decays 1/s)")]
    [InlineData(UnitTrait.Blight, 2, "Blight burns 5 Flux/stack/s (decays 1/s)")]
    [InlineData(UnitTrait.Blight, 3, "Blight burns 5 Flux/stack/s (decays 1/s)")]
    [InlineData(UnitTrait.Chrono, -1, "(2) +15% Haste  (4) +30% Haste & 2 Stasis")]
    [InlineData(UnitTrait.Chrono, 0, "(2) +15% Haste  (4) +30% Haste & 2 Stasis")]
    [InlineData(UnitTrait.Chrono, 1, "+15% Team Haste")]
    [InlineData(UnitTrait.Chrono, 2, "+30% Team Haste & 2 Enemy Stasis/Pulse")]
    [InlineData(UnitTrait.Chrono, 3, "+30% Team Haste & 2 Enemy Stasis/Pulse")]
    [InlineData(UnitTrait.Reaper, -1, "(2) +20% Crit/+25% DMG  (4) +40%/+50%")]
    [InlineData(UnitTrait.Reaper, 0, "(2) +20% Crit/+25% DMG  (4) +40%/+50%")]
    [InlineData(UnitTrait.Reaper, 1, "+20% Crit Chance & +25% Crit Damage")]
    [InlineData(UnitTrait.Reaper, 2, "+40% Crit Chance & +50% Crit Damage")]
    [InlineData(UnitTrait.Reaper, 3, "+40% Crit Chance & +50% Crit Damage")]
    [InlineData(UnitTrait.Forge, -1, "(2) +8 Forge Shield/+1 Ember  (4) +2 Embers & +25% Tier 2+ ATK/Flux")]
    [InlineData(UnitTrait.Forge, 0, "(2) +8 Forge Shield/+1 Ember  (4) +2 Embers & +25% Tier 2+ ATK/Flux")]
    [InlineData(UnitTrait.Forge, 1, "+8 Shield on Armament/Temper & +1 Ember/Pulse")]
    [InlineData(UnitTrait.Forge, 2, "+14 Forge Shield, +2 Embers/Pulse & +25% Tier 2+ ATK/Flux")]
    [InlineData(UnitTrait.Forge, 3, "+14 Forge Shield, +2 Embers/Pulse & +25% Tier 2+ ATK/Flux")]
    [InlineData(UnitTrait.Eclipse, -1, "(2) +4 Conduit/Polarity Shift  (4) +8 Conduit & +2 Burn / +12 Shield")]
    [InlineData(UnitTrait.Eclipse, 0, "(2) +4 Conduit/Polarity Shift  (4) +8 Conduit & +2 Burn / +12 Shield")]
    [InlineData(UnitTrait.Eclipse, 1, "+4 Conduit on Polarity Shift")]
    [InlineData(UnitTrait.Eclipse, 2, "+8 Conduit on Polarity Shift & +2 Solar Burn / +12 Umbral Shield")]
    [InlineData(UnitTrait.Eclipse, 3, "+8 Conduit on Polarity Shift & +2 Solar Burn / +12 Umbral Shield")]
    [InlineData(UnitTrait.Kinetic, -1, "(2) +6 Shield/+1 ATK on Hex-Shift  (4) +12/+2 & +50% Collision DMG")]
    [InlineData(UnitTrait.Kinetic, 0, "(2) +6 Shield/+1 ATK on Hex-Shift  (4) +12/+2 & +50% Collision DMG")]
    [InlineData(UnitTrait.Kinetic, 1, "+6 Shield & +1 ATK on Hex-Shift")]
    [InlineData(UnitTrait.Kinetic, 2, "+12 Shield & +2 ATK on Hex-Shift, +50% Collision DMG")]
    [InlineData(UnitTrait.Kinetic, 3, "+12 Shield & +2 ATK on Hex-Shift, +50% Collision DMG")]
    public void EachPlayerTraitDescribesItsBonusAtEachTier(UnitTrait trait, int tier, string expected) =>
        Assert.Equal(expected, TraitBonusText.Describe(trait, tier, TraitBonusTable.For(Faction.Player), FiguresOf(Faction.Player)));

    [Theory]
    [InlineData(UnitTrait.Aegis, 0, "(2) +20% Shield  (4) +40% & +8 Pulse Shield")]
    [InlineData(UnitTrait.Aegis, 1, "+20% Allied Shielding")]
    [InlineData(UnitTrait.Aegis, 2, "+40% Shielding & +8 Team Shield/Pulse")]
    [InlineData(UnitTrait.Flux, 0, "(2) +25% Mana/+12% Flux DMG  (4) +50%/+25%")]
    [InlineData(UnitTrait.Flux, 1, "+25% Mana Regen & +12% Flux DMG")]
    [InlineData(UnitTrait.Flux, 2, "+50% Mana Regen & +25% Flux DMG")]
    [InlineData(UnitTrait.Swarm, 0, "(2) +3 ATK & 1 Swarm Mite  (4) +6 ATK & 2 Swarm Mites")]
    [InlineData(UnitTrait.Swarm, 1, "+3 Swarm ATK & 1 Swarm Mite Respawns/Pulse")]
    [InlineData(UnitTrait.Swarm, 2, "+6 Swarm ATK & 2 Swarm Mite Respawns/Pulse")]
    [InlineData(UnitTrait.Blight, 0, "(2) 3 Flux/stack DoT  (4) 5 Flux/stack DoT")]
    [InlineData(UnitTrait.Blight, 1, "Blight burns 3 Flux/stack/s (decays 1/s)")]
    [InlineData(UnitTrait.Blight, 2, "Blight burns 5 Flux/stack/s (decays 1/s)")]
    [InlineData(UnitTrait.Chrono, 0, "(2) +12% Haste  (4) +24% Haste & 1 Stasis")]
    [InlineData(UnitTrait.Chrono, 1, "+12% Team Haste")]
    [InlineData(UnitTrait.Chrono, 2, "+24% Team Haste & 1 Frontline Stasis/Pulse")]
    [InlineData(UnitTrait.Reaper, 0, "(2) +15% Crit/+20% DMG  (4) +30%/+35%")]
    [InlineData(UnitTrait.Reaper, 1, "+15% Crit Chance & +20% Crit Damage")]
    [InlineData(UnitTrait.Reaper, 2, "+30% Crit Chance & +35% Crit Damage")]
    [InlineData(UnitTrait.Forge, 0, "(2) +5 Forge Unit Shield  (4) +8 Shield & +12% ATK/Flux")]
    [InlineData(UnitTrait.Forge, 1, "+5 Shield/Pulse on Forge Units")]
    [InlineData(UnitTrait.Forge, 2, "+8 Shield/Pulse on Forge Units & +12% ATK/Flux")]
    [InlineData(UnitTrait.Eclipse, 0, "(2) +1 Burn / +6 Shield  (4) +2 Burn / +12 Shield")]
    [InlineData(UnitTrait.Eclipse, 1, "+1 Solar Burn / +6 Umbral Shield on Polarity Shift")]
    [InlineData(UnitTrait.Eclipse, 2, "+2 Solar Burn / +12 Umbral Shield on Polarity Shift")]
    [InlineData(UnitTrait.Kinetic, 0, "(2) +5 Shield/+1 ATK on Hex-Shift  (4) +10/+2 & +30% Collision DMG")]
    [InlineData(UnitTrait.Kinetic, 1, "+5 Shield & +1 ATK on Hex-Shift")]
    [InlineData(UnitTrait.Kinetic, 2, "+10 Shield & +2 ATK on Hex-Shift, +30% Collision DMG")]
    public void EachEnemyTraitDescribesItsOwnBonusAtEachTier(UnitTrait trait, int tier, string expected) =>
        Assert.Equal(expected, TraitBonusText.Describe(trait, tier, TraitBonusTable.For(Faction.Enemy), FiguresOf(Faction.Enemy)));

    [Theory]
    [InlineData(Faction.Player)]
    [InlineData(Faction.Enemy)]
    public void EveryTraitHasBonusText(Faction side)
    {
        foreach (UnitTrait trait in Enum.GetValues<UnitTrait>())
        {
            Assert.NotEmpty(TraitBonusText.Describe(trait, 0, TraitBonusTable.For(side), FiguresOf(side)));
        }
    }

    [Fact]
    public void AValueOutsideTheTraitsHasNoBonusText()
    {
        const UnitTrait notATrait = (UnitTrait)99;

        ArgumentOutOfRangeException thrown =
            Assert.Throws<ArgumentOutOfRangeException>(() => TraitBonusText.Describe(notATrait, 1, TraitBonusTable.For(Faction.Player), FiguresOf(Faction.Player)));

        Assert.Equal(notATrait, thrown.ActualValue);
    }

    [Fact]
    public void ASwarmSynergyNamesTheSummonItsSnapshotCarries()
    {
        TraitSynergyFigures figures = FiguresOf(Faction.Player) with { SwarmSummonName = "Husk" };

        Assert.Equal(
            "(2) +4 ATK & 2 Husks  (4) +10 ATK & 4 Husks",
            TraitBonusText.Describe(UnitTrait.Swarm, 0, TraitBonusTable.For(Faction.Player), figures));
    }

    [Fact]
    public void ThresholdsInThePreviewAreTheSnapshotsOwn()
    {
        TraitSynergyFigures figures = FiguresOf(Faction.Player) with { Tier1Threshold = 3, Tier2Threshold = 5 };

        Assert.StartsWith("(3) ", TraitBonusText.Describe(UnitTrait.Aegis, 0, TraitBonusTable.For(Faction.Player), figures), StringComparison.Ordinal);
        Assert.Contains("  (5) ", TraitBonusText.Describe(UnitTrait.Aegis, 0, TraitBonusTable.For(Faction.Player), figures), StringComparison.Ordinal);
    }

    [Fact]
    public void ABlightBurnEveryTwoSecondsSaysSoInsteadOfPerSecond()
    {
        TraitSynergyFigures figures = FiguresOf(Faction.Player) with { BlightBurnIntervalSeconds = 2, BlightStacksShedPerBurn = 3 };

        Assert.Equal(
            "Blight burns 3 Flux/stack/2s (decays 3/2s)",
            TraitBonusText.Describe(UnitTrait.Blight, 1, TraitBonusTable.For(Faction.Player), figures));
    }

    private static TraitSynergyFigures FiguresOf(Faction side) => TestTraitFigures.For(side);
}
