using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// A seeded run in each state its restore accepts, for the restore rules' tests to break one rule at a time. Every state
/// is played to by <see cref="RunPlayer"/> on the maps the game generates for the seed, then taken from the run's own
/// memento, so each is a state a player reaches.
/// </summary>
internal static class RestoreFixture
{
    public const ulong Seed = 0xC0FFEEUL;

    /// <summary>The seed's Act 1 map, which the states before the first transition are on.</summary>
    public static ActMap Map => MapFor(1);

    public static ActMap MapFor(int actNumber) => RunPlayer.MapFor(actNumber, Seed);

    /// <summary>The first node of <paramref name="type"/> on the Act 1 map, by floor then lane, that is not an apex.</summary>
    public static MapNode NodeOf(MapNodeType type) => NodeOf(Map, type);

    /// <summary>The first apex node on the Act 1 map: an Overclocked elite, whose reward allows both major spoils.</summary>
    public static MapNode ApexElite => Map.Nodes.OrderBy(static node => (node.Placement.Floor, node.Placement.Lane)).First(static node => node.IsApex);

    /// <summary>The Act 1 map with <see cref="NodeOf(MapNodeType)"/> of <paramref name="type"/> changed.</summary>
    public static ActMap MapWithNode(MapNodeType type, Func<MapNode, MapNode> change)
    {
        MapNodeId changed = NodeOf(type).Id;
        return MapWith(node => node.Id == changed ? change(node) : node);
    }

    /// <summary>The Act 1 map with every node passed through <paramref name="change"/>.</summary>
    public static ActMap MapWith(Func<MapNode, MapNode> change)
    {
        ActMap map = Map;
        return new ActMap(map.ActNumber, map.TotalFloors, map.LanesPerFloor, [.. map.Nodes.Select(change)], map.BossNodeId);
    }

    public static RunAggregate Restore(RunMemento memento, ActMap map) => RunAggregate.FromMemento(memento, map, RestoreContent.For(map));

    /// <summary>A run as <see cref="RunAggregate.StartNew"/> starts it: on the map, at no node yet.</summary>
    public static RunMemento Started() => Start().Memento();

    /// <summary>A run started at <paramref name="breachDepth"/>.</summary>
    public static RunMemento StartedAt(int breachDepth) => RunPlayer.Start(Seed, RestoreContent.CommanderUnit, breachDepth).Memento();

    /// <summary>A run of a commander so frail that <see cref="RunAggregate.StartNew"/> raises its max HP to the minimum.</summary>
    public static RunMemento StartedFrail() => RunPlayer.Start(
        Seed, RestoreContent.CommanderUnit with { BaseStats = RestoreContent.CommanderUnit.BaseStats with { MaxHp = 5 } }, breachDepth: 0).Memento();

    public static RunMemento InBattle() => Start().SelectVia(NodeOf(MapNodeType.Skirmish)).Memento();

    public static RunMemento InBattleOnElite() => Start().SelectVia(NodeOf(MapNodeType.Elite)).Memento();

    /// <summary>A floor-0 skirmish won, its spoils not yet taken.</summary>
    public static RunMemento AtReward() => Start().SelectVia(NodeOf(MapNodeType.Skirmish)).WinBattle().Memento();

    /// <summary>An elite won, which drops a relic and an item as well as cards.</summary>
    public static RunMemento AtEliteReward() => Start().SelectVia(NodeOf(MapNodeType.Elite)).WinBattle().Memento();

    /// <summary>An apex elite won and both its relic and its item claimed, which only an apex allows.</summary>
    public static RunMemento AtApexReward()
    {
        RunPlayer player = Start().SelectVia(ApexElite).WinBattle();
        return player.Do(player.Run.ClaimRewardRelic()).Do(player.Run.ClaimRewardItem()).Memento();
    }

    public static RunMemento AtForge() => Start().SelectVia(NodeOf(MapNodeType.ForgeCamp)).Memento();

    public static RunMemento AtShop() => Start().SelectVia(NodeOf(MapNodeType.VoidMarket)).Memento();

    /// <summary>The Void Market rerolled once, which raises its reroll price and counts the reroll.</summary>
    public static RunMemento AtShopRerolled()
    {
        RunPlayer player = Start().SelectVia(NodeOf(MapNodeType.VoidMarket));
        return player.Do(player.Run.RerollShop()).Memento();
    }

    public static RunMemento AtShrine() => Start().SelectVia(NodeOf(MapNodeType.AnomalyShrine)).Memento();

    public static RunMemento AtVault() => Start().SelectVia(NodeOf(MapNodeType.TreasureVault)).Memento();

    public static RunMemento AtArmory() => Start().SelectVia(NodeOf(MapNodeType.ArmoryRelay)).Memento();

    /// <summary>The vault's Salvage claimed, which returns the run to the map with the event's summary.</summary>
    public static RunMemento BackOnTheMap()
    {
        RunPlayer player = Start().SelectVia(NodeOf(MapNodeType.TreasureVault));
        return player.Do(player.Run.ClaimVaultSalvageCache()).Memento();
    }

    /// <summary>In battle on the Act 1 boss, with a unit card enchanted at the forge and gear on it and the commander.</summary>
    public static RunMemento OnTheBoss() => GearedOnTheBoss().Memento();

    /// <summary>The Act 1 boss beaten, which opens the transition to Act 2.</summary>
    public static RunMemento AtTransition() => GearedOnTheBoss().WinBattle().Memento();

    /// <summary>The Act 1 boss beaten and the first relic the transition offers claimed.</summary>
    public static RunMemento AtTransitionRelicClaimed()
    {
        RunPlayer player = GearedOnTheBoss().WinBattle();
        return player.Do(player.Run.ClaimActTransitionRelic(player.Run.PendingActTransition!.RelicChoices[0])).Memento();
    }

