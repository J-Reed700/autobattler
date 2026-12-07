using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects;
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
    private const float ResonancePartial = 0.65f;
    private const float ResonanceComplete = 1.0f;

    private readonly Node3D _standee;
    private Node3D? _root;
    private Node3D? _cardMount;

    private string _worn = string.Empty;
    private ActiveCosmeticSetSnapshot? _activeSet;

    private CrownCosmetic? _crown;
    private AuraCosmetic? _aura;
    private MantleCosmetic? _mantle;
    private Color? _auraPrimary;
    private CommanderVfxAccent? _vfxAccent;

    public StandeeCosmetics(Node3D standee)
    {
        _standee = standee;
    }

    /// <summary>The frame shader look worn, or null with no frame on.</summary>
    public FrameCosmeticLook? Frame { get; private set; }

    /// <summary>True while a crown cosmetic is worn, so HUD readouts clear it cleanly.</summary>
    public bool HasCrown => _crown is not null;

    /// <summary>The equipped Aura primary color, or Frame primary color when no Aura is worn.</summary>
    public Color? ConsecrationColor => _auraPrimary ?? Frame?.Primary;

    /// <summary>Primary and secondary accent colors from the commander's equipped cosmetics for combat VFX.</summary>
    public CommanderVfxAccent? VfxAccent => _vfxAccent;

    /// <summary>Set resonance intensity (0 without resonance, 0.65 for 3/4 resonance, 1.0 for 4/4 complete).</summary>
    public float SetResonance => _activeSet switch
    {
        { IsComplete: true } => ResonanceComplete,
        { HasResonance: true } => ResonancePartial,
        _ => 0.0f,
    };

    /// <summary>
    /// The ids of <paramref name="cosmetics"/> in slot order: the same for the same cosmetics in any order, and different
    /// for any others.
    /// </summary>
    public static string Worn(IReadOnlyList<HeroCosmeticDefinition> cosmetics) =>
        string.Join('|', cosmetics.OrderBy(cosmetic => cosmetic.Slot).Select(cosmetic => cosmetic.Id.Value));

    /// <summary>
    /// Selects combat VFX accent colors from <paramref name="cosmetics"/> in slot priority (Frame, Aura, Crown,
    /// Mantle), or null when none are worn.
    /// </summary>
    public static CommanderVfxAccent? VfxAccentOf(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        HeroCosmeticDefinition? chosen = cosmetics
            .OrderBy(c => VfxPriority(c.Slot))
            .FirstOrDefault();
        if (chosen is null)
        {
            return null;
        }

        CosmeticPaint paint = CosmeticPaint.Of(chosen);
        return new CommanderVfxAccent(paint.Primary, paint.Secondary);
    }

    private static int VfxPriority(CosmeticSlot slot) => slot switch
    {
        CosmeticSlot.Frame => 0,
        CosmeticSlot.Aura => 1,
        CosmeticSlot.Crown => 2,
        CosmeticSlot.Mantle => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "Not a cosmetic slot."),
    };

    /// <summary>
    /// Takes off what the standee wears and puts <paramref name="cosmetics"/> on; false, changing nothing, when it
    /// wears those already.
    /// </summary>
    public bool Wear(IReadOnlyList<HeroCosmeticDefinition> cosmetics, float cardRestHeight)
    {
        string worn = Worn(cosmetics);
        if (string.Equals(worn, _worn, StringComparison.Ordinal))
        {
            return false;
        }

        _worn = worn;
        ClearAttachments();
        Node3D root = EmptyRoot();
        Node3D cardMount = AddCardMount(root, cardRestHeight);
        foreach (HeroCosmeticDefinition cosmetic in cosmetics)
        {
            PutOn(root, cardMount, cosmetic);
        }

        ApplyResonanceToAttachments();
        return true;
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
        _auraPrimary = null;
        _vfxAccent = null;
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

    private void PutOn(Node3D root, Node3D cardMount, HeroCosmeticDefinition cosmetic)
    {
        CosmeticPaint paint = CosmeticPaint.Of(cosmetic);
        _vfxAccent ??= new CommanderVfxAccent(paint.Primary, paint.Secondary);
        switch (cosmetic.Slot)
        {
            case CosmeticSlot.Crown:
                _crown = new CrownCosmetic(cardMount, cosmetic.Look.Style, paint);
                break;
            case CosmeticSlot.Aura:
                _aura = new AuraCosmetic(root, cosmetic.Look.Style, paint);
                _auraPrimary = paint.Primary;
                break;
            case CosmeticSlot.Frame:
                Frame = FrameCosmeticLook.Of(cosmetic.Look.Style, paint);
                _vfxAccent = new CommanderVfxAccent(paint.Primary, paint.Secondary);
                break;
            case CosmeticSlot.Mantle:
                _mantle = new MantleCosmetic(cardMount, cosmetic.Look.Style, paint);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(cosmetic), cosmetic.Slot, "Not a cosmetic slot.");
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
