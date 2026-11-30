using System.Globalization;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// Chooses and performs one run action per call. The choices rotate through every option a phase offers
/// (rest/upgrade/enchant, relic vs item, vault and armory picks) so a handful of runs exercises each of them.
/// Any rejected action throws: the policy only asks for what the snapshot says is available.
/// </summary>
internal sealed class RunPolicy
{
    private readonly Dictionary<MapNodeType, int> _nodeTypeVisits = [];
    private readonly ShopPolicy _shop = new();
    private int _rewardsFinished;
    private int _forgeVisits;
    private int _anomalyVisits;
    private int _vaultVisits;
    private int _armoryVisits;

    /// <param name="rotationOffset">
    /// Where each rotation starts. Runs rarely reach a node type more than once or twice, so giving each
    /// run a different offset is what lets the whole set of runs cover every option.
    /// </param>
    public RunPolicy(int rotationOffset)
    {
        _rewardsFinished = rotationOffset;
        _forgeVisits = rotationOffset;
        _anomalyVisits = rotationOffset;
        _vaultVisits = rotationOffset;
        _armoryVisits = rotationOffset;
    }

    public string Act(RunSession session, RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.Phase switch
        {
            RunPhase.MapNavigation => EquipOrTravel(session, snapshot),
            RunPhase.InBattle => FightBattle(session),
            RunPhase.BattleReward => TakeReward(session, RunPhaseState.Require(snapshot.PendingReward, snapshot.Phase)),
            RunPhase.ForgeCamp => UseForge(session, snapshot),
            RunPhase.VoidMarket => _shop.Act(session, snapshot),
            RunPhase.AnomalyShrine => ResolveAnomaly(session, snapshot),
            RunPhase.TreasureVault => OpenVault(session, RunPhaseState.Require(snapshot.ActiveVault, snapshot.Phase)),
            RunPhase.ArmoryRelay => VisitArmory(session, snapshot),
            RunPhase.ActTransition => AdvanceAct(session, snapshot),
            _ => throw new InvalidOperationException($"The run policy has no action for phase {snapshot.Phase}.")
        };
    }

    private string EquipOrTravel(RunSession session, RunSnapshot snapshot)
    {
        IReadOnlyList<ItemDefId> stash = snapshot.ItemStash ?? [];
        if (stash.Count > 0 && TryEquip(session, snapshot, stash[0]) is { } equipped)
        {
            return equipped;
        }

        // Least-visited node type first spreads a run across every kind of node; ties go to the lowest id.
        MapNode next = snapshot.ReachableNodeIds
            .Select(snapshot.Map.GetNode)
            .OrderBy(n => _nodeTypeVisits.GetValueOrDefault(n.NodeType))
            .ThenBy(n => n.Id.Value)
            .First();
        _nodeTypeVisits[next.NodeType] = _nodeTypeVisits.GetValueOrDefault(next.NodeType) + 1;
        return Do(session.SelectMapNode(next.Id), Describe($"travel {next.Id.Value}"));
    }

    private static string? TryEquip(RunSession session, RunSnapshot snapshot, ItemDefId item)
    {
        if ((snapshot.CommanderEquippedItemIds ?? []).Count < RunAggregate.MaxItemsPerUnit)
        {
            return Do(session.EquipItemOnCommander(item), $"equip {item} on commander");
        }

        RunCardSnapshot? holder = snapshot.Deck.FirstOrDefault(c =>
            c.CardType is CardType.Unit or CardType.Banner &&
            (c.EquippedItemIds ?? []).Count < RunAggregate.MaxItemsPerUnit);
        return holder is null
            ? null
            : Do(session.EquipItemOnCard(holder.RunCardId, item), Describe($"equip {item} on card {holder.RunCardId}"));
    }

    private static string FightBattle(RunSession session)
    {
        BattleSession battle = session.ActiveBattle
            ?? throw new InvalidOperationException("Run is in battle but has no active battle session.");
        BattleRecord record = BattleAutopilot.Play(battle);
        return Do(session.CompleteActiveBattle(), "battle " + record.Describe());
    }

    private string TakeReward(RunSession session, BattleRewardState reward)
    {
        if (!reward.CardClaimed && reward.CardChoices.Count > 0)
        {
            CardDefId card = reward.CardChoices[_rewardsFinished % reward.CardChoices.Count];
            return Do(session.ClaimRewardCard(card), $"claim card {card}");
        }

        if (TryClaimMajorSpoil(session, reward) is { } claimed)
        {
            return claimed;
        }

        if (reward.CosmeticReward.HasValue && !reward.CosmeticClaimed)
        {
            return Do(session.ClaimRewardCosmetic(), $"claim cosmetic {reward.CosmeticReward}");
        }

        _rewardsFinished++;
        return Do(session.FinishReward(), "finish reward");
    }

