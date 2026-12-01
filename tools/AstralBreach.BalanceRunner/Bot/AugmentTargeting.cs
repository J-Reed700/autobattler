using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// Which ally the bot attaches an Augment card to, by the augment's slot: a weapon to its best Champion, armor to a
/// frontliner, an aura to the ally with the most allies around it, and anything else to a Champion or the commander.
/// </summary>
internal sealed class AugmentTargeting(IContentCatalog catalog, UnitBaseStats baseStats)
{
    private const string WeaponSlot = "Weapon";
    private const string ArmorSlot = "Armor";
    private const string AuraSlot = "Aura";

    /// <exception cref="InvalidOperationException">The card attaches no augment.</exception>
    public TargetChoice Choose(CardSnapshot card, BoardView view)
    {
        CardDefinition definition = catalog.GetCard(card.DefId);
        TriggerDefinition augment = catalog.GetAugment(definition.Play.AugmentDefId
            ?? throw new InvalidOperationException($"Augment card {card.DefId} attaches no augment."));
        string slot = augment.Attachment.SlotCategory;

        UnitSnapshot bearer = IsSlot(slot, WeaponSlot) ? WeaponBearer(augment, view)
            : IsSlot(slot, ArmorSlot) ? ArmorBearer(view)
            : IsSlot(slot, AuraSlot) ? AuraBearer(view)
            : GenericBearer(view);
        return TargetChoice.At(bearer.Position);
    }

    private static bool IsSlot(string slot, string name) => string.Equals(slot, name, StringComparison.OrdinalIgnoreCase);

    // The Champion that hits hardest, or for a Flux weapon (one that gives more Flux than attack) the mana user with
    // the most Flux; any fighting ally when there is no Champion.
    private UnitSnapshot WeaponBearer(TriggerDefinition weapon, BoardView view)
    {
        List<UnitSnapshot> champions = [.. view.NonBannerAllies.Where(u => u.Profile.UnitClass == UnitClass.Champion)];
        IEnumerable<UnitSnapshot> pool = champions.Count > 0 ? champions : view.NonBannerAllies;
        return weapon.Attachment.StatBonuses.Flux > weapon.Attachment.StatBonuses.Attack
            ? pool
                .OrderByDescending(u => u.Stats.MaxMana > 0 ? 1 : 0)
                .ThenByDescending(u => u.Stats.Flux > 0 ? u.Stats.Flux : baseStats.Flux(u.Profile.DefId))
                .ThenByDescending(u => u.Stats.Attack > 0 ? u.Stats.Attack : baseStats.Attack(u.Profile.DefId))
                .ThenByDescending(u => u.Loadout.Tier)
                .ThenBy(u => u.Id.Value)
                .First()
            : pool
                .OrderByDescending(u => u.Stats.Attack > 0 ? u.Stats.Attack : baseStats.Attack(u.Profile.DefId))
                .ThenByDescending(u => u.Loadout.Tier)
                .ThenByDescending(u => u.Stats.MaxHp)
                .ThenBy(u => u.Id.Value)
                .First();
    }

    // A Bulwark, then a Vanguard, then the commander, the frontmost and toughest first.
    private static UnitSnapshot ArmorBearer(BoardView view) =>
        view.NonBannerAllies
            .OrderByDescending(u => u.Profile.MovementArchetype == MovementArchetype.Bulwark ? 3
                : u.Profile.MovementArchetype == MovementArchetype.Vanguard ? 2
                : u.Profile.UnitClass == UnitClass.Commander ? 1
                : 0)
            .ThenByDescending(u => u.Position.ToOffset().Col)
            .ThenByDescending(u => u.Stats.MaxHp)
            .ThenBy(u => u.Id.Value)
            .First();

    // The ally, banners included, with the most allies beside it, then within two hexes; Champions and the commander first.
    private static UnitSnapshot AuraBearer(BoardView view) =>
        view.Allies
            .OrderByDescending(u => view.Allies.Count(other => other.Id != u.Id && u.Position.DistanceTo(other.Position) <= HexRange.Adjacent))
            .ThenByDescending(u => view.Allies.Count(other => other.Id != u.Id && u.Position.DistanceTo(other.Position) <= HexRange.Nearby))
            .ThenByDescending(u => u.Profile.UnitClass is UnitClass.Champion or UnitClass.Commander ? 1 : 0)
            .ThenByDescending(u => u.Stats.MaxHp)
            .ThenBy(u => u.Id.Value)
            .First();

    // A Champion, else the commander, the toughest and then the hardest-hitting by its content first.
    private UnitSnapshot GenericBearer(BoardView view) =>
        view.NonBannerAllies
            .OrderByDescending(u => u.Profile.UnitClass == UnitClass.Champion ? 2 : u.Profile.UnitClass == UnitClass.Commander ? 1 : 0)
            .ThenByDescending(u => u.Stats.MaxHp)
            .ThenByDescending(u => baseStats.Attack(u.Profile.DefId))
            .ThenBy(u => u.Id.Value)
            .First();
}
