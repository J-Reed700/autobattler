using System.Collections.Immutable;
using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>The content maps are generated from, and the seeds each act's map is generated with.</summary>
internal sealed record MapScenario(
    string Name,
    IReadOnlyList<EncounterDefinition> Encounters,
    IReadOnlyList<AnomalyEventDefinition> Events,
    ImmutableArray<int> Acts,
    ImmutableArray<ulong> Seeds);
