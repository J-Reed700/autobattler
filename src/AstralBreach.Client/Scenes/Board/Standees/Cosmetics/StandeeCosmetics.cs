using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// The cosmetics a commander's standee wears: a crown, an aura and a mantle, built under a root the standee gains the
/// first time it wears any, and a frame, which colors its rim rather than adding a mesh. A commander's equipped
/// cosmetics hold one a slot.
/// </summary>
internal sealed class StandeeCosmetics
{
    private readonly Node3D _standee;
    private Node3D? _root;

    // The ids of the cosmetics worn, in slot order.
    private string _worn = string.Empty;

    private CrownCosmetic? _crown;
    private AuraCosmetic? _aura;
    private MantleCosmetic? _mantle;

    public StandeeCosmetics(Node3D standee)
    {
        _standee = standee;
    }

    /// <summary>The color of the frame worn, or null with no frame on.</summary>
    public Color? Frame { get; private set; }

    /// <summary>
    /// The ids of <paramref name="cosmetics"/> in slot order: the same for the same cosmetics in any order, and different
    /// for any others.
    /// </summary>
    public static string Worn(IReadOnlyList<HeroCosmeticDefinition> cosmetics) =>
        string.Join('|', cosmetics.OrderBy(cosmetic => cosmetic.Slot).Select(cosmetic => cosmetic.Id.Value));

    /// <summary>
    /// Takes off what the standee wears and puts <paramref name="cosmetics"/> on; false, changing nothing, when it
    /// wears those already.
    /// </summary>
    public bool Wear(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        string worn = Worn(cosmetics);
        if (string.Equals(worn, _worn, StringComparison.Ordinal))
        {
            return false;
        }

        _worn = worn;
        Frame = null;
        _crown = null;
        _aura = null;
        _mantle = null;
        Node3D root = EmptyRoot();
        foreach (HeroCosmeticDefinition cosmetic in cosmetics)
        {
            PutOn(root, cosmetic);
        }

        return true;
    }

    /// <summary>Moves the crown, aura and mantle worn to <paramref name="beat"/>.</summary>
    public void Animate(StandeeBeat beat)
    {
        _crown?.Animate(beat);
        _aura?.Animate(beat);
        _mantle?.Animate(beat);
    }

    // The root with what it held taken off and freed, or a new one on a standee that has never worn any.
    private Node3D EmptyRoot()
    {
        if (_root is null)
        {
            _root = new Node3D { Name = "HeroCosmeticsRoot" };
            _standee.AddChild(_root);
            return _root;
        }

        foreach (Node child in _root.GetChildren())
        {
            _root.RemoveChild(child);
            child.QueueFree();
        }

        return _root;
    }

    private void PutOn(Node3D root, HeroCosmeticDefinition cosmetic)
    {
        CosmeticPaint paint = CosmeticPaint.Of(cosmetic);
        switch (cosmetic.Slot)
        {
            case CosmeticSlot.Crown:
                _crown = new CrownCosmetic(root, cosmetic.Look.VisualStyleKey, paint);
                break;
            case CosmeticSlot.Aura:
                _aura = new AuraCosmetic(root, cosmetic.Look.VisualStyleKey, paint);
                break;
            case CosmeticSlot.Frame:
                Frame = paint.Primary;
                break;
            case CosmeticSlot.Mantle:
                _mantle = new MantleCosmetic(root, cosmetic.Look.VisualStyleKey, paint);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(cosmetic), cosmetic.Slot, "Not a cosmetic slot.");
        }
    }
}
