using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>One of the Forge Camp's selectable Ascension tribute offers and its pre-mapped target &amp; sacrifice rows.</summary>
internal sealed record ForgeAscendOfferModel(
    ForgeAscensionTributeKind Tribute,
    string TributeTitle,
    string VeteranLine,
    string ApexLine,
    string SacrificeStepHeader,
    ForgeAscensionSacrificesSnapshot Sacrifices,
    ForgeAscendOfferChoices Choices)
{
    /// <summary>Whether the tribute destroys an asset the player picks, so the offer shows a sacrifice list rather than a ledger.</summary>
    public bool RequiresSacrificePick => !Sacrifices.DestroysNothing;

    /// <summary>The kind of asset the tribute destroys.</summary>
    public ForgeSacrificeKind Sacrifice => Sacrifices.Required;

    /// <summary>The unit this offer shows for <paramref name="card"/>.</summary>
    /// <exception cref="InvalidOperationException">The offer doesn't show the card: a pick is only ever made on a shown unit.</exception>
    public ForgeAscendTargetModel TargetFor(RunCardId card) => Choices.Targets.FirstOrDefault(target => target.Card.RunCardId == card)
        ?? throw new InvalidOperationException($"The unit picked on the ascend tab ({card}) isn't one the ascend tab shows.");

    /// <summary>The sacrifice rows to pick from once <paramref name="target"/> is picked, or none yet while no unit is picked for a card sacrifice.</summary>
    /// <exception cref="InvalidOperationException">The tribute destroys no asset, so it lists no sacrifices.</exception>
    public IReadOnlyList<ForgeAscendSacrificeRowModel> SacrificesFor(ForgeAscendTargetModel? target) => Sacrifice switch
    {
        ForgeSacrificeKind.Card => target?.Options.CardSacrifices ?? [],
        ForgeSacrificeKind.Gear or ForgeSacrificeKind.Relic => Choices.SharedSacrifices.Items,
        ForgeSacrificeKind.None => throw new InvalidOperationException($"{Tribute} destroys no asset, so it lists no sacrifices."),
        _ => throw new ArgumentOutOfRangeException(nameof(Sacrifice), Sacrifice, "Unknown sacrifice kind.")
    };

    /// <summary>The resource ledger to show, for <paramref name="target"/> once one is picked.</summary>
    /// <exception cref="InvalidOperationException">The tribute destroys an asset, so it shows no ledger.</exception>
    public string LedgerFor(ForgeAscendTargetModel? target) => (target is null ? Choices.SharedSacrifices.DefaultLedgerNote : target.Options.LedgerNote)
        ?? throw new InvalidOperationException($"{Tribute} destroys an asset, so it shows no resource ledger.");

    /// <summary>The payment that confirms this offer with <paramref name="picked"/>, the sacrifice the player picked, if it asks for one.</summary>
    /// <exception cref="InvalidOperationException">The tribute asks for a sacrifice and none is picked.</exception>
    public ForgeAscensionPayment PaymentWith(ForgeSacrifice? picked) => RequiresSacrificePick
        ? new ForgeAscensionPayment(Tribute, picked ?? throw new InvalidOperationException($"{Tribute} asks for a sacrifice and none is picked."))
        : ForgeAscensionPayment.ResourceOnly(Tribute);
}
