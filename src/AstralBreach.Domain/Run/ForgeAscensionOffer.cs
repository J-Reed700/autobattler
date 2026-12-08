using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>One of the open forge camp's tributes, priced for every deck unit card that can still ascend.</summary>
/// <param name="Tribute">The tribute.</param>
/// <param name="Sacrifice">The kind of asset the tribute destroys.</param>
/// <param name="VeteranQuote">What the tribute costs to ascend a unit to the Veteran tier.</param>
/// <param name="ApexQuote">What the tribute costs to ascend a unit to the Apex tier.</param>
/// <param name="Targets">Every deck unit card that can still ascend, in deck order.</param>
/// <param name="EligibleGear">The gear items the tribute can smelt; empty unless the tribute smelts gear.</param>
/// <param name="EligibleRelics">The relics the tribute can dismantle; empty unless the tribute dismantles a relic.</param>
public sealed record ForgeAscensionOffer(
    ForgeAscensionTributeKind Tribute,
    ForgeSacrificeKind Sacrifice,
    ForgeAscensionQuote VeteranQuote,
    ForgeAscensionQuote ApexQuote,
    IReadOnlyList<ForgeAscensionTarget> Targets,
    IReadOnlyList<GearSacrificeTarget> EligibleGear,
    IReadOnlyList<RelicDefId> EligibleRelics);
