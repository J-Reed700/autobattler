using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>Every command that belongs to one phase, so each can be issued in the phases it doesn't belong to.</summary>
internal static class PhaseCommands
{
    public static IEnumerable<PhaseCommand> All(RunSnapshot snapshot, ContentPicks picks)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(picks);
        return Map(snapshot)
            .Concat(Battle())
            .Concat(Reward(picks))
            .Concat(Transition(picks))
            .Concat(Forge(snapshot, picks))
            .Concat(Shop(snapshot))
            .Concat(Vault())
            .Concat(Armory(snapshot, picks))
            .Concat(Shrine());
    }

    private static IEnumerable<PhaseCommand> Map(RunSnapshot snapshot)
    {
        MapNodeId node = snapshot.Map.Route.ReachableNodeIds.Count > 0 ? snapshot.Map.Route.ReachableNodeIds[0] : snapshot.Map.BossNodeId;
        yield return new(RunPhase.MapNavigation, $"travel {node.Value}", RunOperationError.WrongPhase, s => s.SelectMapNode(node));
        yield return new(RunPhase.MapNavigation, $"awaken the act's boss", RunOperationError.WrongPhase, static s => s.AwakenActBoss());
    }

    private static IEnumerable<PhaseCommand> Battle()
    {
        yield return new(RunPhase.InBattle, $"complete battle", RunOperationError.NoActiveBattle,
            static s => s.CompleteActiveBattle(FrozenSet<CosmeticDefId>.Empty));
    }

    private static IEnumerable<PhaseCommand> Reward(ContentPicks picks)
    {
        CardDefId card = picks.CardNotIn([]);
        const RunPhase owner = RunPhase.BattleReward;
        yield return new(owner, $"claim card {card}", RunOperationError.NoPendingReward, s => s.ClaimRewardCard(card));
        yield return new(owner, $"claim relic", RunOperationError.NoPendingReward, static s => s.ClaimRewardRelic());
        yield return new(owner, $"claim item", RunOperationError.NoPendingReward, static s => s.ClaimRewardItem());
        yield return new(owner, $"finish reward", RunOperationError.WrongPhase, static s => s.FinishReward());
    }

    private static IEnumerable<PhaseCommand> Transition(ContentPicks picks)
    {
        RelicDefId relic = picks.RelicNotIn([]);
        const RunPhase owner = RunPhase.ActTransition;
        yield return new(owner, $"claim act relic {relic}", RunOperationError.NoActTransition, s => s.ClaimActTransitionRelic(relic));
        yield return new(owner, $"next act", RunOperationError.WrongPhase, static s => s.ProceedToNextAct());
    }

    private static IEnumerable<PhaseCommand> Forge(RunSnapshot snapshot, ContentPicks picks)
    {
        RunCardId card = snapshot.Inventory.Deck[0].RunCardId;
        EnchantmentDefId enchantment = picks.Enchantments[0];
        const RunPhase owner = RunPhase.ForgeCamp;
        yield return new(owner, $"forge rest", RunOperationError.WrongPhase, static s => s.UseForgeRest());
        yield return new(owner, $"forge upgrade card {card}", RunOperationError.WrongPhase, s => s.UseForgeUpgrade(card));
        yield return new(owner, $"forge enchant card {card} with {enchantment}", RunOperationError.WrongPhase,
            s => s.UseForgeEnchant(card, enchantment));
    }

    private static IEnumerable<PhaseCommand> Shop(RunSnapshot snapshot)
    {
        RunCardId card = snapshot.Inventory.Deck[^1].RunCardId;
        const RunPhase owner = RunPhase.VoidMarket;
        yield return new(owner, $"buy card #0", RunOperationError.NoActiveShop, static s => s.BuyShopCard(0));
        yield return new(owner, $"buy relic #0", RunOperationError.NoActiveShop, static s => s.BuyShopRelic(0));
        yield return new(owner, $"buy item #0", RunOperationError.NoActiveShop, static s => s.BuyShopItem(0));
        yield return new(owner, $"remove card {card}", RunOperationError.NoActiveShop, s => s.RemoveShopCard(card));
        yield return new(owner, $"reroll", RunOperationError.NoActiveShop, static s => s.RerollShop());
        yield return new(owner, $"leave shop", RunOperationError.WrongPhase, static s => s.LeaveShop());
    }

    private static IEnumerable<PhaseCommand> Vault()
    {
        const RunPhase owner = RunPhase.TreasureVault;
        yield return new(owner, $"vault item", RunOperationError.NoActiveVault, static s => s.ClaimVaultItem());
        yield return new(owner, $"vault relic", RunOperationError.NoActiveVault, static s => s.ClaimVaultRelic());
        yield return new(owner, $"vault salvage", RunOperationError.NoActiveVault, static s => s.ClaimVaultSalvageCache());
    }

    private static IEnumerable<PhaseCommand> Armory(RunSnapshot snapshot, ContentPicks picks)
    {
        CardDefId card = picks.CardNotIn([]);
        RunCardId deckCard = snapshot.Inventory.Deck[0].RunCardId;
        const RunPhase owner = RunPhase.ArmoryRelay;
        if (picks.ItemNotIn([]) is { } gear)
        {
            yield return new(owner, $"armory gear {gear}", RunOperationError.NoActiveArmory, s => s.ClaimArmoryGear(gear));
        }

        yield return new(owner, $"armory card {card}", RunOperationError.NoActiveArmory, s => s.ClaimArmoryCard(card));
        yield return new(owner, $"armory replicate card {deckCard}", RunOperationError.NoActiveArmory, s => s.ReplicateDeckCardAtArmory(deckCard));
        yield return new(owner, $"armory leave", RunOperationError.WrongPhase, static s => s.LeaveArmoryRelay());
    }

    private static IEnumerable<PhaseCommand> Shrine()
    {
        yield return new(RunPhase.AnomalyShrine, $"anomaly choice 0", RunOperationError.WrongPhase, static s => s.ResolveAnomalyChoice(0));
    }
}
