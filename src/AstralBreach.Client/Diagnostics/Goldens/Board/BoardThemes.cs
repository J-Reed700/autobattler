using AstralBreach.Application.Rules;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Every act theme, both polarities lit and unlit, the battle states that light the polarity, and the camera punch,
/// each watched while the lighting eases to it.
/// </summary>
internal sealed class BoardThemes
{
    // Long enough for the lighting to ease most of the way to its new colors.
    private const int SettleFrames = 30;

    private readonly BoardStage _stage;

    public BoardThemes(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play() => Acts().Concat(Polarities()).Concat(PolarityFromTheBattle()).Concat(CameraPunch());

    private IEnumerable<GoldenCue> Acts()
    {
        // Each of a run's three acts; act 1, the battle's own, comes last, so the board goes on in its theme.
        foreach (int act in new[] { 2, 3, 1 })
        {
            _stage.Board.SetActTheme(act);
            foreach (GoldenCue cue in BoardWatch.Frames($"act {act} theme", SettleFrames))
            {
                yield return cue;
            }
        }
    }

    private IEnumerable<GoldenCue> Polarities()
    {
        _stage.Board.SetPolarityTheme(BattlePolarity.Solar, active: true, instant: true);
        yield return GoldenCue.Checkpoint("Solar polarity lighting, set at once");
        _stage.Board.SetPolarityTheme(BattlePolarity.Umbral, active: true, instant: false);
        foreach (GoldenCue cue in BoardWatch.Frames("Umbral polarity lighting, eased to", SettleFrames))
        {
            yield return cue;
        }

        _stage.Board.SetPolarityTheme(BattlePolarity.Umbral, active: false, instant: true);
        yield return GoldenCue.Checkpoint("polarity lighting off, set at once");
    }

    // A bind lights the polarity when the player has Conduit or an Eclipse unit in play, and leaves it unlit otherwise.
    private IEnumerable<GoldenCue> PolarityFromTheBattle()
    {
        BattleSnapshot battle = _stage.Snapshot;
        (string Label, BattleSnapshot Snapshot)[] cases =
        [
            ("an Eclipse synergy in play lights the polarity", WithEclipseSynergy(battle, units: 1)),
            ("an Eclipse synergy with no units leaves it unlit", WithEclipseSynergy(battle, units: 0)),
            ("Conduit lights the Umbral polarity", battle with
            {
                Resources = battle.Resources with { Conduit = 2 },
                Flow = battle.Flow with { Polarity = BattlePolarity.Umbral },
            }),
            ("the battle again, unlit", battle),
        ];
        foreach ((string label, BattleSnapshot snapshot) in cases)
        {
            _stage.Bind(snapshot);
            foreach (GoldenCue cue in BoardWatch.Frames(label, SettleFrames))
            {
                yield return cue;
            }
        }
    }

    private IEnumerable<GoldenCue> CameraPunch()
    {
        _stage.Board.TriggerCameraPunch(0.0005f);
        yield return GoldenCue.Checkpoint("a camera punch too small to show");
        _stage.Board.TriggerCameraPunch(0.5f);
        foreach (GoldenCue cue in BoardWatch.Frames("a camera punch", SettleFrames))
        {
            yield return cue;
        }
    }

    private static BattleSnapshot WithEclipseSynergy(BattleSnapshot battle, int units) =>
        battle with
        {
            Battlefield = battle.Battlefield with
            {
                ActiveTraits = [.. battle.Battlefield.ActiveTraits, new TraitSynergySnapshot(UnitTrait.Eclipse, units, ActiveTier: units, NextThreshold: 2, Bonuses: TraitBonusTable.For(Faction.Player), Figures: EclipseFigures())],
            },
        };

    // An Eclipse synergy's words never name the Swarm summon, so the golden's synergy has none.
    private static TraitSynergyFigures EclipseFigures()
    {
        RuleFigures rules = RuleFigures.Current;
        return new TraitSynergyFigures(
            rules.Traits.Tier1Threshold,
            rules.Traits.Tier2Threshold,
            rules.Statuses.Blight.TraitBurnIntervalSeconds,
            rules.Statuses.Blight.TraitStacksShedPerBurn,
            SwarmSummonName: string.Empty);
    }
}
