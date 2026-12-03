using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>The units' active abilities by id, so an ability seen in a battle's events can be named without a search.</summary>
internal static class AbilityIndex
{
    /// <exception cref="InvalidDataException">Two units cast an ability of the same id.</exception>
    public static Dictionary<AbilityDefId, AbilityDefinition> Of(IEnumerable<UnitDefinition> units)
    {
        var abilities = new Dictionary<AbilityDefId, AbilityDefinition>();
        foreach (UnitDefinition unit in units)
        {
            if (unit.Kit.ActiveAbility is not { } ability)
            {
                continue;
            }

            if (!abilities.TryAdd(ability.Id, ability))
            {
                throw new InvalidDataException($"Ability '{ability.Id}' is cast by more than one unit, '{unit.Id}' among them.");
            }
        }

        return abilities;
    }
}
