using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Support;

/// <summary>
/// Stands in for the battle itself so the runner tests pin the runners' bookkeeping, not the shipped content: each seed's
/// outcome is fixed by the seed alone. The hit-point shares add up differently in other orders, and the odd seeds play the
/// <see cref="PlayedCard"/>.
/// </summary>
internal sealed class ScriptedBattles
{
    /// <summary>Seeds 1 to 5: shares whose float sum depends on the order they are added in.</summary>
    public static readonly ImmutableArray<double> HpLeftPercents = [0.1, 0.2, 1e16, -1e16, 0.3];

    /// <summary>One trial per scripted share.</summary>
    public static int Trials => HpLeftPercents.Length;

    public static readonly CardDefId PlayedCard = new("card_aegis_cleanse");

    private readonly BattleTrialOutcome _playing;
    private readonly BattleTrialOutcome _notPlaying;

    public ScriptedBattles()
    {
        // The telemetry of a real battle is the only telemetry there is; two of them, one told the card was played.
        _playing = RealBattle.Fought();
        _notPlaying = RealBattle.Fought();
        if (_notPlaying.Telemetry.GetCardPlays(PlayedCard) > 0)
        {
            throw new InvalidOperationException($"The fixture battle plays {PlayedCard}; pick another card.");
        }

        _playing.Telemetry.RecordCardPlayed(PlayedCard);
    }

    public BattleFight Fight => (_, request) => OutcomeOf(request.Seed);

    public static bool PlaysTheCard(ulong seed) => seed % 2 == 1;

    public BattleTrialOutcome OutcomeOf(ulong seed) =>
        (PlaysTheCard(seed) ? _playing : _notPlaying) with
        {
            Won = seed % 3 != 0,
            HpLeft = (int)seed * 7,
            MaxHp = 100,
            HpLeftPercent = HpLeftPercents[(int)seed - 1],
            Pulses = (int)seed + 2,
        };
}
