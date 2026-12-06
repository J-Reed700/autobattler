using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The command golden's run: Solarius on seed 17, tactical. The first battle, the Knight's Watch, is toured card by
/// card and control by control, then played out and won; its spoils are a gear module, claimed, and a draft, the
/// star-paid hero taken. The second, the Salvage Picket, deals that hero with one of the two stars it costs: clicked,
/// it is refused. The battle is then played greedily and lost, which ends the run.
/// </summary>
internal sealed class CommandScenario
{
    private const int FirstBattleNode = 2;
    private const int SecondBattleNode = 6;
    private const string DraftedCard = "card_forge_star_barrage";

    private readonly BattleStage _stage;
    private readonly GreedyHand _greedy;

    public CommandScenario(BattleStage stage)
    {
        _stage = stage;
        _greedy = new GreedyHand(stage);
    }

    private BattleInput In => _stage.Input;

    public IEnumerable<GoldenCue> Play() => RoomSteps.InOrder(FirstBattle, FirstSpoils, SecondBattle);

    private IEnumerable<GoldenCue> FirstBattle() => RoomSteps.InOrder(
        () => BattleWatch.Entered(_stage, FirstBattleNode, "the first battle bound"),
        () => new CommandTour(_stage).Play(),
        () => new CommandMoves(_stage).Play(),
        () => new CommandControls(_stage).Play(),
        () => _greedy.PlayHand("the third command phase"),
        () => In.Click(In.Button("START CLASH"), "the clash started with its button"),
        () => BattleWatch.Pulse(_stage, "the third pulse over"),
        () => _greedy.PlayOut("the first battle"),
        () => BattleWatch.End(_stage, "the first battle won"),
        () => _stage.Readouts("the first battle's readouts"));

    private IEnumerable<GoldenCue> FirstSpoils() => RoomSteps.InOrder(
        () => In.Hover(In.Button("CLAIM GEAR"), "hovering the gear spoil's claim"),
        () => In.Click(In.Button("CLAIM GEAR"), "the gear claimed"),
        () => In.Hover(_stage.DraftButton(DraftedCard), "hovering the card's draft"),
        () => In.Click(_stage.DraftButton(DraftedCard), "the card drafted, spoils done"));

    private IEnumerable<GoldenCue> SecondBattle() => RoomSteps.InOrder(
        () => BattleWatch.Entered(_stage, SecondBattleNode, "the second battle bound"),
        () => ShortOfStars("the second battle"),
        () => BattleWatch.End(_stage, "the second battle lost"),
        () => _stage.Readouts("the second battle's readouts"));

    // The battle played out greedily, a star-paid card clicked the first time it is in hand with the energy but not
    // the stars to pay for it: the battle must show that refusal.
    private IEnumerable<GoldenCue> ShortOfStars(string label)
    {
        bool refused = false;
        while (_stage.Run.ActiveBattle?.GetSnapshot() is { Flow.Outcome: BattleOutcome.InProgress } snapshot)
        {
            if (!refused && snapshot.Deck.Hand.FirstOrDefault(card =>
                card.Cost is { HasEnoughEnergy: true, HasEnoughStars: false }) is { } starCard)
            {
                refused = true;
                foreach (GoldenCue cue in In.Click(In.Card(starCard), $"{label}: {starCard.Profile.Name} clicked without the stars"))
                {
                    yield return cue;
                }
            }

            foreach (GoldenCue cue in _greedy.PlayPulse($"{label}, command phase {snapshot.Flow.Pulse.Number + 1}"))
            {
                yield return cue;
            }
        }

        if (!refused)
        {
            throw new InvalidOperationException($"{label} never dealt a star-paid card short of stars.");
        }
    }

}
