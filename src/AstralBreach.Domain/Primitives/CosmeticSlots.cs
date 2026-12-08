namespace AstralBreach.Domain.Primitives;

/// <summary>Single owner of the facts about <see cref="CosmeticSlot"/> as a whole.</summary>
public static class CosmeticSlots
{
    /// <summary>How many slots a commander can wear a cosmetic in.</summary>
    public static readonly int Count = Enum.GetValues<CosmeticSlot>().Length;
}
