namespace AstralBreach.Domain.Primitives;

/// <summary>The asset a player offers up to pay a Forge Ascension tribute, or that the tribute asks for none.</summary>
public abstract record ForgeSacrifice
{
    private ForgeSacrifice()
    {
    }

    /// <summary>Which kind of asset this is.</summary>
    public abstract ForgeSacrificeKind Kind { get; }

    /// <summary>The sacrifice of a tribute that destroys nothing.</summary>
    public static ForgeSacrifice None { get; } = new NoSacrifice();

    public static ForgeSacrifice OfCard(RunCardId cardId) => new CardSacrifice(cardId);

    public static ForgeSacrifice OfGear(GearSacrificeTarget gear)
    {
        ArgumentNullException.ThrowIfNull(gear);
        return new GearSacrifice(gear);
    }

    public static ForgeSacrifice OfRelic(RelicDefId relicId) => new RelicSacrifice(relicId);

    /// <summary>No asset is destroyed.</summary>
    public sealed record NoSacrifice : ForgeSacrifice
    {
        public override ForgeSacrificeKind Kind => ForgeSacrificeKind.None;
    }

    /// <summary>A deck card is destroyed.</summary>
    public sealed record CardSacrifice(RunCardId CardId) : ForgeSacrifice
    {
        public override ForgeSacrificeKind Kind => ForgeSacrificeKind.Card;
    }

    /// <summary>A Cybernetic Gear item is smelted.</summary>
    public sealed record GearSacrifice : ForgeSacrifice
    {
        internal GearSacrifice(GearSacrificeTarget gear)
        {
            ArgumentNullException.ThrowIfNull(gear);
            Gear = gear;
        }

        public GearSacrificeTarget Gear { get; }

        public override ForgeSacrificeKind Kind => ForgeSacrificeKind.Gear;
    }

    /// <summary>A relic is dismantled.</summary>
    public sealed record RelicSacrifice(RelicDefId RelicId) : ForgeSacrifice
    {
        public override ForgeSacrificeKind Kind => ForgeSacrificeKind.Relic;
    }
}
