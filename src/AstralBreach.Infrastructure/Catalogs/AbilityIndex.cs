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
            if (unit.Kit.ActiveAbility is not { } ability || ability.Id.Value == EntryFields.UnloadedName)
            {
                continue;
            }

            if (!abilities.TryAdd(ability.Id, ability))
            {
                string at = $"{ContentFiles.Owner(nameof(IContentDefinitions.Units), unit.Id.Value)}.ActiveAbility.Id";
                load.Report(ContentProblemKind.DuplicateAbilityId, at, ability.Id.Value);
            }
        }

        return abilities;
    }
}
