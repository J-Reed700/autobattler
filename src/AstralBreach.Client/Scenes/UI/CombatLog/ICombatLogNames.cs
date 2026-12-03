using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>What the log knows of the battle's units and abilities when it writes an event's line.</summary>
internal interface ICombatLogNames
{
    /// <summary>The name the log has seen for <paramref name="id"/>.</summary>
    /// <exception cref="KeyNotFoundException">The log never saw the unit.</exception>
    string NameOf(UnitId id);

    /// <summary>Whether the log has seen <paramref name="id"/> fight for the player.</summary>
    /// <exception cref="KeyNotFoundException">The log never saw the unit.</exception>
    bool IsPlayerUnit(UnitId id);

    /// <summary>Whether <paramref name="id"/> is a commander: a unit the log has seen on a snapshot in the Commander class.</summary>
    bool IsCommander(UnitId id);

    /// <summary>The name of the unit <paramref name="id"/> defines.</summary>
    /// <exception cref="KeyNotFoundException">The content doesn't define the unit.</exception>
    string UnitDefinitionName(UnitDefId id);

    /// <summary>The name of the ability <paramref name="id"/>.</summary>
    /// <exception cref="KeyNotFoundException">No unit casts it.</exception>
    string AbilityName(AbilityDefId id);
}
