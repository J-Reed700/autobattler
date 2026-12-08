namespace AstralBreach.Domain.Primitives;

/// <summary>
/// The player's chosen payment for one of the Forge Camp's offered Ascension tributes: the tribute and the asset it
/// destroys. The asset is of the kind the tribute demands, so a payment never lacks or oversupplies one.
/// </summary>
public sealed record ForgeAscensionPayment
{
    /// <exception cref="ArgumentException"><paramref name="sacrifice"/> is not the kind of asset <paramref name="tribute"/> demands.</exception>
    public ForgeAscensionPayment(ForgeAscensionTributeKind tribute, ForgeSacrifice sacrifice)
    {
        ArgumentNullException.ThrowIfNull(sacrifice);
        ForgeSacrificeKind demanded = ForgeAscensionTributeKinds.SacrificeOf(tribute);
        if (sacrifice.Kind != demanded)
        {
            throw new ArgumentException($"{tribute} demands a {demanded} sacrifice, not a {sacrifice.Kind} one.", nameof(sacrifice));
        }

        Tribute = tribute;
        Sacrifice = sacrifice;
    }

    public ForgeAscensionTributeKind Tribute { get; }

    public ForgeSacrifice Sacrifice { get; }

    public static ForgeAscensionPayment ResourceOnly(ForgeAscensionTributeKind tribute) => new(tribute, ForgeSacrifice.None);
}
