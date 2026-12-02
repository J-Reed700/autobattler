using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Swarm: Swarm units hit harder, and each fallen ally leaves the side's death summon in its place, up to a cap each
/// pulse. The summon's own fall leaves none. The bonus text calls the summon by its short name, e.g. "Drone".
/// </summary>
internal sealed class SwarmBonuses(TieredBonus<int> attack, TieredBonus<int> deathSummonsPerPulse, UnitDefId deathSummon, string summonName)
{
    public TieredBonus<int> Attack { get; } = attack;

    public TieredBonus<int> DeathSummonsPerPulse { get; } = deathSummonsPerPulse;

    /// <summary>
    /// The unit a fallen ally leaves. The engine names this one unit of the content per side: content without it
    /// has no summons, the Swarm synergy still counts, and its deaths summon nothing.
    /// </summary>
    public UnitDefId DeathSummon { get; } = deathSummon;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{Amount(attack.Tier1)} ATK & {Amount(deathSummonsPerPulse.Tier1)} {Plural(summonName, deathSummonsPerPulse.Tier1)}",
            $"+{Amount(attack.Tier2)} ATK & {Amount(deathSummonsPerPulse.Tier2)} {Plural(summonName, deathSummonsPerPulse.Tier2)}"),
        Tier1: $"+{Amount(attack.Tier1)} Swarm ATK & {Amount(deathSummonsPerPulse.Tier1)} {summonName} Respawns/Pulse",
        Tier2: $"+{Amount(attack.Tier2)} Swarm ATK & {Amount(deathSummonsPerPulse.Tier2)} {summonName} Respawns/Pulse");

    private static string Plural(string name, int count) => count == 1 ? name : $"{name}s";
}
