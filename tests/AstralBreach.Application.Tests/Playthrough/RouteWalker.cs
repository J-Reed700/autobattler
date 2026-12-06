using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>
/// Plays a run along routes through its maps, entering each node and taking the first sensible action in the room it
/// opens. Every action it takes must succeed: the walker asserts as it goes, so a run that can't be played fails the test
/// that plays it.
/// </summary>
internal sealed class RouteWalker
{
    private readonly SimpleBattlePlayer _battlePlayer;

    public RouteWalker(IContentCatalog catalog) => _battlePlayer = new SimpleBattlePlayer(catalog);

    /// <summary>
    /// Plays the first act along <paramref name="firstActPath"/>, then each act the run moves on to by the shortest route
    /// to its boss, until the run ends.
    /// </summary>
    public void WalkWholeRun(RunSession session, IReadOnlyList<MapNodeId> firstActPath, RunVisits visits)
    {
        WalkPath(session, firstActPath, visits);

        while (session.GetSnapshot().Phase == RunPhase.ActTransition)
        {
            if (LeaveActTransition(session) == RunPhase.Victory)
            {
                break;
            }

            List<MapNodeId> nextActPath = RoutePlanner.FindAnyPathToBoss(session.GetSnapshot().Map);
            Assert.NotEmpty(nextActPath);
            WalkPath(session, nextActPath, visits);
        }
    }

    private static RunPhase LeaveActTransition(RunSession session)
    {
        ActTransitionSnapshot? transition = session.GetSnapshot().PhaseState.PendingActTransition;
        Assert.NotNull(transition);
        if (transition.CanExtract && !session.Catalog.Encounters.Values.Any(static e => e.ActNumber == RunActs.Total))
        {
            Assert.Equal(RunOperationError.None, session.ExtractFromBreachThreshold().Error);
            Assert.Equal(RunPhase.Victory, session.GetSnapshot().Phase);
            return RunPhase.Victory;
        }

        if (transition.RelicChoices.Count > 0 && !transition.ClaimedRelicId.HasValue)
        {
            Assert.Equal(RunOperationError.None, session.ClaimActTransitionRelic(transition.RelicChoices[0]).Error);
        }

        Assert.Equal(RunOperationError.None, session.ProceedToNextAct().Error);
        Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
        return RunPhase.MapNavigation;
    }

    private void WalkPath(RunSession session, IReadOnlyList<MapNodeId> path, RunVisits visits)
    {
        foreach (MapNodeId nodeId in path)
        {
            if (session.GetSnapshot().Phase is RunPhase.Victory or RunPhase.Defeat or RunPhase.ActTransition)
            {
                break;
            }

            Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
            Assert.Equal(RunOperationError.None, session.SelectMapNode(nodeId).Error);
            PlayRoom(session, session.GetSnapshot(), visits);
        }
    }

    private void PlayRoom(RunSession session, RunSnapshot room, RunVisits visits)
    {
        switch (room.Phase)
        {
            case RunPhase.InBattle:
                FightBattle(session, visits);
                break;
            case RunPhase.ForgeCamp:
                visits.RecordForgeVisit();
                UseForge(session, room);
                break;
            case RunPhase.VoidMarket:
                visits.RecordMarketVisit();
                ShopForACard(session, room);
                break;
            case RunPhase.AnomalyShrine:
                visits.RecordShrineVisit();
                ResolveShrine(session, room);
                break;
            case RunPhase.TreasureVault:
                OpenVault(session, room);
                break;
            case RunPhase.ArmoryRelay:
                VisitArmory(session, room);
                break;
            default:
                throw new InvalidOperationException($"The walker has no way to play a node that opens {room.Phase}.");
        }
    }

    private void FightBattle(RunSession session, RunVisits visits)
    {
        _battlePlayer.PlayToCompletion(session.ActiveBattle!);
        Assert.Equal(RunOperationError.None, session.CompleteActiveBattle(TestHelpers.NoOwnedCosmetics).Error);

        RunSnapshot afterBattle = session.GetSnapshot();
        if (afterBattle.Phase == RunPhase.BattleReward)
        {
            visits.RecordBattleRewardClaimed();
            ClaimReward(session, afterBattle.PhaseState.PendingReward);
        }
    }

