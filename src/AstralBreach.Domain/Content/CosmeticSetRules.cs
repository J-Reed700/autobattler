using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>Single owner of cosmetic set sizing and set-resonance evaluation.</summary>
public static class CosmeticSetRules
{
    /// <summary>A complete set holds one piece for each slot.</summary>
    public static readonly int PiecesPerSet = CosmeticSlots.Count;

    /// <summary>How many worn pieces of one set make it resonate.</summary>
    public const int ResonanceThreshold = 3;

    /// <summary>
    /// Evaluates <paramref name="equipped"/> against <paramref name="catalog"/> and returns the resonant set when at
    /// least <see cref="ResonanceThreshold"/> pieces share a <see cref="CosmeticSetId"/>, or null otherwise.
    /// </summary>
    /// <exception cref="UnknownContentException">An equipped cosmetic ID is absent from <paramref name="catalog"/>.</exception>
    /// <exception cref="InvalidOperationException">An equipped cosmetic is worn in a slot other than its own.</exception>
    public static ActiveCosmeticSet? Evaluate(
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped,
        IContentDefinitions catalog)
    {
        ArgumentNullException.ThrowIfNull(equipped);
        ArgumentNullException.ThrowIfNull(catalog);

        Dictionary<CosmeticSetId, int> counts = [];
        foreach ((CosmeticSlot slot, CosmeticDefId cosmeticId) in equipped)
        {
            if (!catalog.Cosmetics.TryGetValue(cosmeticId, out HeroCosmeticDefinition? cosmetic))
            {
                throw new UnknownContentException($"Unknown cosmetic '{cosmeticId.Value}'.");
            }

            if (!cosmetic.FitsSlot(slot))
            {
                throw new InvalidOperationException(
                    $"Cosmetic '{cosmeticId.Value}' belongs in slot '{cosmetic.Slot}', not '{slot}'.");
            }

            CosmeticSetId setId = cosmetic.Acquisition.SetId;
            counts[setId] = counts.TryGetValue(setId, out int current) ? current + 1 : 1;
        }

        foreach ((CosmeticSetId setId, int count) in counts)
        {
            if (count >= ResonanceThreshold)
            {
                return new ActiveCosmeticSet(setId, count, PiecesPerSet);
            }
        }

        return null;
    }
}
