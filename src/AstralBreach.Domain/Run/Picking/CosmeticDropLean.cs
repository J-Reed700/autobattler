namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// How far a hero trophy draw leans towards mythic trophies. It is not <see cref="DropLean"/>: that one says how far an
/// item draw leans rare, with a middle step trophies have no use for, and its ordinary draw still leans rare in later
/// acts, which no trophy weight table does. Whether a trophy draw leans at all comes from <see cref="CosmeticDropLeans"/>.
/// </summary>
internal enum CosmeticDropLean
{
    /// <summary>The source's usual weights: elites lean towards common trophies, a boss towards rare ones.</summary>
    Ordinary = 0,

    /// <summary>Weights mythic trophies up, a boss's hardest.</summary>
    Mythic = 1
}
