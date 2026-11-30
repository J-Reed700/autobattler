using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Playthrough;

/// <summary>
/// Plays a battle's opening Command Phase with whatever the hand can afford, taking each card's first target.
/// Unlike <see cref="SimpleBattlePlayer"/> it picks no best card or hex: it checks that any commander's opening hand can be played.
/// </summary>
internal static class OpeningCommandPhase
{
    private const int MaxPasses = 8;

    /// <summary>Plays one affordable card per pass until a pass plays none, and returns how many cards were played.</summary>
    public static int PlayAffordableCards(BattleSession battle)
    {
        int cardsPlayed = 0;
        for (int pass = 0; pass < MaxPasses; pass++)
        {
            BattleSnapshot snapshot = battle.GetSnapshot();
            if (snapshot.Flow.Outcome != BattleOutcome.InProgress || snapshot.Flow.Phase != BattlePhase.Command)
            {
                break;
            }

            if (!PlayFirstPlayableCard(battle, snapshot))
            {
                break;
            }

            cardsPlayed++;
        }

        return cardsPlayed;
    }

    private static bool PlayFirstPlayableCard(BattleSession battle, BattleSnapshot snapshot)
    {
        foreach (CardSnapshot card in snapshot.Deck.Hand.Where(static c => c.Cost.IsAffordable))
        {
            HexCoord? target = FirstTarget(battle, snapshot, card);
            bool isDeployment = card.Profile.CardType is CardType.Unit or CardType.Banner;
            if (isDeployment && (!target.HasValue || !battle.IsValidPlayerDeployHex(target.Value)))
            {
                continue;
            }

            if (battle.Execute(new PlayCardCommand(card.InstanceId, target)).Succeeded)
            {
                return true;
            }
        }

        return false;
    }

    private static HexCoord? FirstTarget(BattleSession battle, BattleSnapshot snapshot, CardSnapshot card) =>
        card.Profile.CardType switch
        {
            CardType.Unit or CardType.Banner => battle.Board.Hexes.FirstOrDefault(battle.IsValidPlayerDeployHex),
            CardType.Augment => FirstUnitOf(snapshot, Faction.Player)?.Position,
            CardType.Order => FirstOrderTarget(battle, snapshot, card.Profile.TargetRule),
            _ => throw new ArgumentOutOfRangeException(nameof(card), card.Profile.CardType, "The opening phase has no target for this kind of card.")
        };

    private static HexCoord? FirstOrderTarget(BattleSession battle, BattleSnapshot snapshot, CardTargetRule rule) =>
        rule switch
        {
            CardTargetRule.None => null,
            CardTargetRule.AnyEnemy or CardTargetRule.AnyUnit => FirstUnitOf(snapshot, Faction.Enemy)?.Position,
            CardTargetRule.AnyAlly => snapshot.Battlefield.Units.FirstOrDefault(static u => u.Faction == Faction.Player && u.Profile.UnitClass != UnitClass.Commander)?.Position
                                      ?? FirstUnitOf(snapshot, Faction.Player)?.Position,
            CardTargetRule.AnyHex => FirstUnitOf(snapshot, Faction.Enemy)?.Position ?? HexCoord.FromOffset(2, 2),
            CardTargetRule.OpenHexForCommander => battle.Board.Hexes.FirstOrDefault(hex => snapshot.Battlefield.UnitAt(hex) is null),

            // This phase has never aimed an order with these rules: it tries the card with no target.
            CardTargetRule.DeployOrPromoteHex or CardTargetRule.EmptyDeployHex => null,
            _ => throw new ArgumentOutOfRangeException(nameof(rule), rule, "The opening phase has no target for an order with this rule.")
        };

    private static UnitSnapshot? FirstUnitOf(BattleSnapshot snapshot, Faction faction) =>
        snapshot.Battlefield.Units.FirstOrDefault(u => u.Faction == faction);
}
