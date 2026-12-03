namespace AstralBreach.Domain.Content.Traits;

/// <summary>Blight: each Blight stack on a foe burns Flux damage.</summary>
public sealed class BlightBonuses(TieredBonus<int> damagePerStack)
{
    /// <summary>The seconds between one burn of the foes' Blight and the next.</summary>
    public const int BurnIntervalSeconds = 1;

    /// <summary>The Blight stacks each burn sheds from a unit.</summary>
    public const int StacksShedPerBurn = 1;

    public TieredBonus<int> DamagePerStack { get; } = damagePerStack;
}
