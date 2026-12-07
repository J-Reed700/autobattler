using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>What the act transition shows between one act's boss and the next act.</summary>
/// <param name="BackdropKey">The next act's backdrop.</param>
/// <param name="Header">The chapter header.</param>
/// <param name="Vault">The sanctum vault of boss relics.</param>
/// <param name="Trophy">The cosmetic the boss dropped; null when it dropped none.</param>
/// <param name="CommanderId">The commander the trophy would dress.</param>
/// <param name="Readiness">The act readiness strip.</param>
/// <param name="Kind">Which threshold this transition represents (Standard, BreachThreshold, or VoidPortal).</param>
internal sealed record ActTransitionModel(
    string BackdropKey,
    TransitionHeaderModel Header,
    TransitionVaultModel Vault,
    CosmeticDefId? Trophy,
    CommanderDefId CommanderId,
    TransitionReadinessModel Readiness,
    ActTransitionKind Kind)
{
    /// <summary>Whether extraction is offered at this threshold.</summary>
    public bool CanExtract => Kind switch
    {
        ActTransitionKind.Standard => false,
        ActTransitionKind.BreachThreshold or ActTransitionKind.VoidPortal => true,
        _ => throw new ArgumentOutOfRangeException(nameof(Kind), Kind, "Unknown act transition kind.")
    };
}
