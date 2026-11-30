using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// How far a unit's statuses show on its card, each as an amount from 0 to 1: frozen or not, and how far each status
/// with stacks has built up.
/// </summary>
internal sealed record CardStatuses(float Frozen, float Blight, float Burn, float Bleed, float Overload)
{
    // The stacks at which each status shows in full.
    private const float FullBlight = 5.0f;
    private const float FullBurn = 5.0f;
    private const float FullBleed = 5.0f;
    private const float FullOverload = 4.0f;

    public static CardStatuses Of(UnitConditionSnapshot condition) => new(
        condition.IsFrozen ? 1.0f : 0.0f,
        Amount(condition, StatusType.Blight, FullBlight),
        Amount(condition, StatusType.PlasmaBurn, FullBurn),
        Amount(condition, StatusType.RiftBleed, FullBleed),
        Amount(condition, StatusType.Overload, FullOverload));

    private static float Amount(UnitConditionSnapshot condition, StatusType status, float full)
    {
        float stacks = condition.Statuses.TryGetValue(status, out int count) ? count : 0.0f;
        return Mathf.Clamp(stacks / full, 0.0f, 1.0f);
    }
}
