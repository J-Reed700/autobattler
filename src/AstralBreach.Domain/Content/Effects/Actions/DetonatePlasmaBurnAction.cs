using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Consumes all the target's Plasma Burn and hits it once, for the stacks consumed times DamagePerStack plus 1 for
/// every ConduitPerBonusDamage Conduit there was when the step began. With a SplashRadius of 1 or more, the
/// other living enemies within that radius take half that hit (at least 1).
/// </summary>
public sealed record DetonatePlasmaBurnAction(
    int DamagePerStack,
    int ConduitPerBonusDamage,
    DamageType DamageType,
    int SplashRadius) : UnitAction
{
    /// <summary>The damage each stack of Plasma Burn deals at <paramref name="conduit"/>.</summary>
    public int DamagePerStackFor(int conduit) => DamagePerStack + (conduit / ConduitPerBonusDamage);
}
