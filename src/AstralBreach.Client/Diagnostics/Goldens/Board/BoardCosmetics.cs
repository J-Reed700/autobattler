using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Every cosmetic on the commander's standee: a round each for the second, third and later cosmetics of every slot
/// that has one, in id order, after the opening's round of the first. Then the commander wears nothing for a watch
/// long enough for its standee to animate without them, puts the last round's cosmetics back on, and wears a partial
/// and then a complete cosmetic set.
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
            .OrderBy(static g => CosmeticShaderCodes.SlotKind(g.Key))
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

        foreach (GoldenCue cue in ResonantSets())
        {
            yield return cue;
        }

        _stage.Board.SetPlayerCommanderSetResonance(null);
        yield return GoldenCue.Checkpoint("the commander set resonance cleared");
    }

    private IEnumerable<GoldenCue> ResonantSets()
    {
        List<HeroCosmeticDefinition> fullSet = [.. _stage.Catalog.Cosmetics.Values
            .Where(c => c.Acquisition.SetId == CosmeticSetId.CrucibleForge)
            .OrderBy(static c => CosmeticShaderCodes.SlotKind(c.Slot))];
        List<HeroCosmeticDefinition> partialSet = [.. fullSet.Take(CosmeticSetRules.ResonanceThreshold)];
        ActiveCosmeticSetSnapshot partial = ActiveSetOf(partialSet);
        if (partial.IsComplete)
        {
            throw new InvalidOperationException("The Crucible Forge pieces below a full set make a complete one.");
        }

        _stage.Board.SetPlayerCommanderCosmetics(partialSet);
        _stage.Board.SetPlayerCommanderSetResonance(partial);
        yield return GoldenCue.Checkpoint("the commander wearing a partial resonant set");

        ActiveCosmeticSetSnapshot complete = ActiveSetOf(fullSet);
        if (!complete.IsComplete)
        {
            throw new InvalidOperationException("The Crucible Forge pieces do not make a complete set.");
        }

        _stage.Board.SetPlayerCommanderCosmetics(fullSet);
        _stage.Board.SetPlayerCommanderSetResonance(complete);
        yield return GoldenCue.Checkpoint("the commander wearing a complete resonant set");
    }

    private ActiveCosmeticSetSnapshot ActiveSetOf(List<HeroCosmeticDefinition> worn) =>
        CosmeticSetSnapshots.Evaluate(worn.ToDictionary(c => c.Slot, c => c.Id), _stage.Catalog)
            ?? throw new InvalidOperationException("The Crucible Forge cosmetics do not make an active set.");

    private static string Wearing(List<HeroCosmeticDefinition> worn) =>
        $"the commander wearing {string.Join(", ", worn.Select(c => c.Id.Value))}";
}
