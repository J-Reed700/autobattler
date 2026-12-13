using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Queries;

/// <summary>Pure read-only forecast of playing a unit card on a valid target hex.</summary>
/// <param name="TargetHex">The hovered deployment or promotion hex.</param>
/// <param name="IsPromotion">Whether playing the card here promotes an existing unit instead of deploying a new body.</param>
/// <param name="ReachHexes">Every board hex within the unit's attack range from its effective combat origin.</param>
/// <param name="Action">Projected opening blink, first target sightline, and Bulwark Commander guard link.</param>
/// <param name="RedirectedEnemies">Enemies whose target switches onto this newly deployed unit.</param>
/// <param name="SynergyDeltas">Player traits whose unique unit count or tier increases upon deployment.</param>
public sealed record DeploymentPreview(
    HexCoord TargetHex,
    bool IsPromotion,
    ImmutableArray<HexCoord> ReachHexes,
    ProjectedActionPreview Action,
    ImmutableArray<RedirectedIntentPreview> RedirectedEnemies,
    ImmutableArray<SynergyPreviewDelta> SynergyDeltas);
