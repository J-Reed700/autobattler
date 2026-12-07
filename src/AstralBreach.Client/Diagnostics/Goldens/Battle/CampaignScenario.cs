using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The campaign golden's run: Vaelis on seed 1, tactical, through the first act to its boss. The rooms it doesn't
/// show are settled off screen. Four battles are bound and played out greedily through the screen: the Scrapgate
/// Bastion, where four enemies fall in a pulse; the Scrap Garrison, an elite whose doctrine bearer falls; the Iron
/// Phalanx, where the X-cost card is clicked with no energy left, then cast; and the Scrapyard Sovereign, the boss,
/// where the hero deploys and whose victory ends the act. Three more battles are played off screen and only their
/// spoils opened. Every spoil kind is claimed, forfeited, skipped or worn on the way: see <see cref="CampaignSpoils"/>.
/// </summary>
internal sealed class CampaignScenario
{
    private const int Bastion = 1;
    private const int Garrison = 15;
    private const int Phalanx = 22;
    private const int Inquisition = 30;
    private const int Choir = 33;
    private const int Hunt = 36;
    private const int Sovereign = 43;

    private readonly BattleStage _stage;
    private readonly GreedyHand _greedy;
    private readonly RunAutopilot _pilot;
    private readonly CampaignSpoils _spoils;
    private bool _xCostRefused;

    public CampaignScenario(BattleStage stage)
    {
        _stage = stage;
        _greedy = new GreedyHand(stage);
        _pilot = new RunAutopilot(stage);
        _spoils = new CampaignSpoils(stage);
    }

    private BattleInput In => _stage.Input;

    public IEnumerable<GoldenCue> Play() => RoomSteps.InOrder(
        () => Battle(Bastion, "the Scrapgate Bastion"),
        _spoils.Bastion,
        () => _pilot.Through("the next rooms settled off screen", 6, 11),
        () => Battle(Garrison, "the Scrap Garrison"),
        _spoils.Garrison,
        () => _pilot.Through("the forge camp settled off screen", 18),
        () => Battle(Phalanx, "the Iron Phalanx"),
        _spoils.Phalanx,
        () => _pilot.Through("the vault settled off screen", 25),
        () => _pilot.BattleAt(Inquisition, "the Void Inquisition played off screen"),
        _spoils.Inquisition,
        () => _pilot.BattleAt(Choir, "the Void Choir played off screen"),
        _spoils.Choir,
        () => _pilot.BattleAt(Hunt, "the Rift Stalker Hunt played off screen"),
        _spoils.Hunt,
        () => _pilot.Through("the second forge camp settled off screen", 39),
        () => Battle(Sovereign, "the Scrapyard Sovereign"),
        XCostRefused);

    private IEnumerable<GoldenCue> Battle(int node, string name) => RoomSteps.InOrder(
        () => BattleWatch.Entered(_stage, node, $"{name} bound"),
        () => PlayOut(name),
        () => BattleWatch.End(_stage, $"{name} over"),
        () => _stage.Readouts($"{name}'s readouts"));

    // Command phases played greedily and pulses watched until the battle is decided.
    private IEnumerable<GoldenCue> PlayOut(string name)
    {
        while (_stage.Run.ActiveBattle?.GetSnapshot() is { Flow.Outcome: BattleOutcome.InProgress } snapshot)
        {
            string phase = $"{name}, command phase {snapshot.Flow.Pulse.Number + 1}";
            foreach (GoldenCue cue in _greedy.PlayHand(phase))
            {
                yield return cue;
            }

            if (_stage.Run.ActiveBattle?.GetSnapshot() is not { Flow.Outcome: BattleOutcome.InProgress })
            {
                yield break;
            }

            foreach (GoldenCue cue in RoomSteps.InOrder(
                () => SpentOut(phase),
                () => In.Click(In.Button("START CLASH"), $"{phase}: clash started"),
                () => BattleWatch.Pulse(_stage, $"{phase}: pulse over")))
            {
                yield return cue;
            }
        }
    }

    // The X-cost card clicked, the first time the greedy hand leaves one with no energy to spend on it.
    private IEnumerable<GoldenCue> SpentOut(string phase)
    {
        if (_xCostRefused ||
            _stage.Snapshot.Deck.Hand.FirstOrDefault(card => card.Cost.Energy.IsXCost && !card.Cost.IsAffordable) is not { } card)
        {
            return [];
        }

        _xCostRefused = true;
        return In.Click(In.Card(card), $"{phase}: {card.Profile.Name} clicked with no energy left");
    }

    private IEnumerable<GoldenCue> XCostRefused() => _xCostRefused
        ? []
        : throw new InvalidOperationException("No shown battle left the X-cost card in hand with no energy.");
}
