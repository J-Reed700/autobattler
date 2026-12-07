using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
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
        ArgumentNullException.ThrowIfNull(run);
        RunPhase phase = run.GetSnapshot().Phase;
        switch (phase)
        {
            case RunPhase.InBattle:
                RoomBattle.Win(run, meta);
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

    /// <summary>Claims the battle's relic or gear spoil and first card choice, then closes the reward.</summary>
    public static void ClaimAllSpoils(RunSession run)
    {
        ArgumentNullException.ThrowIfNull(run);
        BattleRewardSnapshot? reward = run.GetSnapshot().PhaseState.PendingReward;
        if (reward is null)
        {
            return;
        }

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

    private static void FinishCardAndReward(RunSession run)
    {
        if (run.GetSnapshot().PhaseState.PendingReward is { CardClaimed: false, CardChoices.Count: > 0 } after)
        {
            OfferedCardSnapshot pick = after.CardChoices.FirstOrDefault(static c => c.IsHero)
                ?? after.CardChoices.FirstOrDefault(static c => c.StartingTier > PromotionTiers.Base)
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
        while (TryEquipOneGear(run))
        {
        }
    }

    private static bool TryEquipOneGear(RunSession run)
    {
        RunSnapshot snapshot = run.GetSnapshot();
        if (snapshot.Phase != RunPhase.MapNavigation || snapshot.Inventory.ItemStash.Count == 0)
        {
            return false;
        }

        ItemDefId item = snapshot.Inventory.ItemStash[0];
        if (snapshot.Commander.EquippedItemIds.Count < snapshot.Inventory.MaxItemsPerUnit)
        {
            RoomRequire.Succeeded(run.EquipItemOnCommander(item), "equipping stash gear on commander");
            return true;
        }

        RunCardSnapshot? unit = snapshot.Inventory.Deck.FirstOrDefault(c =>
            c.Loadout.Gear.CanCarryItems && c.Loadout.Gear.EquippedItemIds.Count < snapshot.Inventory.MaxItemsPerUnit);
        if (unit is null)
        {
            return false;
        }

        RoomRequire.Succeeded(run.EquipItemOnCard(unit.RunCardId, item), "equipping stash gear on unit card");
        return true;
    }

    private static void ChooseAtShrine(RunSession run)
    {
        RunSnapshot snapshot = run.GetSnapshot();
        AnomalyEventDefinition shrine = snapshot.PhaseState.ActiveEvent
            ?? throw new InvalidOperationException("The shrine shows no event.");
        int currentHp = snapshot.Commander.CurrentHp;
        IEnumerable<int> choices = Enumerable.Range(0, shrine.Choices.Count)
            .OrderBy(i => currentHp + shrine.Choices[i].Resources.HpDelta <= 0);
        if (!choices.Any(choice => run.ResolveAnomalyChoice(choice).Succeeded))
        {
            throw new InvalidOperationException($"The shrine accepted none of its {shrine.Choices.Count} choices.");
        }
    }
}
