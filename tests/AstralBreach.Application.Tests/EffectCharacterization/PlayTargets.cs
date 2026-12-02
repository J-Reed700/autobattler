using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The hexes a player aims a card at, by its target rule, as the battle screen sends them: a unit's hex for a
/// unit target, a board hex for a hex target, and no hex at all for an untargeted card.
/// </summary>
internal static class PlayTargets
{
    private static readonly HexCoord BoardHex = HexCoord.FromOffset(4, 3);
    private static readonly HexCoord OpenHex = HexCoord.FromOffset(2, 2);

    /// <summary>An enemy card is aimed at a sturdy and at a frail enemy, an ally card at an ally and at the commander.</summary>
    public static int Count(CardTargetRule rule) => rule is CardTargetRule.AnyEnemy or CardTargetRule.AnyAlly ? 2 : 1;

    public static HexCoord? Pick(CardTargetRule rule, ArenaRoster arena, int choice)
    {
        HarnessFaultException.ThrowIfNull(arena);
        return rule switch
        {
            CardTargetRule.AnyEnemy => EnemyHex(arena, choice == 0 ? arena.FrontEnemy : arena.FrailEnemy),
            CardTargetRule.AnyAlly => arena.PositionOf(choice == 0 ? WeakestAlly(arena) : arena.Commander),
            CardTargetRule.AnyUnit => EnemyHex(arena, arena.FrontEnemy),
            CardTargetRule.AnyHex => BoardHex,
            CardTargetRule.OpenHexForCommander => OpenHex,
            CardTargetRule.None => null,
            _ => throw new HarnessFaultException($"No order card in content aims at {rule}, so the harness has no hex for it.")
        };
    }

    // A layout without that enemy leaves none to aim at; the player can still send a board hex, as a tap on the
    // ground sends one, and the card play decides what that does.
    private static HexCoord EnemyHex(ArenaRoster arena, Unit? enemy) => enemy is null ? BoardHex : arena.PositionOf(enemy);

    // The frail ally where the layout has one, else its caster, else the commander standing alone.
    private static Unit WeakestAlly(ArenaRoster arena) => arena.FrailAlly ?? arena.Caster ?? arena.Commander;
}
