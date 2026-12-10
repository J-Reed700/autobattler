using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that swaps an ally with the commander (Vector Swap). With the commander hurt and an enemy beside it, the bot
/// swaps it with the ally farthest from the enemies; otherwise with an ally that is not already surrounded, a frontliner
/// before the others and the toughest first. It swaps with a banner only when nothing else stands.
/// </summary>
internal sealed class CommanderSwap : IOrderTactic
{
    /// <summary>The allies, the commander among them, the board needs before a swap.</summary>
    public const int MinAllies = 2;

    /// <summary>
    /// The share of its maximum health below which a commander with an enemy beside it is swapped away from the enemies.
    /// </summary>
    public const double RetreatHealthRatio = 0.55;

    /// <summary>The enemies beside an ally from which it counts as surrounded.</summary>
    public const int SurroundingEnemies = 3;

    public bool Takes(CardDefinition order) => CardEffects.Has<SwapAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        if (view.Allies.Length < MinAllies)
        {
            return TargetChoice.Skip;
        }

        List<UnitSnapshot> partners = Partners(view);
        UnitSnapshot partner = IsCommanderHurtAndPressured(view)
            ? partners
                .OrderByDescending(u => view.Enemies.Min(e => u.Position.DistanceTo(e.Position)))
                .ThenBy(u => Faction.Player.ForwardColumn(u.Position))
                .ThenBy(u => u.Id.Value)
                .First()
            : partners
                .OrderBy(u => view.Enemies.Count(e => u.Position.DistanceTo(e.Position) <= HexRange.Adjacent) >= SurroundingEnemies ? 1 : 0)
                .ThenByDescending(u => UnitRole.IsFrontliner(u) ? 2 : 1)
                .ThenByDescending(u => u.Stats.MaxHp)
                .ThenBy(u => u.Id.Value)
                .First();

        return TargetChoice.At(partner.Position);
    }

    private static bool IsCommanderHurtAndPressured(BoardView view) =>
        view.Snapshot.Commander.CurrentHp < view.Snapshot.Commander.MaxHp * RetreatHealthRatio && view.IsCommanderEngaged;

    // Every ally but the commander and the banners; the banners when nothing else stands. The board holds an ally besides
    // the commander, and only one commander, so the list is never empty.
    private static List<UnitSnapshot> Partners(BoardView view)
    {
        List<UnitSnapshot> fighters =
            [.. view.Allies.Where(u => u.Profile.UnitClass != UnitClass.Commander && u.Profile.UnitClass != UnitClass.Banner)];
        return fighters.Count > 0 ? fighters : [.. view.Allies.Where(u => u.Profile.UnitClass != UnitClass.Commander)];
    }
}
