using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The boss pact through the session: the map's snapshot offers it until it is struck, the struck pact is saved, and the
/// boss's node then shows the pact's sector and the enemy the Domain features there.
/// </summary>
public sealed class BossPactSessionTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 42UL;
    private const int BreachDepth = 0;

    private readonly RealContentFixture _content;

    public BossPactSessionTests(RealContentFixture content) => _content = content;

    [Fact]
    public void TheMapOffersThePactUntilItIsStruck()
    {
        using var save = new RunSaveFile();
        RunSession session = _content.StartRun(save.Repository, Seed, breachDepth: BreachDepth);
        BossPactSnapshot offered = session.GetSnapshot().Map.BossPact;
        Assert.True(offered.CanAwaken);
        Assert.False(offered.IsAwakened);
        Assert.Equal(new BossPactTermsSnapshot(BossPact.Sector, AwakenedBossBounty.SalvageInPlaceOfRelic), offered.Terms);

        Assert.Equal(RunOperationError.None, session.AwakenActBoss().Error);

        BossPactSnapshot struck = session.GetSnapshot().Map.BossPact;
        Assert.False(struck.CanAwaken);
        Assert.True(struck.IsAwakened);
        Assert.Equal(RunOperationError.BossAlreadyAwakened, session.AwakenActBoss().Error);
    }

    [Fact]
    public void TheAwakenedBossFightsInThePactsSectorAndFeaturesItsBossAsTheDomainDoes()
    {
        using var save = new RunSaveFile();
        RunSession session = _content.StartRun(save.Repository, Seed, breachDepth: BreachDepth);
        RunSnapshot asleep = session.GetSnapshot();

        session.AwakenActBoss();

        RunSnapshot awake = session.GetSnapshot();
        SectorThreatSnapshot before = BossNodeOf(asleep).Threat;
        SectorThreatSnapshot after = BossNodeOf(awake).Threat;
        Assert.Equal(SectorModifier.None, before.Modifier);
        Assert.Equal(BossPact.Sector, after.Sector);
        Assert.Equal(FeaturedByTheDomain(asleep), before.Featured);
        Assert.Equal(FeaturedByTheDomain(awake), after.Featured);
        Assert.NotEqual(before.Featured, after.Featured);
    }

    [Fact]
    public void AnAwakenedBossIsSavedAndResumedAwake()
    {
        using var save = new RunSaveFile();
        RunSession session = _content.StartRun(save.Repository, Seed, breachDepth: BreachDepth);
        session.AwakenActBoss();

        RunSnapshot resumed = _content.Resume(save.Repository).GetSnapshot();

        Assert.True(resumed.Map.BossPact.IsAwakened);
        Assert.False(resumed.Map.BossPact.CanAwaken);
        Assert.Equal(BossPact.Sector, BossNodeOf(resumed).Threat.Sector);
    }

    private FeaturedEnemy? FeaturedByTheDomain(RunSnapshot run)
    {
        MapNodeSnapshot boss = BossNodeOf(run);
        EncounterDefinition encounter = _content.Catalog.GetEncounter(Assert.IsType<EncounterDefId>(boss.EncounterId));
        return EncounterTierRules.FeaturedEnemyOf(encounter, _content.Catalog.Units, run.Map.ActNumber, BreachDepth, boss.Threat.Modifier);
    }

    private static MapNodeSnapshot BossNodeOf(RunSnapshot run) => run.Map.GetNode(run.Map.BossNodeId);
}
