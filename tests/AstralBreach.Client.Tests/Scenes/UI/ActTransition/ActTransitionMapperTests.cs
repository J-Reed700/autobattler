using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Scenes.UI.ActTransition;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.ActTransition;

public sealed class ActTransitionMapperTests
{
    private readonly ArmorySamples _samples = new(ShippedContent.Catalog);

    private static ActTransitionAwardsSnapshot Repaired => new(SalvageAwarded: 25, HpRestored: 10, MaxHpBonus: 0, AwakenedBounty: null);

    // A boss offers three relics at most.
    private static IReadOnlyList<RelicDefId> ThreeRelics => [new("nanite_hive"), new("astral_reactor"), new("astral_crown")];

    [Fact]
    public void WithoutAPendingTransitionThereIsNothingToShow()
    {
        Assert.Throws<InvalidOperationException>(() => ActTransitionMapper.Map(_samples.Run(Inventory([]), armory: null), _samples.Catalog));
    }

    [Fact]
    public void ARunWithAPendingTransitionShowsTheNextActsBackdropAndTheBossTrophy()
    {
        var trophy = new CosmeticDefId("cos_frame_chrono_jade");
        RunSnapshot run = AtTransition(Transition([], claimed: null) with { CosmeticReward = trophy });

        ActTransitionModel model = ActTransitionMapper.Map(run, _samples.Catalog);

        Assert.Equal(StarChartTheme.GetActBackdropKey(2), model.BackdropKey);
        Assert.Equal(trophy, model.Trophy);
        Assert.Equal(_samples.Commander.Id, model.CommanderId);
    }

    [Fact]
    public void TheHeaderNamesTheActCompletedAndTheActAhead()
    {
        TransitionHeaderModel header = ActTransitionMapper.Header(Transition([], claimed: null), totalActs: 3);

        Assert.Equal("ACT I COMPLETE  ·  SECTOR BREACHED", header.Eyebrow);
        Assert.Equal(StarChartTheme.GetActTitle(2), header.Title);
        Assert.Equal(
            $"Act 2 of 3 — {StarChartTheme.GetActSubtitle(2)}. Systems repaired and tactical manifest synchronized for descent.",
            header.Subtitle);
    }

    [Theory]
    [InlineData(1, "ACT I COMPLETE  ·  SECTOR BREACHED")]
    [InlineData(2, "ACT II COMPLETE  ·  SECTOR BREACHED")]
    public void TheEyebrowNamesTheCompletedActInRomanNumerals(int completedAct, string eyebrow)
    {
        ActTransitionSnapshot transition = Transition([], claimed: null) with { CompletedActNumber = completedAct, NextActNumber = completedAct + 1 };

        Assert.Equal(eyebrow, ActTransitionMapper.Header(transition, totalActs: 3).Eyebrow);
    }

    [Fact]
    public void TheAct3BreachThresholdOffersExtractionAndMythicDescent()
    {
        ActTransitionSnapshot transition = Transition([], claimed: null) with { CompletedActNumber = 3, NextActNumber = 4, Threshold = new(ActTransitionKind.BreachThreshold, CanExtract: true) };
        ActTransitionModel model = ActTransitionMapper.Map(AtTransition(transition), _samples.Catalog);

        Assert.Equal(transition.Threshold, model.Threshold);
        Assert.Equal("bg_act4_mythic_breach", model.BackdropKey);
        Assert.Equal("ACT III COMPLETE  ·  BREACH THRESHOLD", model.Header.Eyebrow);
        Assert.Equal(StarChartTheme.GetActTitle(4), model.Header.Title);
        Assert.Contains("Extract now", model.Header.Subtitle);
    }

    [Fact]
    public void TheAct4VoidPortalOffersMythicExtractionAndVoidDimensionEntry()
    {
        ActTransitionSnapshot transition = Transition([], claimed: null) with { CompletedActNumber = 4, NextActNumber = 5, Threshold = new(ActTransitionKind.VoidPortal, CanExtract: true) };
        ActTransitionModel model = ActTransitionMapper.Map(AtTransition(transition), _samples.Catalog);

        Assert.Equal(transition.Threshold, model.Threshold);
        Assert.Equal("bg_act5_void_dimension", model.BackdropKey);
        Assert.Equal("ACT IV CONQUERED  ·  VOID PORTAL OPENED", model.Header.Eyebrow);
        Assert.Equal(StarChartTheme.GetActTitle(5), model.Header.Title);
        Assert.Contains("BEYOND THE ASTRAL BREACH", model.Header.Subtitle);
    }

    [Fact]
    public void ATransitionAfterTheLastActFailsLoudly()
    {
        ActTransitionSnapshot transition = Transition([], claimed: null) with { CompletedActNumber = 5, NextActNumber = 6 };

        Assert.Throws<ArgumentOutOfRangeException>(() => ActTransitionMapper.Header(transition, totalActs: 5));
    }

    [Fact]
    public void AnUnclaimedVaultOffersEachOfItsRelics()
    {
        TransitionVaultModel vault = ActTransitionMapper.Vault(Transition(ThreeRelics, claimed: null), _samples.Catalog);

        Assert.Equal("SANCTUM ARMORY  ·  SELECT ONE BOSS RELIC", vault.Status);
        Assert.Equal(TransitionTone.TextSecondary, vault.StatusTone);
        Assert.False(vault.Depleted);
        Assert.Equal(ThreeRelics, vault.Dossiers.Select(dossier => dossier.Id));
        Assert.All(vault.Dossiers, dossier => Assert.Equal(RelicDossierState.Offered, dossier.State));
    }

