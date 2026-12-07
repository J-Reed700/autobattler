using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>
/// A crown floating above a commander's card, tracking its live pose while staying upright, bobbing and turning in
/// one of six dual-tone styles with HDR emission above the board's bloom threshold.
/// </summary>
internal sealed class CrownCosmetic
{
    // In card-mount local space (rest height 0.91m, tilt -26 deg), y=1.28 places the crown around world y=2.05m.
    private const float LocalHeight = 1.28f;
    private const float LocalBack = -0.02f;
    private const float BaseScale = 1.35f;

    // HDR energies cleanly above BoardEnvironment.GlowHdrThreshold (1.25f).
    private const float PrimaryEnergy = 1.95f;
    private const float SecondaryEnergy = 1.75f;

    private const float BobHeight = 0.032f;
    private const float BobSpeed = 3.1f;
    private const float TurnSpeed = 34.0f;
    private const float OrbitSpinSpeed = 72.0f;

    private readonly Node3D _pivot = new()
    {
        Name = "CosmeticCrownPivot",
        Position = new Vector3(0.0f, LocalHeight, LocalBack),
        RotationDegrees = new Vector3(-StandeeMotion.CardTiltDegrees, 0.0f, 0.0f),
        Scale = Vector3.One * BaseScale
    };

    private readonly Node3D _spinPivot = new() { Name = "CosmeticCrownSpin" };
    private readonly StandardMaterial3D _primaryMat;
    private readonly StandardMaterial3D _secondaryMat;
    private readonly Node3D? _innerOrbit;
    private readonly Node3D? _outerOrbit;

    /// <summary>Builds a crown of <paramref name="style"/> in <paramref name="paint"/> onto <paramref name="cardMount"/>.</summary>
    public CrownCosmetic(Node3D cardMount, CosmeticStyle style, CosmeticPaint paint)
    {
        cardMount.AddChild(_pivot);
        _pivot.AddChild(_spinPivot);
        _primaryMat = paint.PrimaryMetal(PrimaryEnergy);
        _secondaryMat = paint.SecondaryMetal(SecondaryEnergy);
        (_innerOrbit, _outerOrbit) = CrownMeshes.Build(_spinPivot, style, _primaryMat, _secondaryMat);
    }

    /// <summary>Maps a crown <paramref name="style"/> to its style code (1..6). Throws for any non-crown style.</summary>
    public static int StyleCodeOf(CosmeticStyle style) => style switch
    {
        CosmeticStyle.HaloTorus => 1,
        CosmeticStyle.TriSpire => 2,
        CosmeticStyle.EmberCrest => 3,
        CosmeticStyle.CrescentHorns => 4,
        CosmeticStyle.LaurelArc => 5,
        CosmeticStyle.OrbitDiadem => 6,
        CosmeticStyle.HexShards or CosmeticStyle.CinderRing or CosmeticStyle.FrostOrbit
            or CosmeticStyle.SporeMotes or CosmeticStyle.CoronaRings or CosmeticStyle.KineticBands
            or CosmeticStyle.BrassBevel or CosmeticStyle.PrismFoil or CosmeticStyle.MoltenRim
            or CosmeticStyle.LunarRim or CosmeticStyle.HazardRim or CosmeticStyle.JadeRim
            or CosmeticStyle.WingPinions or CosmeticStyle.ClockBlades or CosmeticStyle.AnvilShoulders
            or CosmeticStyle.BoneSpines or CosmeticStyle.MoonArcs or CosmeticStyle.JetFins =>
            throw new InvalidOperationException($"No crown is drawn in the style '{style}'."),
        _ => throw new ArgumentOutOfRangeException(nameof(style), style, "Not a cosmetic style."),
    };

    /// <summary>Updates emission energy for <paramref name="setResonance"/>.</summary>
    public void ApplyResonance(float setResonance)
    {
        _primaryMat.EmissionEnergyMultiplier = PrimaryEnergy + (setResonance * 0.45f);
        _secondaryMat.EmissionEnergyMultiplier = SecondaryEnergy + (setResonance * 0.40f);
    }

    /// <summary>Bobs, spins and pulses the crown to <paramref name="beat"/> and <paramref name="setResonance"/>.</summary>
    public void Animate(StandeeBeat beat, float setResonance)
    {
        _pivot.Position = new Vector3(0.0f, LocalHeight + (BobHeight * beat.Wave(BobSpeed)), LocalBack);
        float pulse = 1.0f + (setResonance * 0.06f * beat.Wave(4.2f));
        _pivot.Scale = Vector3.One * (BaseScale * (1.0f + (setResonance * 0.08f)) * pulse);
        _spinPivot.RotationDegrees = new Vector3(0.0f, beat.Spin(TurnSpeed), 0.0f);

        if (_innerOrbit is not null)
        {
            _innerOrbit.RotationDegrees = new Vector3(24.0f, beat.Spin(OrbitSpinSpeed), 16.0f);
        }

        if (_outerOrbit is not null)
        {
            _outerOrbit.RotationDegrees = new Vector3(-26.0f, -beat.Spin(OrbitSpinSpeed * 0.8f), -18.0f);
        }
    }
}
