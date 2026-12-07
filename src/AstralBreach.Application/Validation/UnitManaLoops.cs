using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;

namespace AstralBreach.Application.Validation;

/// <summary>
/// Finds the actions of a unit's active ability that refill a whole mana pool for free. A cast spends the caster's
/// mana before its effects run, so a refill that reaches the caster lets it cast again on the next tick, without end,
/// and one that reaches a copy of the caster in the same squad starts the same loop between the two. The size of the
/// grant decides alone, not its targets: any selector on the caster's side can reach the caster or a copy of it, and
/// a whole pool given to foes has no use.
/// </summary>
internal static class UnitManaLoops
{
    /// <summary>Each looping action, at its path under <paramref name="location"/>, with the kind of action it is.</summary>
    public static IEnumerable<(string At, string Kind)> In(UnitDefinition unit, string location) =>
        unit.Kit.ActiveAbility is { } ability ? InAbility(unit.BaseStats.Mana.Max, ability, location) : [];

    /// <summary>Each looping action of <paramref name="ability"/> for a unit with <paramref name="maxMana"/>.</summary>
    public static IEnumerable<(string At, string Kind)> InAbility(int maxMana, AbilityDefinition ability, string location)
    {
        if (maxMana <= 0)
        {
            yield break;
        }

        foreach ((string at, var part) in ability.Effects.SelectMany((step, i) => step.FlattenAt($"{location}[{i}]")))
        {
            if (part is not TargetedStep step)
            {
                continue;
            }

            for (int i = 0; i < step.Actions.Count; i++)
            {
                if (step.Actions[i] is FillManaAction)
                {
                    yield return ($"{at}.Actions[{i}]", "fillMana");
                }
                else if (step.Actions[i] is GrantManaAction grant && grant.Mana >= maxMana)
                {
                    yield return ($"{at}.Actions[{i}]", "grantMana");
                }
                else if (step.Actions[i] is SiphonManaAction siphon && siphon.MinimumGrant >= maxMana)
                {
                    yield return ($"{at}.Actions[{i}]", "siphonMana");
                }
            }
        }
    }
}
