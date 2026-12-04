using System.Collections.Immutable;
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
    // Every status the battle can apply, each by its golden name. A status missing from the order fails the first line
    // written, so the lines cannot silently leave one out.
    private static readonly ImmutableArray<StatusType> StatusOrder = [StatusType.Blight, StatusType.Stasis, StatusType.RiftBleed, StatusType.PlasmaBurn, StatusType.Overload];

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
        Invariant($"  unit {unit.UnitDefId.Value} deployments={unit.Deployments} damageDealt={unit.TotalDamageDealt} kills={unit.TotalKills} casts={unit.TotalAbilityCasts} shield={unit.TotalShieldGranted} heal={unit.TotalHealApplied} {StatusFields(unit)} damageTaken={unit.TotalDamageTaken} deaths={unit.Deaths}");

    private static string StatusFields(UnitBattleTelemetry unit)
    {
        if (!Enum.GetValues<StatusType>().All(StatusOrder.Contains))
        {
            throw new InvalidOperationException("The golden lines leave a status out.");
        }

        return string.Join(' ', StatusOrder.Select(status => Invariant($"{Name(status)}={unit.StatusStacks(status)}")));
    }

    private static string Name(StatusType status) => status switch
    {
        StatusType.Blight => "blight",
        StatusType.Stasis => "stasis",
        StatusType.RiftBleed => "riftBleed",
        StatusType.PlasmaBurn => "burn",
        StatusType.Overload => "overload",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "A status the golden lines do not name."),
    };

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
