using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

/// <summary>
/// The small run the edge-case and threshold tests play: a vanguard commander whose starter deck is three units and
/// three orders, on an act map of one room and then the boss.
/// </summary>
internal static class EdgeCaseRun
{
    public static readonly CardDefId UnitCardId = new("card_unit");
    public static readonly CardDefId OrderCardId = new("card_order");
    public static readonly RelicDefId StarterRelicId = new("relic_starter");
    public static readonly MapNodeId FirstRoomId = new(1);
    private static readonly MapNodeId BossRoomId = new(2);

    public static CommanderDefinition Commander { get; } = new(
        new CommanderDefId("cmd_guard"),
        0,
        new UnitDefId("unit_cmd_guard"),
        "Guard",
        FactionTag.Aegis,
        new CommanderBlurb("Tester", "Test commander."),
        new StartingKit(StarterRelicId, [UnitCardId, OrderCardId, UnitCardId, OrderCardId, UnitCardId, OrderCardId]));

    public static UnitDefinition CommanderUnit { get; } = new(
        Commander.UnitDefId,
        "Guard",
        new UnitProfile(UnitClass.Commander, MovementArchetype.Vanguard, TargetingPriority.Nearest, Traits: [], Footprint: UnitFootprint.Single),
        new UnitStats(100, new UnitOffense(12, 10, 1.0, 0.0, 1.5), 2, new UnitMana(100, 10.0), 0.0, 1, 12),
        Reforming: false,
        new UnitKit(InnateTriggers: []));

    /// <summary>The starter deck's two cards.</summary>
    public static IReadOnlyList<CardDefinition> Cards { get; } =
    [
        new(UnitCardId, "Trooper", "Unit", FactionTag: FactionTag.Aegis, new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, new UnitDefId("u_trooper")), Rarity: CardRarity.Starter),
        new(OrderCardId, "Strike", "Order", FactionTag: FactionTag.Aegis, new CardCost(1),
            new CardPlay(CardType.Order, CardTargetRule.AnyEnemy), Rarity: CardRarity.Starter),
    ];

    /// <summary>The commander's starting relic.</summary>
    public static IReadOnlyList<RelicDefinition> Relics { get; } =
    [
        new(StarterRelicId, "Starter Core", "Starter", Rarity: RelicRarity.Starter, FactionTag: FactionTag.Aegis),
    ];

    /// <summary>Content of the commander's unit, its relic and <paramref name="cards"/>, on <paramref name="map"/>.</summary>
    public static TestContent ContentFor(ActMap map, IEnumerable<CardDefinition> cards) =>
        TestContent.ForRun(Commander, CommanderUnit, cards, Relics, map);

    public static RunAggregate Start(ActMap map, TestContent content, ulong seed = 0x5EEDUL) =>
        TestRuns.Start(Commander, map, seed, content);

    public static CardDefinition UnitCard(string id, CardRarity rarity = CardRarity.Common) =>
        new(new CardDefId(id), id, "Unit", FactionTag: FactionTag.Aegis, new CardCost(1), new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, new UnitDefId("u_" + id)), Rarity: rarity);

    public static CardDefinition OrderCard(string id, CardRarity rarity, FactionTag factionTag = FactionTag.Aegis) =>
        new(new CardDefId(id), id, "Order", FactionTag: factionTag, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.AnyEnemy), Rarity: rarity);

    /// <summary>An act map whose first room is <paramref name="firstRoom"/> and whose second is the boss.</summary>
    public static ActMap MapOf(int actNumber, MapNodeType firstRoom) => MapOf(actNumber, firstRoom, SectorModifier.None);

    /// <summary>
    /// An act map whose first room is <paramref name="firstRoom"/>, in <paramref name="modifier"/>, and whose second is
    /// the boss. A map of the boss alone is built by <c>TestMaps.Linear</c>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="firstRoom"/> is a boss.</exception>
    public static ActMap MapOf(int actNumber, MapNodeType firstRoom, SectorModifier modifier)
    {
        if (firstRoom == MapNodeType.Boss)
        {
            throw new ArgumentOutOfRangeException(nameof(firstRoom), firstRoom, "A map of the boss alone is built by TestMaps.Linear.");
        }

        EncounterDefId? encounter = firstRoom is MapNodeType.Skirmish or MapNodeType.Elite ? new EncounterDefId("enc_first") : null;
        var first = new MapNode(FirstRoomId, new MapNodePlacement(0, 0), firstRoom, encounter, null, [BossRoomId], Modifier: modifier);
        var boss = new MapNode(BossRoomId, new MapNodePlacement(1, 0), MapNodeType.Boss, new EncounterDefId("enc_boss"), null, []);
        return new ActMap(actNumber, 2, 1, [first, boss], boss.Id);
    }
}
