using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>
/// Chooses random legal actions, so runs reach states the golden policy never makes: gear moved between holders, the
/// mode switched mid-run, several purchases and rerolls, rooms left early. The options a phase offers are tried in a
/// random order until the run accepts one; leaving a room is usually tried last, so rooms are used before they're left.
/// </summary>
internal sealed class RandomRunPolicy(DeterministicRng rng, MetaProgression meta)
{
    private readonly List<(string Label, Func<RunOperationResult> Act)> _options = [];
    private readonly List<(string Label, Func<RunOperationResult> Act)> _lastOptions = [];

    public string Act(RunSession session, RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Phase == RunPhase.InBattle)
        {
            return Fight(session, snapshot);
        }

        _options.Clear();
        _lastOptions.Clear();
        switch (snapshot.Phase)
        {
            case RunPhase.MapNavigation: OfferMapActions(session, snapshot); break;
            case RunPhase.BattleReward: OfferReward(session, RunPhaseState.Require(snapshot.PhaseState.PendingReward, snapshot.Phase)); break;
            case RunPhase.ForgeCamp: OfferForge(session, snapshot); break;
            case RunPhase.VoidMarket: OfferMarket(session, snapshot); break;
            case RunPhase.AnomalyShrine: OfferShrine(session, snapshot); break;
            case RunPhase.TreasureVault: OfferVault(session); break;
            case RunPhase.ArmoryRelay: OfferArmory(session, snapshot); break;
            case RunPhase.ActTransition: OfferTransition(session, snapshot); break;
            default: throw new InvalidOperationException($"The random policy has no action for phase {snapshot.Phase}.");
        }

