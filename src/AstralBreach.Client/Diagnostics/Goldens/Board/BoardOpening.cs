using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>The board built, then bound to the boss battle the way BattleScreen starts one, cosmetics and all.</summary>
internal sealed class BoardOpening
{
    private readonly BoardStage _stage;

    public BoardOpening(BoardStage stage)
    {
        _stage = stage;
    }

    /// <summary>The first cosmetic of each slot, in slot order, so a commander's standee wears one of every kind.</summary>
    public static List<HeroCosmeticDefinition> OnePerSlot(IContentDefinitions content) =>
        content.Cosmetics.Values
            .GroupBy(c => c.Slot)
            .OrderBy(g => g.Key)
            .Select(g => g.OrderBy(c => c.Id.Value, StringComparer.Ordinal).First())
            .ToList();

    public IEnumerable<GoldenCue> Play()
    {
        yield return GoldenCue.Checkpoint("built, no battle bound");

        // BattleScreen's battle start: the commander's cosmetics, the act's theme, the setup's events dropped, a bind
        // with a reset, then the boss's arrival.
        _stage.Board.SetPlayerCommanderCosmetics(OnePerSlot(_stage.Catalog));
        _stage.Board.SetActTheme(1);
        _stage.DiscardPendingEvents();
        _stage.Refresh(resetActors: true);
        _stage.Board.TriggerBossArrivalImpact();
        foreach (GoldenCue cue in BoardWatch.UntilEffectsEnd("battle bound, the boss arrives", _stage.Board))
        {
            yield return cue;
        }

        _stage.Board.SetPlayerCommanderCosmetics([]);
        yield return GoldenCue.Checkpoint("commander cosmetics cleared");
        _stage.Board.SetPlayerCommanderCosmetics(OnePerSlot(_stage.Catalog));
        yield return GoldenCue.Checkpoint("commander cosmetics back");
    }
}
