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
            body: $"Teleports on its first Clash Pulse behind a non-Commander target (furthest, lowest-HP, or the defender nearest an enemy Commander), then pauses {Figure(RuleFigures.Current.Combat.PhaseStalkerBlinkRecoverySeconds)}s before acting.",
            relatedIds: ["clash_pulse", "skirmisher", "trait_reaper"]),

        GlossaryTerm.Of(
            id: "skirmisher",
            title: "Skirmisher",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • KITING RANGER", AstralPalette.PlayerAccent),
            pattern: @"Skirmisher",
            body: $"Ranged fighter. Dashes {Amount(RuleFigures.Current.Combat.SkirmisherDashHexes)} hex away when enemies close in.",
            relatedIds: ["phase_stalker", "vanguard", "haste"]),

        GlossaryTerm.Of(
            id: "bulwark",
            title: "Bulwark",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • FRONTLINE TANK", AstralPalette.Gold),
            pattern: @"Bulwark",
            body: $"Frontline tank. Taunts foes within {Amount(RuleFigures.Current.Combat.TauntRadius)} hexes, guards allies within {Amount(RuleFigures.Current.Combat.Threat.GuardRadius)} {(RuleFigures.Current.Combat.Threat.GuardRadius == 1 ? "hex" : "hexes")}, peels for its Commander or Boss, and builds {Figure(RuleFigures.Current.Combat.Threat.BulwarkThreatMultiplier)}× threat.",
            relatedIds: ["taunt", "threat", "armor", "shield", "trait_aegis"]),

        GlossaryTerm.Of(
            id: "vanguard",
            title: "Vanguard",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • LINEBREAKER", AstralPalette.HpGreen),
            pattern: @"Vanguard",
            body: "Melee fighter that pushes straight into the nearest enemy.",
            relatedIds: ["bulwark", "skirmisher", "deploy"]),

        GlossaryTerm.Of(
            id: "anchor",
            title: "Anchor",
            kind: GlossaryKind.Archetype,
            badge: new GlossaryBadge("ARCHETYPE • IMMOBILE STRUCTURE", AstralPalette.ForCardType(CardType.Banner)),
            pattern: @"Anchor",
            body: "Immobile Banner or construct that holds its hex and projects team auras.",
            relatedIds: ["deploy", "fracture", "taunt"]),
    ];
}