    // Relic and item are usually exclusive; alternate which one is preferred so runs take both kinds.
    private string? TryClaimMajorSpoil(RunSession session, BattleRewardState reward)
    {
        bool relicOpen = reward.RelicReward.HasValue && !reward.RelicClaimed && (!reward.ItemClaimed || reward.AllowBothMajorSpoils);
        bool itemOpen = reward.ItemReward.HasValue && !reward.ItemClaimed && (!reward.RelicClaimed || reward.AllowBothMajorSpoils);
        bool preferRelic = _rewardsFinished % 2 == 0;
        if (relicOpen && (preferRelic || !itemOpen))
        {
            return Do(session.ClaimRewardRelic(), $"claim relic {reward.RelicReward}");
        }

        return itemOpen ? Do(session.ClaimRewardItem(), $"claim item {reward.ItemReward}") : null;
    }

    private string UseForge(RunSession session, RunSnapshot snapshot)
    {
        const int forgeOptions = 3;
        int option = _forgeVisits++ % forgeOptions;
        RunCardSnapshot? unupgraded = snapshot.Deck.FirstOrDefault(c => c.UpgradeLevel == 0);
        RunCardSnapshot? enchantable = snapshot.Deck.FirstOrDefault(c =>
            c.CardType is CardType.Unit or CardType.Banner && !c.EnchantmentId.HasValue);

        if (option == 1 && unupgraded is not null)
        {
            return Do(session.UseForgeUpgrade(unupgraded.RunCardId), Describe($"forge upgrade card {unupgraded.RunCardId}"));
        }

        if (option == 2 && enchantable is not null)
        {
            EnchantmentDefId[] enchantments = session.Catalog.Enchantments.Keys
                .OrderBy(id => id.Value, StringComparer.Ordinal)
                .ToArray();
            EnchantmentDefId enchantment = enchantments[_forgeVisits % enchantments.Length];
            return Do(
                session.UseForgeEnchant(enchantable.RunCardId, enchantment),
                Describe($"forge enchant card {enchantable.RunCardId} with {enchantment}"));
        }

        return Do(session.UseForgeRest(), "forge rest");
    }

    private string ResolveAnomaly(RunSession session, RunSnapshot snapshot)
    {
        AnomalyEventDefinition anomaly = RunPhaseState.Require(snapshot.ActiveEvent, snapshot.Phase);
        IReadOnlyList<AnomalyChoiceDefinition> choices = anomaly.Choices;
        int start = _anomalyVisits++ % choices.Count;
        for (int offset = 0; offset < choices.Count; offset++)
        {
            int index = (start + offset) % choices.Count;
            if (choices[index].SalvageDelta >= 0 || snapshot.Salvage >= -choices[index].SalvageDelta)
            {
                return Do(session.ResolveAnomalyChoice(index), Describe($"anomaly choice {index}"));
            }
        }

        throw new InvalidOperationException($"No affordable choice in anomaly event {anomaly.Id}.");
    }

    private string OpenVault(RunSession session, VaultCacheState vault)
    {
        const int vaultOptions = 3;
        int option = _vaultVisits++ % vaultOptions;
        if (option == 0 && vault.OfferedItemId.HasValue)
        {
            return Do(session.ClaimVaultItem(), $"vault item {vault.OfferedItemId}");
        }

        if (option == 1 && vault.OfferedRelicId.HasValue)
        {
            return Do(session.ClaimVaultRelic(), $"vault relic {vault.OfferedRelicId}");
        }

        return Do(session.ClaimVaultSalvageCache(), "vault salvage");
    }

    private string VisitArmory(RunSession session, RunSnapshot snapshot)
    {
        const int armoryOptions = 4;
        ArmoryRelayState armory = RunPhaseState.Require(snapshot.ActiveArmory, snapshot.Phase);
        int option = _armoryVisits++ % armoryOptions;
        if (option == 0 && armory.GearChoices.Count > 0)
        {
            return Do(session.ClaimArmoryGear(armory.GearChoices[0]), $"armory gear {armory.GearChoices[0]}");
        }

        if (option == 1 && armory.RequisitionCards.Count > 0)
        {
            return Do(session.ClaimArmoryCard(armory.RequisitionCards[0]), $"armory card {armory.RequisitionCards[0]}");
        }

        if (option == 2 && snapshot.Deck.Count > 0)
        {
            int runCardId = snapshot.Deck[0].RunCardId;
            return Do(session.ReplicateDeckCardAtArmory(runCardId), Describe($"armory replicate card {runCardId}"));
        }

        return Do(session.LeaveArmoryRelay(), "armory leave");
    }

    private static string AdvanceAct(RunSession session, RunSnapshot snapshot)
    {
        ActTransitionState transition = RunPhaseState.Require(snapshot.PendingActTransition, snapshot.Phase);
        if (!transition.ClaimedRelicId.HasValue && transition.RelicChoices.Count > 0)
        {
            RelicDefId relic = transition.RelicChoices[(snapshot.ActNumber - 1) % transition.RelicChoices.Count];
            return Do(session.ClaimActTransitionRelic(relic), $"claim act relic {relic}");
        }

        return Do(session.ProceedToNextAct(), "next act");
    }

    internal static string Do(RunOperationResult result, string action)
    {
        if (!result.Success)
        {
            throw new InvalidOperationException($"Run policy action '{action}' was rejected: {result.Message}");
        }

        return action;
    }

    internal static string Describe(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
