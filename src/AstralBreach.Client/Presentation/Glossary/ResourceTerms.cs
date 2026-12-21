using System.Collections.Immutable;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for resources.</summary>
internal static class ResourceTerms
{
    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        GlossaryTerm.Of(
            id: "energy",
            title: "Energy",
            kind: GlossaryKind.Resource,
            badge: new GlossaryBadge("BATTLE RESOURCE • COMMAND PHASE", AstralPalette.PlayerAccent),
            pattern: @"Energy",
            body: "Spent during Command Phase to play cards (including X-Cost). Resets each Command Phase; Banked Energy carries over.",
            relatedIds: ["command_phase", "banked_energy", "x_cost", "clash_pulse"]),

        GlossaryTerm.Of(
            id: "salvage",
            title: "Salvage",
            kind: GlossaryKind.Resource,
            badge: new GlossaryBadge("RUN CURRENCY • MARKET & FOUNDRY", AstralPalette.Gold),
            pattern: @"Salvage",
            body: "Run currency spent at Void Markets and Astral Foundries for cards, gear, relics, and upgrades.",
            relatedIds: ["void_market", "enchantment", "ascension"]),

        GlossaryTerm.Of(
            id: "ember",
            title: "Ember",
            kind: GlossaryKind.Resource,
            badge: new GlossaryBadge("BATTLE RESOURCE • PERSISTENT FORGE CHARGE", AstralPalette.ForgeMoltenGold),
            pattern: @"Embers?",
            body: $"Forge resource ({EmberText.Glyph}) that carries between Clash Pulses without decaying. Pays Ember costs on Forge cards.",
            relatedIds: ["trait_forge", "temper", "armament", "energy"]),

        GlossaryTerm.Of(
            id: "conduit",
            title: "Conduit",
            kind: GlossaryKind.Resource,
            badge: new GlossaryBadge("BATTLE RESOURCE • ECLIPSE AMPLIFIER", AstralPalette.EclipseViolet),
            pattern: @"Conduit",
            body: "Built by Polarity Shifts and Eclipse effects. Boosts Solar and Umbral abilities for the rest of battle.",
            relatedIds: ["polarity", "solar", "umbral", "polarity_shift", "trait_eclipse"]),
    ];
}