    /// <summary>The Act 1 boss awakened as the run sets out, then beaten, which pays its bounty on the way to Act 2.</summary>
    public static (RunMemento Memento, ActMap Map) AtTransitionFromAnAwakenedBoss()
    {
        RunPlayer player = Start();
        player.Do(player.Run.AwakenActBoss());
        player.SelectVia(player.Run.Map.GetNode(player.Run.Map.BossNodeId)).WinBattle();
        return (player.Memento(), player.Run.Map);
    }

    /// <summary>The transition <see cref="AtTransitionFromAnAwakenedBoss()"/> opens, changed by <paramref name="change"/>.</summary>
    public static (RunMemento Memento, ActMap Map) AtTransitionFromAnAwakenedBoss(Func<ActTransitionState, ActTransitionState> change)
    {
        (RunMemento memento, ActMap map) = AtTransitionFromAnAwakenedBoss();
        return (memento.WithRoom(room => room with { PendingActTransition = change(room.PendingActTransition!) }), map);
    }

    /// <summary>The Act 4 boss beaten, which opens the Void Portal transition to the last act (Act 5).</summary>
    public static (RunMemento Memento, ActMap Map) AtTransitionIntoLastAct()
    {
        RunPlayer player = GearedOnTheBossOf(RunActs.MythicFinal).WinBattle();
        return (player.Memento(), player.Run.Map);
    }

    /// <summary>In battle on the last act's boss (Act 5, the Void Dimension).</summary>
    public static (RunMemento Memento, ActMap Map) OnTheLastBoss()
    {
        RunPlayer player = GearedOnTheLastBoss();
        return (player.Memento(), player.Run.Map);
    }

    /// <summary>The last act's boss beaten: the run won, with the forge-enchanted card and the gear on it and the commander.</summary>
    public static RunAggregate WonGeared() => GearedOnTheLastBoss().WinBattle().Run;

    /// <summary>The started run with the first card of its deck, a unit, changed.</summary>
    public static RunMemento StartedWithFirstCard(Func<RunCardEntry, RunCardEntry> change) =>
        Started().WithDeck(deck => deck with { Cards = [change(deck.Cards[0]), .. deck.Cards.Skip(1)] });

    public static RunMemento AtReward(Func<BattleRewardState, BattleRewardState> change) => AtReward().WithRoom(room => room with { PendingReward = change(Reward) });

    public static RunMemento AtShop(Func<ShopState, ShopState> change) => AtShop().WithRoom(room => room with { Stops = room.Stops with { Shop = change(Shop) } });

    public static RunMemento AtTransition(Func<ActTransitionState, ActTransitionState> change) =>
        AtTransition().WithRoom(room => room with { PendingActTransition = change(Transition) });

    public static BattleRewardState Reward => AtReward().Position.Room.PendingReward!;

    public static ShopState Shop => AtShop().Position.Room.Stops.Shop!;

    public static VaultCacheState Vault => AtVault().Position.Room.Stops.Vault!;

    public static ArmoryRelayState Armory => AtArmory().Position.Room.Stops.Armory!;

    public static ForgeCampState Forge => AtForge().Position.Room.Stops.Forge!;

    public static ActTransitionState Transition => AtTransition().Position.Room.PendingActTransition!;

    private static RunPlayer Start() => RunPlayer.Start(Seed, RestoreContent.CommanderUnit, breachDepth: 0);

    private static RunPlayer GearedOnTheLastBoss() => GearedOnTheBossOf(RunActs.Total);

    /// <summary>Geared on the Act 1 boss, then each act's boss beaten and the next act entered until in battle on <paramref name="actNumber"/>'s boss.</summary>
    private static RunPlayer GearedOnTheBossOf(int actNumber)
    {
        RunPlayer player = GearedOnTheBoss();
        while (player.Run.ActNumber < actNumber)
        {
            player.WinBattle().AdvanceAct(Seed);
            player.SelectVia(player.Run.Map.GetNode(player.Run.Map.BossNodeId));
        }

        return player;
    }

    private static MapNode NodeOf(ActMap map, MapNodeType type) =>
        map.Nodes.OrderBy(static node => (node.Placement.Floor, node.Placement.Lane)).First(node => node.NodeType == type && !node.IsApex);

    /// <summary>
    /// Plays to the forge, enchants the first unit card, plays on to the boss, then puts all the gear won on the way on
    /// the commander and that card, two each.
    /// </summary>
    private static RunPlayer GearedOnTheBoss()
    {
        RunPlayer player = Start().SelectVia(NodeOf(MapNodeType.ForgeCamp));
        RunAggregate run = player.Run;
        RunCardId unitCard = run.Deck.First(static card => card.CardDefId == RestoreContent.StarterUnit).RunCardId;
        player.Do(run.UseForgeEnchant(unitCard, RestoreContent.Enchantment));
        player.SelectVia(run.Map.GetNode(run.Map.BossNodeId));
        ItemDefId[] gear = [.. run.ItemStash];
        Assert.True(gear.Length >= 2 * RunLoadout.MaxItemsPerUnit, $"The run won {gear.Length} items on the way to the boss.");
        foreach (ItemDefId item in gear.Take(RunLoadout.MaxItemsPerUnit))
        {
            player.Do(run.EquipItemOnCommander(item));
        }

        foreach (ItemDefId item in gear.Skip(RunLoadout.MaxItemsPerUnit).Take(RunLoadout.MaxItemsPerUnit))
        {
            player.Do(run.EquipItemOnCard(unitCard, item));
        }

        return player;
    }
}
