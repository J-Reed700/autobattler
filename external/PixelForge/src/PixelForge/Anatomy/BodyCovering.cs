using System.Collections.Frozen;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// What each region of the body is made of. The anatomy itself takes the covering's material, so a shirt or a
/// mail undersuit follows the chest and the arms' muscles rather than sitting on them as a separate shell.
/// </summary>
public sealed class BodyCovering
{
    private readonly FrozenDictionary<BodyRegion, MaterialSlot> _regions;

    private BodyCovering(FrozenDictionary<BodyRegion, MaterialSlot> regions) => _regions = regions;

    /// <summary>Every region bare skin.</summary>
    public static BodyCovering Bare { get; } = Uniform(MaterialSlot.Skin);

    public MaterialSlot this[BodyRegion region] => _regions[region];

    /// <summary>Every region the same material: a full bodysuit.</summary>
    public static BodyCovering Uniform(MaterialSlot material) =>
        new(Enum.GetValues<BodyRegion>().ToFrozenDictionary(region => region, _ => material));

    /// <summary>A copy with <paramref name="regions"/> covered in <paramref name="material"/>.</summary>
    public BodyCovering With(MaterialSlot material, params ReadOnlySpan<BodyRegion> regions)
    {
        var copy = new Dictionary<BodyRegion, MaterialSlot>(_regions);
        foreach (BodyRegion region in regions)
        {
            copy[region] = material;
        }

        return new BodyCovering(copy.ToFrozenDictionary());
    }
}
