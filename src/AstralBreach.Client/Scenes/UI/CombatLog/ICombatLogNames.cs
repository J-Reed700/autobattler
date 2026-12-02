using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>What the log knows of the battle's units and abilities when it writes an event's line.</summary>
internal interface ICombatLogNames
{
    /// <summary>The name the log has seen for <paramref name="id"/>, or <c>Unit#id</c> for a unit it hasn't seen.</summary>
    string NameOf(UnitId id);

    /// <summary>Whether the log has seen <paramref name="id"/> fight for the player.</summary>
    bool IsPlayerUnit(UnitId id);

    /// <summary>Whether <paramref name="id"/> is a commander: a unit the log has seen on a snapshot in the Commander class.</summary>
    bool IsCommander(UnitId id);

    /// <summary>The name of the unit <paramref name="id"/> defines, or the id itself when the content doesn't define it.</summary>
    string UnitDefinitionName(UnitDefId id);

    /// <summary>The name of the ability <paramref name="id"/>, or the id itself when no unit casts it.</summary>
    string AbilityName(AbilityDefId id);
}
