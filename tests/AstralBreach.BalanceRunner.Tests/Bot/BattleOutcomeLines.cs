using System.Globalization;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

/// <summary>
/// Writes a battle's outcome as golden lines: every field of the outcome, then every value its telemetry holds. The
/// dictionaries are written in the collector's own order, the order the battle first touched each key, so a change in
/// which card the bot plays first shows even when the counts agree. Doubles are written round-trip.
/// </summary>
internal static class BattleOutcomeLines
{
    public static IEnumerable<string> Of(BotBattleCase battle, BattleTrialOutcome outcome)
    {
        yield return "battle " + battle.Key;
        yield return Invariant($"  won={outcome.Won} hpLeft={outcome.HpLeft} maxHp={outcome.MaxHp} hpLeftPercent={outcome.HpLeftPercent:R} pulses={outcome.Pulses}");
        yield return Invariant($"  unattributedStatusDamage={outcome.Telemetry.UnattributedStatusDamage}");

        foreach ((CardDefId card, int plays) in outcome.Telemetry.CardPlays)
        {
            yield return Invariant($"  card {card.Value} plays={plays}");
        }

        foreach (UnitBattleTelemetry unit in outcome.Telemetry.UnitTelemetry.Values)
        {
            yield return UnitLine(unit);
        }
    }

    private static string UnitLine(UnitBattleTelemetry unit) =>
        Invariant($"  unit {unit.UnitDefId.Value} deployments={unit.Deployments} damageDealt={unit.TotalDamageDealt} kills={unit.TotalKills} casts={unit.TotalAbilityCasts} shield={unit.TotalShieldGranted} heal={unit.TotalHealApplied} blight={unit.TotalBlightApplied} stasis={unit.TotalStasisApplied} riftBleed={unit.TotalRiftBleedApplied} burn={unit.TotalBurnApplied} damageTaken={unit.TotalDamageTaken} deaths={unit.Deaths}");

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