    [Fact]
    public void OnceARelicIsClaimedTheOthersAreUnavailable()
    {
        TransitionVaultModel vault = ActTransitionMapper.Vault(Transition(ThreeRelics, claimed: ThreeRelics[1]), _samples.Catalog);

        Assert.Equal("SANCTUM ARMORY  ·  BOSS RELIC ACQUIRED", vault.Status);
        Assert.Equal(TransitionTone.HpGreen, vault.StatusTone);
        Assert.Equal(
            [RelicDossierState.Unavailable, RelicDossierState.Claimed, RelicDossierState.Unavailable],
            vault.Dossiers.Select(dossier => dossier.State));
    }

    [Fact]
    public void AVaultWithNoRelicsIsDepleted()
    {
        TransitionVaultModel vault = ActTransitionMapper.Vault(Transition([], claimed: null), _samples.Catalog);

        Assert.Equal("SANCTUM ARMORY  ·  VAULT DEPLETED", vault.Status);
        Assert.True(vault.Depleted);
        Assert.Empty(vault.Dossiers);
    }

    [Fact]
    public void AVaultOfferingARelicTheCatalogLacksFailsLoudly()
    {
        ActTransitionSnapshot transition = Transition([new("nanite_hive"), new("relic_never_made")], claimed: null);

        Assert.Throws<KeyNotFoundException>(() => ActTransitionMapper.Vault(transition, _samples.Catalog));
    }

    [Fact]
    public void ADossierShowsItsRelicUnderItsRarity()
    {
        RelicDefinition hive = _samples.Catalog.GetRelic(new RelicDefId("nanite_hive"));

        RelicDossierModel dossier = ActTransitionMapper.Dossier(hive, claimedRelicId: null);

        Assert.Equal(
            new RelicDossierModel(hive.Id, "BOSS RELIC", hive.Name, hive.Description, CardArtResolver.ResolveRelicKey(hive.Name, hive.Description), RelicDossierState.Offered),
            dossier);
    }

    [Fact]
    public void ReadinessShowsTheHullTheSalvageTheDeckAndTheDepth()
    {
        TransitionReadinessModel readiness = ActTransitionMapper.Readiness(_samples.Run(Inventory([_samples.Catalog.DeckCard(4, _samples.Banner)]), armory: null), Repaired, _samples.Catalog);

        Assert.Equal("60/75  (+10 REPAIRED)", readiness.Hull);
        Assert.Equal(TransitionTone.HpGreen, readiness.HullTone);
        Assert.Equal("120 ◈  (+25 ◈)", readiness.Salvage);
        Assert.Equal("1 CARDS", readiness.Deck);
        Assert.Equal("D0 STANDARD BREACH", readiness.Depth);
        Assert.Null(readiness.AwakenedBounty);
    }

    [Fact]
    public void AMaxHullBonusIsNamedAndNoSalvageAwardIsLeftOut()
    {
        var awards = new ActTransitionAwardsSnapshot(SalvageAwarded: 0, HpRestored: 10, MaxHpBonus: 5, AwakenedBounty: null);

        TransitionReadinessModel readiness = ActTransitionMapper.Readiness(_samples.Run(Inventory([]), armory: null), awards, _samples.Catalog);

        Assert.Equal("60/75  (+10 HP, +5 MAX)", readiness.Hull);
        Assert.Equal("120 ◈", readiness.Salvage);
    }

    [Fact]
    public void ALowHullIsShownInTheEnemyRed()
    {
        RunSnapshot run = _samples.Run(Inventory([]), armory: null);
        RunSnapshot low = run with { Commander = run.Commander with { CurrentHp = 26 } };

        Assert.Equal(TransitionTone.EnemyAccent, ActTransitionMapper.Readiness(low, Repaired, _samples.Catalog).HullTone);
    }

    [Fact]
    public void ReadinessNamesTheRelicAnAwakenedBossGranted()
    {
        var relicId = new RelicDefId("nanite_hive");
        var awards = Repaired with { AwakenedBounty = new AwakenedBountySnapshot(relicId, Salvage: 0) };

        TransitionReadinessModel readiness = ActTransitionMapper.Readiness(_samples.Run(Inventory([]), armory: null), awards, _samples.Catalog);

        Assert.Equal(_samples.Catalog.GetRelic(relicId).Name, readiness.AwakenedBounty);
    }

    [Fact]
    public void ReadinessShowsTheSalvageAnAwakenedBossPaidInPlaceOfARelic()
    {
        var awards = Repaired with { AwakenedBounty = new AwakenedBountySnapshot(RelicId: null, TestPact.Terms.SalvageInPlaceOfRelic) };

        TransitionReadinessModel readiness = ActTransitionMapper.Readiness(_samples.Run(Inventory([]), armory: null), awards, _samples.Catalog);

        Assert.Equal(SalvageAmountText.Delta(TestPact.Terms.SalvageInPlaceOfRelic), readiness.AwakenedBounty);
    }

    private static ActTransitionSnapshot Transition(IReadOnlyList<RelicDefId> relics, RelicDefId? claimed) =>
        new(CompletedActNumber: 1, NextActNumber: 2, Repaired, relics, claimed, CosmeticReward: null, new ActTransitionThresholdSnapshot(ActTransitionKind.Standard, CanExtract: false));

    private RunSnapshot AtTransition(ActTransitionSnapshot transition)
    {
        RunSnapshot run = _samples.Run(Inventory([]), armory: null);
        return run with { Phase = RunPhase.ActTransition, PhaseState = run.PhaseState with { PendingActTransition = transition } };
    }
}
