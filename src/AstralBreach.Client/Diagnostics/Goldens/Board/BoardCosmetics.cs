using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Every cosmetic on the commander's standee: a round each for the second, third and later cosmetics of every slot
/// that has one, in id order, after the opening's round of the first. Then the commander wears nothing for a watch
/// long enough for its standee to animate without them, and puts the last round's cosmetics back on.
/// </summary>
internal sealed class BoardCosmetics
{
    // Long enough that the standee animates a few frames after the cosmetics it took off are freed.
    private const int BareFrames = 10;

    private readonly BoardStage _stage;

    public BoardCosmetics(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        // From here on no card is selected, so the standees' checkpoints show no card's targets or cues.
        _stage.Select(null);
        List<List<HeroCosmeticDefinition>> slots = _stage.Catalog.Cosmetics.Values
            .GroupBy(c => c.Slot)
            .OrderBy(g => g.Key)
            .Select(g => g.OrderBy(c => c.Id.Value, StringComparer.Ordinal).ToList())
            .ToList();
        int rounds = slots.Max(slot => slot.Count);
        List<HeroCosmeticDefinition> worn = [];
        for (int round = 1; round < rounds; round++)
        {
            worn = [.. slots.SelectMany(slot => slot.Skip(round).Take(1))];
            _stage.Board.SetPlayerCommanderCosmetics(worn);
            yield return GoldenCue.Checkpoint(Wearing(worn));
        }

        _stage.Board.SetPlayerCommanderCosmetics([]);
        foreach (GoldenCue cue in BoardWatch.Frames("the commander wearing nothing", BareFrames))
        {
            yield return cue;
        }

        _stage.Board.SetPlayerCommanderCosmetics(worn);
        yield return GoldenCue.Checkpoint($"{Wearing(worn)} again");

        List<HeroCosmeticDefinition> fullSet = [.. _stage.Catalog.Cosmetics.Values
            .Where(c => c.Acquisition.SetId == CosmeticSetId.CrucibleForge)
            .OrderBy(c => c.Slot)];
        _stage.Board.SetPlayerCommanderCosmetics(fullSet);
        _stage.Board.SetPlayerCommanderSetResonance(new ActiveCosmeticSetSnapshot(CosmeticSetId.CrucibleForge, 4, 4, HasResonance: true, IsComplete: true));
        yield return GoldenCue.Checkpoint("the commander wearing a complete resonant set");
        _stage.Board.SetPlayerCommanderSetResonance(null);
        yield return GoldenCue.Checkpoint("the commander set resonance cleared");
    }

    private static string Wearing(List<HeroCosmeticDefinition> worn) =>
        $"the commander wearing {string.Join(", ", worn.Select(c => c.Id.Value))}";
}
