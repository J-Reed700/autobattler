using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>The units' active abilities by id, so an ability seen in a battle's events can be named without a search.</summary>
internal static class AbilityIndex
{
    public static Dictionary<AbilityDefId, AbilityDefinition> Of(IEnumerable<UnitDefinition> units, ContentLoad load)
    {
        var abilities = new Dictionary<AbilityDefId, AbilityDefinition>();
        foreach (UnitDefinition unit in units)
        {
            string owner = ContentFiles.Owner(nameof(IContentDefinitions.Units), unit.Id.Value);
            Register(abilities, unit.Kit.ActiveAbility, $"{owner}.ActiveAbility.Id", load);
            for (int i = 0; i < unit.Kit.Phases.Count; i++)
            {
                Register(abilities, unit.Kit.Phases[i].PhaseAbility, $"{owner}.BossPhases[{i}].PhaseAbility.Id", load);
            }
        }

        return abilities;
    }

    private static void Register(
        Dictionary<AbilityDefId, AbilityDefinition> abilities,
        AbilityDefinition? ability,
        string at,
        ContentLoad load)
    {
        if (ability is null || ability.Id.Value == EntryFields.UnloadedName)
        {
            return;
        }

        if (!abilities.TryAdd(ability.Id, ability))
        {
            load.Report(ContentProblemKind.DuplicateAbilityId, at, ability.Id.Value);
        }
    }
}
