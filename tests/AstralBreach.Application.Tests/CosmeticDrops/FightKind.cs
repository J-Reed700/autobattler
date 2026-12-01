namespace AstralBreach.Application.Tests.CosmeticDrops;

/// <summary>The kinds of fight a run wins. Each may drop a cosmetic its own way, except the skirmish, which drops none.</summary>
internal enum FightKind
{
    Skirmish,
    Elite,

    /// <summary>An elite in an Overclocked sector.</summary>
    ApexElite,

    ActOneBoss,
    ActTwoBoss,

    /// <summary>The last act's boss, whose defeat wins the run.</summary>
    FinalBoss
}
