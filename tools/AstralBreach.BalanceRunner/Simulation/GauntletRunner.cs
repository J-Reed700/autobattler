using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Fights a commander through a fixed gauntlet, with extra copies of one card in its deck or of a card the bot never plays, with <c>fight</c> or the bot's battle.</summary>
internal sealed class GauntletRunner
{
    private const int InjectedCopies = 2;

    // The gauntlet fights the first act's encounters with the first act's deck and the rest with the second act's.
    private const int FirstActNumber = 1;
    private const int SecondActNumber = 2;

    private readonly ProgressionProfileBuilder _profiles;
    private readonly ImmutableArray<EncounterDefinition> _gauntlet;
    private readonly BattleFight _fight;

    // Every deck carries the same number of extra cards, so the same seed shuffles the baseline's and the card's alike.
    private readonly DudCardCatalog _catalog;

    public GauntletRunner(
        IContentCatalog shippedCatalog,
        ProgressionProfileBuilder profiles,
        ImmutableArray<EncounterDefinition> gauntlet,
        BattleFight? fight = null)
    {
        if (gauntlet.IsDefaultOrEmpty)
        {
            throw new ArgumentException("Gauntlet encounters cannot be empty.", nameof(gauntlet));
        }

        _profiles = profiles;
        _gauntlet = gauntlet;
        _fight = fight ?? BotBattleRunner.Run;
        _catalog = new DudCardCatalog(shippedCatalog);
    }

    /// <summary>The commander's results with the deck it has at each act, plus <see cref="InjectedCopies"/> copies of a card the bot never plays.</summary>
    public GauntletMetrics RunBaseline(CommanderDefinition commander, TrialConditions conditions) =>
        Run(commander, conditions, injectedCardId: null);

    /// <summary>The commander's results once <see cref="InjectedCopies"/> copies of <paramref name="cardId"/> are in each deck.</summary>
    public GauntletMetrics RunWithCard(CommanderDefinition commander, TrialConditions conditions, CardDefId cardId) =>
        Run(commander, conditions, cardId);

    private GauntletMetrics Run(CommanderDefinition commander, TrialConditions conditions, CardDefId? injectedCardId)
    {
        ProgressionProfile firstAct = _profiles.Build(commander, FirstActNumber);
        ProgressionProfile secondAct = _profiles.Build(commander, SecondActNumber);

        CardDefId extraCardId = injectedCardId ?? DudCardCatalog.Dud.Id;
        firstAct = firstAct.WithInjectedCopies(extraCardId, InjectedCopies);
        secondAct = secondAct.WithInjectedCopies(extraCardId, InjectedCopies);

        var tally = default(GauntletTally);
        foreach (EncounterDefinition encounter in _gauntlet)
        {
            ProgressionProfile profile = encounter.ActNumber <= FirstActNumber ? firstAct : secondAct;
            tally = FightEncounter(tally, commander, profile, encounter, conditions, injectedCardId);
        }

        return tally.MetricsOver(_gauntlet.Length * conditions.Trials);
    }

    private GauntletTally FightEncounter(
        GauntletTally total,
        CommanderDefinition commander,
        ProgressionProfile profile,
        EncounterDefinition encounter,
        TrialConditions conditions,
        CardDefId? injectedCardId)
    {
        // Each battle shrinks to its tally inside the parallel loop, so no battle's telemetry outlives its trial.
        var battles = ParallelTrials.Run(
            conditions.Trials,
            seed =>
            {
                BattleTrialOutcome outcome = _fight(
                    _catalog,
                    profile.RequestFor(
                        TrialEncounters.AtTierFloor(encounter, conditions.Depth),
                        commander.UnitDefId,
                        conditions.Mode,
                        seed));

                bool playedCard = injectedCardId.HasValue && outcome.Telemetry.GetCardPlays(injectedCardId.Value) > 0;
                return GauntletTally.Of(outcome, playedCard);
            });

        // Floating-point sums depend on their order: each encounter is summed from a fresh tally, then added to the running total.
        return total.Plus(GauntletTally.Sum(battles));
    }
}
