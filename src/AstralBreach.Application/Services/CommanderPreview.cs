using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>A commander as the Domain creates it for a battle, shown outside one, such as on the wardrobe's turntable.</summary>
public static class CommanderPreview
{
    /// <summary>
    /// <paramref name="commander"/> at full health on the origin hex, mapped as a battle's units are. The unit stands
    /// alone, so its id and hex only have to be real values, not unique ones, and with no encounter to feature it, it
    /// shows its own stage.
    /// </summary>
    public static UnitSnapshot Of(CommanderDefinition commander, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(catalog);
        UnitDefinition definition = catalog.GetUnit(commander.UnitDefId);
        var unit = new Unit(new UnitId(1), definition, Faction.Player);
        return UnitSnapshotMapper.Map(unit, new HexCoord(0, 0), definition.Profile.Footprint, canReposition: false, shownPromotion: unit.Stage);
    }
}
