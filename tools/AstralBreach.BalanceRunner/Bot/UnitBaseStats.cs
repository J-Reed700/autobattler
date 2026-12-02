using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// What the content says about a unit on the board, before anything in the battle changed it. Every unit on the board
/// was spawned from a catalog definition, so a lookup that fails means a broken catalog and throws.
/// </summary>
internal sealed class UnitBaseStats(IContentCatalog catalog)
{
    public int Attack(UnitDefId unit) => catalog.GetUnit(unit).BaseStats.Offense.Attack;

    public int Flux(UnitDefId unit) => catalog.GetUnit(unit).BaseStats.Offense.Flux;

    public int Range(UnitDefId unit) => catalog.GetUnit(unit).BaseStats.Range;

    /// <summary>The energy cost of the first Unit card in the catalog that deploys <paramref name="unit"/>.</summary>
    /// <exception cref="InvalidOperationException">No Unit card deploys the unit.</exception>
    public int CardEnergyCost(UnitDefId unit) =>
        catalog.Cards.Values.FirstOrDefault(card => card.Play.CardType == CardType.Unit && card.Play.DeployUnitDefId == unit)?.Cost.Energy
        ?? throw new InvalidOperationException($"No Unit card deploys {unit}, so it has no card cost to rank it by.");
}
