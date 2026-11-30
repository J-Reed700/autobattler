using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Standees;

/// <summary>
/// The units whose standee the latest snapshot removed, remembered where they stood until the events of their removal
/// have been shown, so a death still plays where the unit fell.
/// </summary>
internal sealed class RemovedUnits
{
    private readonly Dictionary<UnitId, RemovedUnit> _units = [];

    public void Remember(UnitId id, RemovedUnit unit) => _units[id] = unit;

    public bool TryGet(UnitId id, out RemovedUnit unit) => _units.TryGetValue(id, out unit);

    public void Forget() => _units.Clear();
}