        return TakeFirstAccepted(snapshot.Phase);
    }

    private string Fight(RunSession session, RunSnapshot snapshot)
    {
        BattleModeKind otherMode = OtherMode(snapshot);
        if (Chance(0.08) && session.SetMode(otherMode).Succeeded)
        {
            return $"set mode {otherMode} in battle";
        }

        BattleSession battle = session.ActiveBattle
            ?? throw new InvalidOperationException("Run is in battle but has no active battle session.");
        BattleRecord record = BattleAutopilot.Play(battle);
        return RunPolicy.Do(BattleCompleter.CompleteActiveBattle(session, meta), "battle " + record.Describe());
    }

    private void OfferMapActions(RunSession session, RunSnapshot snapshot)
    {
        if (Chance(0.05))
        {
            BattleModeKind otherMode = OtherMode(snapshot);
            Offer($"set mode {otherMode}", () => session.SetMode(otherMode));
        }

        IReadOnlyList<ItemDefId> stash = snapshot.Inventory.ItemStash;
        if (stash.Count > 0 && Chance(0.7))
        {
            ItemDefId item = Pick(stash);
            RunCardId runCardId = Pick(snapshot.Inventory.Deck).RunCardId;
            Offer($"equip {item} on commander", () => session.EquipItemOnCommander(item));
            Offer($"equip {item} on card {runCardId}", () => session.EquipItemOnCard(runCardId, item));
        }

        if (Chance(0.08))
        {
            OfferUnequip(session, snapshot);
        }

        foreach (MapNodeId node in snapshot.Map.Route.ReachableNodeIds)
        {
            OfferLast($"travel {node}", () => session.SelectMapNode(node));
        }
    }

    private void OfferUnequip(RunSession session, RunSnapshot snapshot)
    {
        if (snapshot.Commander.EquippedItemIds.Count > 0)
        {
            ItemDefId item = Pick(snapshot.Commander.EquippedItemIds);
            Offer($"unequip {item} from commander", () => session.UnequipItemFromCommander(item));
        }

        List<RunCardSnapshot> holders = [.. snapshot.Inventory.Deck.Where(static card => card.Loadout.Gear.EquippedItemIds.Count > 0)];
        if (holders.Count > 0)
        {
            RunCardSnapshot holder = Pick(holders);
            ItemDefId item = Pick(holder.Loadout.Gear.EquippedItemIds);
            Offer($"unequip {item} from card {holder.RunCardId}", () => session.UnequipItemFromCard(holder.RunCardId, item));
        }
    }

    private void OfferReward(RunSession session, BattleRewardSnapshot reward)
    {
        if (reward.CardChoices.Count > 0)
        {
            CardDefId card = Pick(reward.CardChoices).CardDefId;
            Offer($"claim card {card}", () => session.ClaimRewardCard(card));
        }

        Offer("claim relic", session.ClaimRewardRelic);
        Offer("claim item", session.ClaimRewardItem);
        OfferLeaving("finish reward", session.FinishReward, usuallyLast: 0.7);
    }

    private void OfferForge(RunSession session, RunSnapshot snapshot)
    {
        RunCardId runCardId = Pick(snapshot.Inventory.Deck).RunCardId;
        EnchantmentDefId enchantment = Pick(session.Catalog.Enchantments.Keys.OrderBy(static id => id.Value, StringComparer.Ordinal).ToList());
        Offer($"forge upgrade card {runCardId}", () => session.UseForgeUpgrade(runCardId));
        Offer($"forge enchant card {runCardId} with {enchantment}", () => session.UseForgeEnchant(runCardId, enchantment));
        if (snapshot.PhaseState.ActiveForge is { } forge)
        {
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
                Offer($"forge ascend card {target.TargetCardId} via {offer.Tribute}", () => session.UseForgeAscend(target.TargetCardId, payment));
            }
        }

        OfferLast("forge rest", session.UseForgeRest);
    }

    private void OfferMarket(RunSession session, RunSnapshot snapshot)
    {
        ShopSnapshot shop = RunPhaseState.Require(snapshot.PhaseState.ActiveShop, snapshot.Phase);
        foreach (int offer in shop.Cards.Select(static offer => offer.OfferIndex))
        {
            Offer($"buy card offer {offer}", () => session.BuyShopCard(offer));
        }

        foreach (int offer in shop.Relics.Select(static offer => offer.OfferIndex))
        {
            Offer($"buy relic offer {offer}", () => session.BuyShopRelic(offer));
        }

        foreach (int offer in shop.Items.Select(static offer => offer.OfferIndex))
        {
            Offer($"buy item offer {offer}", () => session.BuyShopItem(offer));
        }

        RunCardId runCardId = Pick(snapshot.Inventory.Deck).RunCardId;
        Offer($"remove card {runCardId}", () => session.RemoveShopCard(runCardId));
        if (Chance(0.5))
        {
            Offer("reroll", session.RerollShop);
        }

        OfferLeaving("leave shop", session.LeaveShop, usuallyLast: 0.85);
    }

    private void OfferShrine(RunSession session, RunSnapshot snapshot)
    {
        AnomalyEventDefinition anomaly = RunPhaseState.Require(snapshot.PhaseState.ActiveEvent, snapshot.Phase);
        foreach (int choice in Enumerable.Range(0, anomaly.Choices.Count))
        {
            Offer($"anomaly choice {choice}", () => session.ResolveAnomalyChoice(choice));
        }
    }

    private void OfferVault(RunSession session)
    {
        Offer("vault item", session.ClaimVaultItem);
        Offer("vault relic", session.ClaimVaultRelic);
        Offer("vault salvage", session.ClaimVaultSalvageCache);
    }

    private void OfferArmory(RunSession session, RunSnapshot snapshot)
    {
        ArmoryRelaySnapshot armory = RunPhaseState.Require(snapshot.PhaseState.ActiveArmory, snapshot.Phase);
        foreach (ItemDefId gear in armory.GearChoices)
        {
            Offer($"armory gear {gear}", () => session.ClaimArmoryGear(gear));
        }

        foreach (CardDefId card in armory.RequisitionCards.Select(static offered => offered.CardDefId))
        {
            Offer($"armory card {card}", () => session.ClaimArmoryCard(card));
        }

        RunCardId runCardId = Pick(snapshot.Inventory.Deck).RunCardId;
        Offer($"armory replicate card {runCardId}", () => session.ReplicateDeckCardAtArmory(runCardId));
        OfferLeaving("armory leave", session.LeaveArmoryRelay, usuallyLast: 0.6);
    }

    private void OfferTransition(RunSession session, RunSnapshot snapshot)
    {
        ActTransitionSnapshot transition = RunPhaseState.Require(snapshot.PhaseState.PendingActTransition, snapshot.Phase);
        foreach (RelicDefId relic in transition.RelicChoices)
        {
            Offer($"claim act relic {relic}", () => session.ClaimActTransitionRelic(relic));
        }

        if (transition.CanExtract)
        {
            OfferLeaving("extract victory", session.ExtractFromBreachThreshold, usuallyLast: 0.7);
        }
        else
        {
            OfferLeaving("next act", session.ProceedToNextAct, usuallyLast: 0.7);
        }
    }

    private string TakeFirstAccepted(RunPhase phase)
    {
        rng.Shuffle(_options);
        rng.Shuffle(_lastOptions);
        foreach ((string label, Func<RunOperationResult> act) in _options.Concat(_lastOptions))
        {
            if (act().Succeeded)
            {
                return label;
            }
        }

        throw new InvalidOperationException(
            $"The run accepted none of the actions offered in phase {phase}: {string.Join(", ", _options.Concat(_lastOptions).Select(static option => option.Label))}.");
    }

    private void Offer(string label, Func<RunOperationResult> act) => _options.Add((label, act));

    private void OfferLast(string label, Func<RunOperationResult> act) => _lastOptions.Add((label, act));

    private void OfferLeaving(string label, Func<RunOperationResult> act, double usuallyLast)
    {
        if (Chance(usuallyLast))
        {
            OfferLast(label, act);
        }
        else
        {
            Offer(label, act);
        }
    }

    private bool Chance(double probability) => rng.NextDouble() < probability;

    private T Pick<T>(IReadOnlyList<T> options) => options[rng.NextInt(options.Count)];

    private static BattleModeKind OtherMode(RunSnapshot snapshot) =>
        snapshot.Settings.Mode == BattleModeKind.TacticalClash ? BattleModeKind.RealtimeBlitz : BattleModeKind.TacticalClash;
}
