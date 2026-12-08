namespace AstralBreach.Domain.Primitives;

/// <summary>What each <see cref="ForgeAscensionTributeKind"/> demands of the player beyond its resource price.</summary>
public static class ForgeAscensionTributeKinds
{
    /// <summary>The kind of asset <paramref name="kind"/> destroys.</summary>
    public static ForgeSacrificeKind SacrificeOf(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.UnitCannibalize
            or ForgeAscensionTributeKind.OverclockedPurge
            or ForgeAscensionTributeKind.TacticalLiquidation => ForgeSacrificeKind.Card,
        ForgeAscensionTributeKind.GearSmelt => ForgeSacrificeKind.Gear,
        ForgeAscensionTributeKind.RelicOffering => ForgeSacrificeKind.Relic,
        ForgeAscensionTributeKind.AstralBullion
            or ForgeAscensionTributeKind.BloodTithe => ForgeSacrificeKind.None,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown Forge Ascension tribute kind.")
    };

    /// <summary>Whether <paramref name="kind"/> destroys no asset, so it is paid in resources alone.</summary>
    public static bool DestroysNothing(ForgeAscensionTributeKind kind) => SacrificeOf(kind) == ForgeSacrificeKind.None;
}
