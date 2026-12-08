namespace AstralBreach.Domain.Run.Picking;

/// <summary>How far an item draw leans towards rare gear, whatever the act.</summary>
internal enum DropLean
{
    /// <summary>Leans rare only where <see cref="RarerDrops"/> says drops lean rarer: the shop's stock and the ordinary battle drops.</summary>
    Ordinary = 0,

    /// <summary>Leans rare in every act, as elite, Bounty Signal, vault and armory drops do.</summary>
    Rare = 1,

    /// <summary>Leans rare in every act and gives mythic items an extra weight, as apex drops do.</summary>
    Mythic = 2
}