    private static void ClaimReward(RunSession session, BattleRewardSnapshot? reward)
    {
        Assert.NotNull(reward);
        if (reward.CardChoices.Count > 0)
        {
            Assert.Equal(RunOperationError.None, session.ClaimRewardCard(reward.CardChoices[0].CardDefId).Error);
        }

        if (reward.MajorSpoils.Relic is not null)
        {
            Assert.Equal(RunOperationError.None, session.ClaimRewardRelic().Error);
        }

        Assert.Equal(RunOperationError.None, session.FinishReward().Error);
        Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
    }

    /// <summary>Upgrades the first card that has no upgrade, or rests when every card has one.</summary>
    private static void UseForge(RunSession session, RunSnapshot room)
    {
        RunCardSnapshot? upgradable = room.Inventory.Deck.FirstOrDefault(static c => c.Loadout.UpgradeLevel == 0);
        RunOperationResult used = upgradable is not null
            ? session.UseForgeUpgrade(upgradable.RunCardId)
            : session.UseForgeRest();

        Assert.Equal(RunOperationError.None, used.Error);
        Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
    }

    /// <summary>Buys the first card the run can pay for, if any, and leaves.</summary>
    private static void ShopForACard(RunSession session, RunSnapshot room)
    {
        Assert.NotNull(room.PhaseState.ActiveShop);
        ShopCardOfferSnapshot? affordable = room.PhaseState.ActiveShop.Cards
            .FirstOrDefault(o => !o.IsPurchased && o.Price.Amount <= room.Inventory.Salvage);
        if (affordable is not null)
        {
            Assert.Equal(RunOperationError.None, session.BuyShopCard(affordable.OfferIndex).Error);
        }

        Assert.Equal(RunOperationError.None, session.LeaveShop().Error);
        Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
    }

    private static void ResolveShrine(RunSession session, RunSnapshot room)
    {
        Assert.NotNull(room.PhaseState.ActiveEvent);
        int choice = PickSafeAnomalyChoiceIndex(room.PhaseState.ActiveEvent, room.Inventory.Salvage);
        Assert.Equal(RunOperationError.None, session.ResolveAnomalyChoice(choice).Error);
    }

    private static void OpenVault(RunSession session, RunSnapshot room)
    {
        Assert.NotNull(room.PhaseState.ActiveVault);
        Assert.Equal(RunOperationError.None, session.ClaimVaultSalvageCache().Error);
        Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
    }

    /// <summary>Claims the first piece of gear on offer, or leaves when there is none.</summary>
    private static void VisitArmory(RunSession session, RunSnapshot room)
    {
        ArmoryRelaySnapshot? armory = room.PhaseState.ActiveArmory;
        Assert.NotNull(armory);
        RunOperationResult visited = armory.GearChoices.Count > 0
            ? session.ClaimArmoryGear(armory.GearChoices[0])
            : session.LeaveArmoryRelay();

        Assert.Equal(RunOperationError.None, visited.Error);
        Assert.Equal(RunPhase.MapNavigation, session.GetSnapshot().Phase);
    }

    /// <summary>
    /// The first choice the run can pay for that costs it no health, else the first it can pay for: the walker needs a
    /// shrine resolved, not the best resolution. Throws when the run can pay for none, since no choice could resolve it.
    /// </summary>
    private static int PickSafeAnomalyChoiceIndex(AnomalyEventDefinition anomaly, int currentSalvage)
    {
        for (int i = 0; i < anomaly.Choices.Count; i++)
        {
            AnomalyChoiceDefinition choice = anomaly.Choices[i];
            if (choice.Resources.SalvageDelta >= -currentSalvage && choice.Resources.HpDelta >= 0 && choice.Resources.MaxHpDelta >= 0)
            {
                return i;
            }
        }

        for (int i = 0; i < anomaly.Choices.Count; i++)
        {
            if (anomaly.Choices[i].Resources.SalvageDelta >= -currentSalvage)
            {
                return i;
            }
        }

        throw new InvalidOperationException($"The run has {currentSalvage} salvage, and none of the choices of shrine {anomaly.Id} is one it can pay for.");
    }
}
