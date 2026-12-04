namespace AstralBreach.Domain.Content;

/// <summary>What a sector adds to the Salvage its battle pays: a multiplier of it, then a flat amount.</summary>
/// <param name="Multiplier">What the Salvage is multiplied by.</param>
/// <param name="Flat">The Salvage added after the multiplier.</param>
public sealed record SalvageBonus(double Multiplier, int Flat)
{
    /// <summary>No bonus.</summary>
    public static SalvageBonus None { get; } = new(1.0, 0);

    /// <summary>The Salvage <paramref name="salvage"/> comes to under this bonus.</summary>
    public int Apply(int salvage) => (int)Math.Round(salvage * Multiplier) + Flat;
}
