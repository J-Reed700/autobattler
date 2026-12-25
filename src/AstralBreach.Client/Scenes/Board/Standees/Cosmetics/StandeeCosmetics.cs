using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// The cosmetics a commander's standee wears: a crown and mantle mounted to track the live card pose, a ground-plane
/// aura sigil + motes + particles, and a frame look + set resonance driving the standee shader.
/// </summary>
internal sealed class StandeeCosmetics
{
    private readonly Node3D _standee;
    private Node3D? _root;
    private Node3D? _cardMount;

    private ActiveCosmeticSetSnapshot? _activeSet;

    private CrownCosmetic? _crown;
    private AuraCosmetic? _aura;
    private MantleCosmetic? _mantle;
    private string _worn = string.Empty;

    public StandeeCosmetics(Node3D standee)
    {
        _standee = standee;
    }

    /// <summary>The frame shader look worn, or null with no frame on.</summary>
    public FrameCosmeticLook? Frame { get; private set; }

    /// <summary>True while a crown cosmetic is worn, so HUD readouts clear it cleanly.</summary>
    public bool HasCrown => _crown is not null;

    /// <summary>The color the commander's hex is consecrated in by what is worn.</summary>
    public Color? ConsecrationColor { get; private set; }

    /// <summary>Set resonance intensity for the active set.</summary>
    public float SetResonance => CosmeticSetResonance.Of(_activeSet);

    /// <summary>
    /// The ids of <paramref name="cosmetics"/> in slot order: the same for the same cosmetics in any order, and different
    /// for any others.
    /// </summary>
    public static string Worn(IReadOnlyList<HeroCosmeticDefinition> cosmetics) =>
        string.Join('|', cosmetics.OrderBy(static cosmetic => CosmeticShaderCodes.SlotKind(cosmetic.Slot)).Select(static cosmetic => cosmetic.Id.Value));

    /// <summary>Whether the standee already wears exactly <paramref name="cosmetics"/>.</summary>
    /// <exception cref="ArgumentException"><paramref name="cosmetics"/> holds more than one cosmetic for the same slot.</exception>
    public bool IsWearing(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        RequireDistinctSlots(cosmetics);
        return string.Equals(Worn(cosmetics), _worn, StringComparison.Ordinal);
    }

    /// <summary>Takes off what the standee wears and puts <paramref name="cosmetics"/> on.</summary>
    /// <exception cref="ArgumentException"><paramref name="cosmetics"/> holds more than one cosmetic for the same slot.</exception>
    public void Wear(IReadOnlyList<HeroCosmeticDefinition> cosmetics, float cardRestHeight)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        RequireDistinctSlots(cosmetics);
        _worn = Worn(cosmetics);
        ConsecrationColor = CommanderCosmeticAccents.ConsecrationColorOf(cosmetics);
        ClearAttachments();
        Node3D root = EmptyRoot();
        bool needsCardMount = cosmetics.Any(static c => c.Slot is CosmeticSlot.Crown or CosmeticSlot.Mantle);
        Node3D? cardMount = needsCardMount ? AddCardMount(root, cardRestHeight) : null;
        foreach (HeroCosmeticDefinition cosmetic in cosmetics)
        {
            PutOn(root, cardMount, cosmetic);
        }

        ApplyResonanceToAttachments();
    }

    /// <summary>Applies <paramref name="activeSet"/> resonance to worn cosmetics; true when the resonance state changed.</summary>
    public bool ApplySetResonance(ActiveCosmeticSetSnapshot? activeSet)
    {
        if (Equals(_activeSet, activeSet))
        {
            return false;
        }

        _activeSet = activeSet;
        ApplyResonanceToAttachments();
        return true;
    }

    /// <summary>Updates the card mount's rest height when the standee's size settles before the next frame.</summary>
    public void RestAt(float cardRestHeight)
    {
        if (_cardMount is not null)
        {
            _cardMount.Position = new Vector3(0.0f, cardRestHeight, 0.0f);
        }
    }

    /// <summary>Tracks <paramref name="pose"/> for card-mounted attachments and animates every worn cosmetic to <paramref name="beat"/>.</summary>
    public void Animate(StandeePose pose, StandeeBeat beat)
    {
        if (_cardMount is not null)
        {
            _cardMount.Position = pose.CardPosition;
            _cardMount.RotationDegrees = pose.CardRotationDegrees;
            _cardMount.Scale = pose.CardScale;
        }

        float resonance = SetResonance;
        _crown?.Animate(beat, resonance);
        _aura?.Animate(beat, resonance);
        _mantle?.Animate(beat);
    }

    private void ClearAttachments()
    {
        Frame = null;
        _crown = null;
        _aura = null;
        _mantle = null;
    }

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

        _cardMount = null;
        return _root;
    }

    private Node3D AddCardMount(Node3D root, float cardRestHeight)
    {
        _cardMount = new Node3D
        {
            Name = "CosmeticCardMount",
            Position = new Vector3(0.0f, cardRestHeight, 0.0f),
            RotationDegrees = new Vector3(StandeeMotion.CardTiltDegrees, 0.0f, 0.0f)
        };
        root.AddChild(_cardMount);
        return _cardMount;
    }

    private void PutOn(Node3D root, Node3D? cardMount, HeroCosmeticDefinition cosmetic)
    {
        CosmeticPaint paint = CosmeticPaint.Of(cosmetic);
        switch (cosmetic.Slot)
        {
            case CosmeticSlot.Crown:
                _crown = new CrownCosmetic(cardMount!, cosmetic.Look.Style, paint);
                break;
            case CosmeticSlot.Aura:
                _aura = new AuraCosmetic(root, cosmetic.Look.Style, paint);
                break;
            case CosmeticSlot.Frame:
                Frame = FrameCosmeticLook.Of(cosmetic.Look.Style, paint);
                break;
            case CosmeticSlot.Mantle:
                _mantle = new MantleCosmetic(cardMount!, cosmetic.Look.Style, paint);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(cosmetic), cosmetic.Slot, "Not a cosmetic slot.");
        }
    }

    private static void RequireDistinctSlots(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        var seen = new HashSet<CosmeticSlot>();
        foreach (HeroCosmeticDefinition cosmetic in cosmetics)
        {
            if (!seen.Add(cosmetic.Slot))
            {
                throw new ArgumentException($"More than one cosmetic was given for slot {cosmetic.Slot}.", nameof(cosmetics));
            }
        }
    }

    private void ApplyResonanceToAttachments()
    {
        float resonance = SetResonance;
        _crown?.ApplyResonance(resonance);
        _aura?.ApplyResonance(resonance);
        _mantle?.ApplyResonance(resonance);
    }
}
