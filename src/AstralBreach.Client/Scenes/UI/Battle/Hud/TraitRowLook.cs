using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// A synergy drawer row: the trait, how far its synergy is active, its name and unit count, the bonus it grants as the
/// tooltip, and the codex entry a click opens.
/// </summary>
internal sealed record TraitRowLook(UnitTrait Trait, int ActiveTier, string Name, string Count, string Tooltip, string GlossaryId)
{
    private const string OpenCodex = "Click to open Trait & Keyword Codex";

    /// <summary>Whether the synergy's first tier is active.</summary>
    public bool IsActive => ActiveTier >= 1;

    public static TraitRowLook For(TraitSynergySnapshot trait) => new(
        trait.Trait,
        trait.ActiveTier,
        trait.Trait.ToString().ToUpperInvariant(),
        $"({trait.UniqueUnitCount}/{trait.NextThreshold})",
        string.IsNullOrWhiteSpace(trait.ActiveBonusSummary) ? OpenCodex : $"{trait.ActiveBonusSummary}\n\n{OpenCodex}",
        $"trait_{trait.Trait.ToString().ToLowerInvariant()}");
}
