using System.Collections.Immutable;
using AstralBreach.Application.Rules;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for unit archetypes.</summary>
internal static class ArchetypeTerms
{
    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        GlossaryTerm.Of(
            id: "phase_stalker",
            title: "Phase Stalker",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • BACKLINE TELEPORTER", AstralPalette.FluxViolet),
            pattern: @"Phase[\s\-]+Stalker",
            body: $"Teleports at the start of its first active Clash Pulse to ambush behind a priority non-Commander target (the furthest or lowest-HP enemy, or the defender closest to an enemy Commander for Commander Hunters), then recovers for {Figure(RuleFigures.Current.Combat.PhaseStalkerBlinkRecoverySeconds)}s before acting.",
            relatedIds: ["clash_pulse", "skirmisher", "trait_reaper"]),

        GlossaryTerm.Of(
            id: "skirmisher",
            title: "Skirmisher",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • KITING RANGER", AstralPalette.PlayerAccent),
            pattern: @"Skirmisher",
            body: $"Fights at range and dashes {Amount(RuleFigures.Current.Combat.SkirmisherDashHexes)} hex away when threatened in melee while dash is off cooldown.",
            relatedIds: ["phase_stalker", "vanguard", "haste"]),

        GlossaryTerm.Of(
            id: "bulwark",
            title: "Bulwark",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • FRONTLINE TANK", AstralPalette.Gold),
            pattern: @"Bulwark",
            body: $"Armored frontline defender with high Armor that projects Taunt on enemies within {Amount(RuleFigures.Current.Combat.TauntRadius)} hexes to target it first, guards allies within {Amount(RuleFigures.Current.Combat.Threat.GuardRadius)} {(RuleFigures.Current.Combat.Threat.GuardRadius == 1 ? "hex" : "hexes")}, peels to defend its Commander or Boss when struck, and builds {Figure(RuleFigures.Current.Combat.Threat.BulwarkThreatMultiplier)}× combat threat.",
            relatedIds: ["taunt", "threat", "armor", "shield", "trait_aegis"]),

        GlossaryTerm.Of(
            id: "vanguard",
            title: "Vanguard",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • LINEBREAKER", AstralPalette.HpGreen),
            pattern: @"Vanguard",
            body: "Steadfast melee brawler archetype that advances directly toward the nearest hostile unit to anchor the front line.",
            relatedIds: ["bulwark", "skirmisher", "deploy"]),

        GlossaryTerm.Of(
            id: "anchor",
            title: "Anchor",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • IMMOBILE STRUCTURE", AstralPalette.ForCardType(CardType.Banner)),
            pattern: @"Anchor",
            body: "Stationary Banner or construct archetype that holds its deployed hex permanently, radiating persistent team auras or pressure.",
            relatedIds: ["deploy", "fracture", "taunt"]),
    ];
}
