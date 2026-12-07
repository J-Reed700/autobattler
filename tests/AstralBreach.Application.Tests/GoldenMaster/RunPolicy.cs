using System.Globalization;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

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
    private readonly Func<RunSession, RunOperationResult> _completeBattle;
    private int _rewardsFinished;
    private int _forgeVisits;
    private int _anomalyVisits;
    private int _vaultVisits;
    private int _armoryVisits;

    /// <summary>A policy for a run played without a meta profile, as the golden runs are: the player owns no cosmetics.</summary>
    /// <param name="rotationOffset">
    /// Where each rotation starts. Runs rarely reach a node type more than once or twice, so giving each
    /// run a different offset is what lets the whole set of runs cover every option.
    /// </param>
    public RunPolicy(int rotationOffset)
        : this(rotationOffset, static session => session.CompleteActiveBattle(TestHelpers.NoOwnedCosmetics))
    {
    }

    /// <summary>
    /// A policy whose battles complete through <paramref name="completeBattle"/>, as the game completes them for a player's
    /// profile.
    /// </summary>
    /// <param name="rotationOffset">Where each rotation starts; see <see cref="RunPolicy(int)"/>.</param>
    /// <param name="completeBattle">Completes a battle the policy has fought, as the game would for the player.</param>
    public RunPolicy(int rotationOffset, Func<RunSession, RunOperationResult> completeBattle)
    {
        _completeBattle = completeBattle;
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
            RunPhase.BattleReward => TakeReward(session, RunPhaseState.Require(snapshot.PhaseState.PendingReward, snapshot.Phase)),
            RunPhase.ForgeCamp => UseForge(session, snapshot),
            RunPhase.VoidMarket => _shop.Act(session, snapshot),
            RunPhase.AnomalyShrine => ResolveAnomaly(session, snapshot),
            RunPhase.TreasureVault => OpenVault(session, RunPhaseState.Require(snapshot.PhaseState.ActiveVault, snapshot.Phase)),
            RunPhase.ArmoryRelay => VisitArmory(session, snapshot),
            RunPhase.ActTransition => AdvanceAct(session, snapshot),
            _ => throw new InvalidOperationException($"The run policy has no action for phase {snapshot.Phase}.")
        };
    }

    private string EquipOrTravel(RunSession session, RunSnapshot snapshot)
    {
        IReadOnlyList<ItemDefId> stash = snapshot.Inventory.ItemStash;
        if (stash.Count > 0 && TryEquip(session, snapshot, stash[0]) is { } equipped)
        {
            return equipped;
        }

        // Least-visited node type first spreads a run across every kind of node; ties go to the lowest id.
        MapNodeSnapshot next = snapshot.Map.Route.ReachableNodeIds
            .Select(snapshot.Map.GetNode)
            .OrderBy(n => _nodeTypeVisits.GetValueOrDefault(n.NodeType))
            .ThenBy(n => n.Id.Value)
            .First();
        _nodeTypeVisits[next.NodeType] = _nodeTypeVisits.GetValueOrDefault(next.NodeType) + 1;
        return Do(session.SelectMapNode(next.Id), Describe($"travel {next.Id.Value}"));
    }

    private static string? TryEquip(RunSession session, RunSnapshot snapshot, ItemDefId item)
    {
        if (snapshot.Commander.EquippedItemIds.Count < snapshot.Inventory.MaxItemsPerUnit)
        {
            return Do(session.EquipItemOnCommander(item), $"equip {item} on commander");
        }

        RunCardSnapshot? holder = snapshot.Inventory.Deck.FirstOrDefault(c =>
            c.Loadout.Gear.CanCarryItems &&
            c.Loadout.Gear.EquippedItemIds.Count < snapshot.Inventory.MaxItemsPerUnit);
        return holder is null
            ? null
            : Do(session.EquipItemOnCard(holder.RunCardId, item), Describe($"equip {item} on card {holder.RunCardId}"));
    }

    private string FightBattle(RunSession session)
    {
        BattleSession battle = session.ActiveBattle
            ?? throw new InvalidOperationException("Run is in battle but has no active battle session.");
        BattleRecord record = BattleAutopilot.Play(battle);
        return Do(_completeBattle(session), "battle " + record.Describe());
    }

    private string TakeReward(RunSession session, BattleRewardSnapshot reward)
    {
        if (!reward.CardClaimed && reward.CardChoices.Count > 0)
        {
            CardDefId card = reward.CardChoices[_rewardsFinished % reward.CardChoices.Count].CardDefId;
            return Do(session.ClaimRewardCard(card), $"claim card {card}");
        }

        if (TryClaimMajorSpoil(session, reward) is { } claimed)
        {
            return claimed;
        }

        _rewardsFinished++;
        return Do(session.FinishReward(), "finish reward");
    }

    // Relic and item are usually exclusive; alternate which one is preferred so runs take both kinds.
    private string? TryClaimMajorSpoil(RunSession session, BattleRewardSnapshot reward)
    {
        MajorSpoilsSnapshot spoils = reward.MajorSpoils;
        bool relicOpen = spoils.Relic is { Claimed: false } && (spoils.Item is not { Claimed: true } || spoils.AllowBoth);
        bool itemOpen = spoils.Item is { Claimed: false } && (spoils.Relic is not { Claimed: true } || spoils.AllowBoth);
        bool preferRelic = _rewardsFinished % 2 == 0;
        if (relicOpen && (preferRelic || !itemOpen))
        {
            return Do(session.ClaimRewardRelic(), $"claim relic {spoils.Relic?.Id}");
        }

        return itemOpen ? Do(session.ClaimRewardItem(), $"claim item {spoils.Item?.Id}") : null;
    }

    private string UseForge(RunSession session, RunSnapshot snapshot)
    {
        const int forgeOptions = 4;
        int option = _forgeVisits++ % forgeOptions;
        RunCardSnapshot? unupgraded = snapshot.Inventory.Deck.FirstOrDefault(c => c.Forge.Upgrade is not null);
        RunCardSnapshot? enchantable = snapshot.Inventory.Deck.FirstOrDefault(c =>
            c.Forge.CanTakeEnchantment && c.Loadout.Enchantment is null);

        if (option == 3 && TryAscendAtForge(session, snapshot) is { } ascended)
        {
            return ascended;
        }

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

    private static string? TryAscendAtForge(RunSession session, RunSnapshot snapshot)
    {
        if (snapshot.PhaseState.ActiveForge is not { } forge)
        {
            return null;
        }

        foreach (ForgeAscensionOfferSnapshot offer in forge.AscensionOffers)
        {
            if (offer.AscensionOptions.FirstOrDefault(static o => o.CanAscendNow) is not { } target)
            {
                continue;
            }

            ForgeAscensionPayment payment = offer.Sacrifices.RequiresCard
                ? ForgeAscensionPayment.WithCard(offer.Tribute, target.EligibleSacrificeCardIds[0])
                : offer.Sacrifices.RequiresGear
                    ? ForgeAscensionPayment.WithGear(offer.Tribute, offer.Sacrifices.EligibleGear[0])
                    : offer.Sacrifices.RequiresRelic
                        ? ForgeAscensionPayment.WithRelic(offer.Tribute, offer.Sacrifices.EligibleRelics[0])
                        : ForgeAscensionPayment.ResourceOnly(offer.Tribute);

            return Do(
                session.UseForgeAscend(target.TargetCardId, payment),
                Describe($"forge ascend card {target.TargetCardId} via {offer.Tribute}"));
        }

        return null;
    }

    private string ResolveAnomaly(RunSession session, RunSnapshot snapshot)
    {
        AnomalyEventDefinition anomaly = RunPhaseState.Require(snapshot.PhaseState.ActiveEvent, snapshot.Phase);
        IReadOnlyList<AnomalyChoiceDefinition> choices = anomaly.Choices;
        int start = _anomalyVisits++ % choices.Count;
        for (int offset = 0; offset < choices.Count; offset++)
        {
            int index = (start + offset) % choices.Count;
            if (choices[index].Resources.IsAffordableWith(snapshot.Inventory.Salvage))
            {
                return Do(session.ResolveAnomalyChoice(index), Describe($"anomaly choice {index}"));
            }
        }

        throw new InvalidOperationException($"No affordable choice in anomaly event {anomaly.Id}.");
    }

    private string OpenVault(RunSession session, VaultCacheSnapshot vault)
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
        ArmoryRelaySnapshot armory = RunPhaseState.Require(snapshot.PhaseState.ActiveArmory, snapshot.Phase);
        int option = _armoryVisits++ % armoryOptions;
        if (option == 0 && armory.GearChoices.Count > 0)
        {
            return Do(session.ClaimArmoryGear(armory.GearChoices[0]), $"armory gear {armory.GearChoices[0]}");
        }

        if (option == 1 && armory.RequisitionCards.Count > 0)
        {
            CardDefId card = armory.RequisitionCards[0].CardDefId;
            return Do(session.ClaimArmoryCard(card), $"armory card {card}");
        }

        if (option == 2 && snapshot.Inventory.Deck.Count > 0)
        {
            RunCardId runCardId = snapshot.Inventory.Deck[0].RunCardId;
            return Do(session.ReplicateDeckCardAtArmory(runCardId), Describe($"armory replicate card {runCardId}"));
        }

        return Do(session.LeaveArmoryRelay(), "armory leave");
    }

    private static string AdvanceAct(RunSession session, RunSnapshot snapshot)
    {
        ActTransitionSnapshot transition = RunPhaseState.Require(snapshot.PhaseState.PendingActTransition, snapshot.Phase);
        if (transition.CanExtract)
        {
            return Do(session.ExtractFromBreachThreshold(), "extract victory");
        }

        if (!transition.ClaimedRelicId.HasValue && transition.RelicChoices.Count > 0)
        {
            RelicDefId relic = transition.RelicChoices[(snapshot.Progress.ActNumber - 1) % transition.RelicChoices.Count];
            return Do(session.ClaimActTransitionRelic(relic), $"claim act relic {relic}");
        }

        return Do(session.ProceedToNextAct(), "next act");
    }

    internal static string Do(RunOperationResult result, string action)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Run policy action '{action}' was rejected: {result.Error}");
        }

        return action;
    }

    internal static string Describe(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
