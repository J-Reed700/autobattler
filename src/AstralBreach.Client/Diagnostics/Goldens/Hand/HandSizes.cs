using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// Every hand size from none to ten cards, each card joining the hand in turn; then the ten cards in a dock as wide as
/// a 1080p window makes it, in one too narrow for a card and back in the game's own; then the hand emptied at once.
/// </summary>
/// <remarks>
/// The game sets no most cards a hand holds: a phase deals five or six, and some cards draw more. Ten is well past
/// the most the deck deals at once, so the fan's widest spans are all reached: its slots, the room the hand leaves,
/// and its own cap. The hands are synthesized from real opening hands, their cards renumbered so none share an id.
/// </remarks>
internal sealed class HandSizes
{
    private const int MostCards = 10;
    private const int FirstInstance = 1001;
    // A 1080p window stretched from the game's 1440 x 900 is 1600 wide, which leaves the hand 1080: past its cap.
    private const float WideDock = 1600.0f;
    // Leaves the hand 180 wide, narrower than a card and its margins.
    private const float NarrowDock = 700.0f;

    private readonly HandStage _stage;
    private readonly IReadOnlyList<CardSnapshot> _pool;

    public HandSizes(HandStage stage, IReadOnlyList<CardSnapshot> pool)
    {
        _stage = stage;
        _pool = pool;
    }

    public IEnumerable<GoldenCue> Play() => WidgetCues.InTurn(
        Grown,
        () => Resized(WideDock, $"{MostCards} cards in a dock {WideDock} wide"),
        () => Resized(NarrowDock, $"{MostCards} cards in a dock {NarrowDock} wide"),
        () => Resized(HandDock.DockSize.X, $"{MostCards} cards back in a dock {HandDock.DockSize.X} wide"),
        () => Shown(0, "every card gone at once"));

    private IEnumerable<GoldenCue> Grown()
    {
        for (int count = 0; count <= MostCards; count++)
        {
            foreach (GoldenCue cue in Shown(count, $"{count} cards"))
            {
                yield return cue;
            }
        }
    }

    private IEnumerable<GoldenCue> Shown(int count, string label)
    {
        if (_pool.Count < count)
        {
            throw new InvalidOperationException($"The pool holds {_pool.Count} cards, fewer than {count}.");
        }

        _stage.Owner.Show(_pool.Take(count).Select((card, i) => card with { InstanceId = new CardInstanceId(FirstInstance + i) }).ToList(), null);
        return WidgetCues.Settle(label);
    }

    private IEnumerable<GoldenCue> Resized(float width, string label)
    {
        _stage.Dock.Size = new Vector2(width, HandDock.DockSize.Y);
        return WidgetCues.Settle(label);
    }
}
