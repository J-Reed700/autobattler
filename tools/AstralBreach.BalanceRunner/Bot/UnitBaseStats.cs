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
        FindUnitCardEnergyCost(unit)
        ?? throw new InvalidOperationException($"No Unit card deploys {unit}, so it has no card cost to rank it by.");

    /// <summary>
    /// The energy cost used to rank <paramref name="unit"/> for promotion: its Unit card's cost, or the cheapest
    /// Order card that summons it as a Tempered construct when no standalone Unit card deploys it.
    /// </summary>
    /// <exception cref="InvalidOperationException">Neither a Unit card nor a construct-summoning Order card produces the unit.</exception>
    public int PromotionEnergyCost(UnitDefId unit) =>
        FindUnitCardEnergyCost(unit)
        ?? FindConstructSummonEnergyCost(unit)
        ?? throw new InvalidOperationException($"No Unit card or construct Order deploys {unit}, so it has no card cost to rank it by.");

    private int? FindUnitCardEnergyCost(UnitDefId unit) =>
        catalog.Cards.Values
            .OrderBy(static card => card.Id.Value, StringComparer.Ordinal)
            .FirstOrDefault(card => card.Play.CardType == CardType.Unit && card.Play.DeployUnitDefId == unit)
            ?.Cost.Energy;

    private int? FindConstructSummonEnergyCost(UnitDefId unit) =>
        catalog.Cards.Values
            .Where(card => card.Play.ForgedConstructs().Contains(unit))
            .Select(static card => (int?)card.Cost.Energy)
            .Min();
}
