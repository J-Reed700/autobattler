using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>
/// Checks a unit's boss phases: only bosses declare them, thresholds sit strictly inside (0, 1) and descend in
/// trigger order, and every transition effect step is valid.
/// </summary>
internal sealed class BossPhaseChecks(ContentProblemLog log, ValueChecks values, EffectChecks effects)
{
    public void Check(string at, UnitDefinition unit)
    {
        IReadOnlyList<BossPhaseDefinition> phases = unit.Kit.Phases;
        if (phases.Count == 0)
        {
            return;
        }

        if (unit.Profile.UnitClass != UnitClass.Boss)
        {
            log.Report(ContentProblemKind.BossPhasesOnNonBoss, $"{at}.BossPhases", unit.Profile.UnitClass.ToString());
        }

        for (int i = 0; i < phases.Count; i++)
        {
            BossPhaseDefinition phase = phases[i];
            string phaseAt = $"{at}.BossPhases[{i}]";
            values.InRange($"{phaseAt}.HpThresholdPercent", phase.HpThresholdPercent is > 0.0 and < 1.0, phase.HpThresholdPercent);
            if (i > 0 && phase.HpThresholdPercent >= phases[i - 1].HpThresholdPercent)
            {
                log.Report(
                    ContentProblemKind.BossPhaseThresholdsNotDescending,
                    $"{phaseAt}.HpThresholdPercent",
                    phase.HpThresholdPercent.ToString(CultureInfo.InvariantCulture));
            }

            effects.Effects($"{phaseAt}.TransitionEffects", phase.TransitionEffects);
            if (phase.PhaseAbility is { } ability)
            {
                effects.Effects($"{phaseAt}.PhaseAbility.Effects", ability.Effects);
                effects.NoManaLoop($"{phaseAt}.PhaseAbility.Effects", unit, ability);
            }
        }
    }
}
