using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// Takes the golden run through a node on its way, back to the act map, as the smoke test's driver does: wins a
/// battle, leaves a market or an armory, takes a vault's salvage cache, rests at a forge, and makes a shrine's first
/// survivable choice the run accepts. It also walks the run on through such nodes to its next battle.
/// </summary>
internal static class RoomPassage
{
    // A battle comes within a few nodes on any route; this many means the walk went wrong.
    private const int MaxNodesToBattle = 8;

    /// <exception cref="InvalidOperationException">The node's room can't be passed, or didn't lead back to the map.</exception>
    public static void Through(RunSession run, MetaProgression meta)
    {
        if (!TryThrough(run, meta))
        {
            throw new InvalidOperationException("The golden run's battle ended in Defeat.");
        }
    }

    /// <summary>Attempts to pass the current room back to the map; returns false if an active battle ends in non-victory.</summary>
    public static bool TryThrough(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(run);
        RunPhase phase = run.GetSnapshot().Phase;
        switch (phase)
        {
            case RunPhase.InBattle:
                if (!RoomBattle.TryWin(run, meta))
                {
                    return false;
                }
                break;
            case RunPhase.VoidMarket:
                RoomRequire.Succeeded(run.LeaveShop(), "leaving the market");
                break;
            case RunPhase.ArmoryRelay:
                RoomRequire.Succeeded(run.LeaveArmoryRelay(), "leaving the armory");
                break;
            case RunPhase.TreasureVault:
                RoomRequire.Succeeded(run.ClaimVaultSalvageCache(), "taking the vault's salvage cache");
                break;
            case RunPhase.ForgeCamp:
                RoomRequire.Succeeded(run.UseForgeRest(), "resting at the forge");
                break;
            case RunPhase.AnomalyShrine:
                ChooseAtShrine(run);
                break;
            default:
                throw new InvalidOperationException($"The golden run can't pass a node that opened {phase}.");
        }

        RunPhase after = run.GetSnapshot().Phase;
        if (after != RunPhase.MapNavigation)
        {
            throw new InvalidOperationException($"Passing a {phase} node left the golden run in {after}, not on the map.");
        }

        return true;
    }

    /// <summary>
    /// Walks the run on towards a skirmish, passing the rooms on the way, until a node opens a battle, and returns that
    /// battle.
    /// </summary>
    /// <exception cref="InvalidOperationException">The run met no battle, or a room on the way couldn't be passed.</exception>
    public static BattleSession ToNextBattle(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(run);
        for (int nodes = 0; nodes < MaxNodesToBattle; nodes++)
        {
            MapNodeId next = RoomRoute.Next(run.GetSnapshot().Map, MapNodeType.Skirmish);
            RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
            if (run.ActiveBattle is { } battle)
            {
                return battle;
            }

            Through(run, meta);
        }

        throw new InvalidOperationException($"The run met no battle in {MaxNodesToBattle} nodes.");
    }

    /// <summary>
    /// Wins the run's battle and arms the run with its spoils, so it meets a later boss with more than its starter deck:
    /// the spoils claimed (see <see cref="ClaimAllSpoils"/>) and the stash's gear mounted.
    /// </summary>
    /// <exception cref="InvalidOperationException">The run has no battle, or the battle was lost, or a claim was refused.</exception>
    public static void WinAndArm(RunSession run, MetaProgression meta)
    {
        RoomBattle.Fight(run, meta);
        ClaimAllSpoils(run);
        EquipStashGear(run);
    }

    /// <summary>
    /// Claims the won battle's relic, else its gear, and its card, then closes the reward. The card is a hero when one is
    /// offered, else a promoted card, else the first.
    /// </summary>
    /// <exception cref="InvalidOperationException">The battle left no reward open, or a claim was refused.</exception>
    public static void ClaimAllSpoils(RunSession run)
    {
        ArgumentNullException.ThrowIfNull(run);
        BattleRewardSnapshot reward = run.GetSnapshot().PhaseState.PendingReward
            ?? throw new InvalidOperationException("The won battle left no reward to claim.");

        if (reward.MajorSpoils.Relic is { Claimed: false, Forfeited: false })
        {
            RoomRequire.Succeeded(run.ClaimRewardRelic(), "claiming the battle's relic");
        }
        else if (reward.MajorSpoils.Item is { Claimed: false, Forfeited: false })
        {
            RoomRequire.Succeeded(run.ClaimRewardItem(), "claiming the battle's gear");
        }

        FinishCardAndReward(run);
    }

    // A reward whose card is already claimed, or that offers none, is left as it is; a claim that is refused throws.
    private static void FinishCardAndReward(RunSession run)
    {
        if (run.GetSnapshot().PhaseState.PendingReward is { CardClaimed: false, CardChoices.Count: > 0 } after)
        {
            OfferedCardSnapshot pick = after.CardChoices.FirstOrDefault(static c => c.IsHero)
                ?? after.CardChoices.FirstOrDefault(static c => PromotionTiers.IsPromoted(c.StartingTier))
                ?? after.CardChoices[0];
            RoomRequire.Succeeded(run.ClaimRewardCard(pick.CardDefId), "claiming the battle's card");
        }

        if (run.GetSnapshot().Phase == RunPhase.BattleReward)
        {
            RoomRequire.Succeeded(run.FinishReward(), "leaving the battle's reward");
        }
    }

    /// <summary>Mounts stashed Cybernetic Gear onto the commander and then onto deck units while slots remain open.</summary>
    public static void EquipStashGear(RunSession run)
    {
        ArgumentNullException.ThrowIfNull(run);
        while (NextGearMount(run.GetSnapshot()) is { } mount)
        {
            RoomRequire.Succeeded(
                mount.Card is { } card ? run.EquipItemOnCard(card, mount.Item) : run.EquipItemOnCommander(mount.Item),
                "equipping stash gear");
        }
    }

    // The gear the stash's first item mounts on next, the commander before the deck's units, or none while the run is off
    // its map, the stash is empty or no slot is open.
    private static GearMount? NextGearMount(RunSnapshot snapshot)
    {
        if (snapshot.Phase != RunPhase.MapNavigation || snapshot.Inventory.ItemStash.Count == 0)
        {
            return null;
        }

        ItemDefId item = snapshot.Inventory.ItemStash[0];
        if (snapshot.Commander.HasFreeItemSlot)
        {
            return new GearMount(item, Card: null);
        }

        RunCardSnapshot? unit = snapshot.Inventory.Deck.FirstOrDefault(static c => c.Loadout.Gear is { CanCarryItems: true, HasFreeItemSlot: true });
        return unit is null ? null : new GearMount(item, unit.RunCardId);
    }

    private sealed record GearMount(ItemDefId Item, RunCardId? Card);

    private static void ChooseAtShrine(RunSession run)
    {
        RunSnapshot snapshot = run.GetSnapshot();
        AnomalyEventSnapshot shrine = snapshot.PhaseState.ActiveEvent
            ?? throw new InvalidOperationException("The shrine shows no event.");
        int currentHp = snapshot.Commander.CurrentHp;
        IEnumerable<int> choices = shrine.Choices
            .Where(static c => c.CanChoose)
            .OrderBy(c => currentHp + c.Definition.Resources.HpDelta <= 0)
            .Select(static c => c.Index);
        if (!choices.Any(choice => run.ResolveAnomalyChoice(choice).Succeeded))
        {
            throw new InvalidOperationException($"The shrine accepted none of its {shrine.Choices.Count} choices.");
        }
    }
}
