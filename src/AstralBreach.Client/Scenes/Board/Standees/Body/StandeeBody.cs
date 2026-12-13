using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// What a standee is made of: its pedestal, its card, and the light its pedestal casts. Shown in a unit's look, it
/// resizes only when the size changes, and loads the unit's portrait only when the unit or its promotion stage changes,
/// or its portrait is still missing.
/// </summary>
internal sealed class StandeeBody
{
    private readonly ArtLibrary _art;
    private readonly StandeePedestal _pedestal;
    private readonly StandeeCard _card;
    private readonly OmniLight3D _light;
    private StandeeSize? _size;
    private UnitDefId _portraitUnit;
    private PromotionStage _portraitStage;
    private Texture2D? _portrait;

    /// <summary>Builds the body onto <paramref name="standee"/>: the pedestal, then the card, then the light.</summary>
    public StandeeBody(ArtLibrary art, Node3D standee)
    {
        _art = art;
        _pedestal = new StandeePedestal(standee);
        _card = new StandeeCard(standee, StandeeSize.Plain);
        _light = AddLight(standee);
    }

    /// <summary>Shows <paramref name="unit"/> in <paramref name="look"/>.</summary>
    public void Show(StandeeLook look, UnitDefId unit)
    {
        Resize(look.Size);
        _pedestal.Glow(look.Pedestal);
        _pedestal.ShowHalo(look.Apex);
        _light.Visible = look.Aura.Visible;
        _light.LightColor = look.Aura.Color;
        _light.LightEnergy = look.Aura.Energy;
        _card.Paint(look.Card, PortraitOf(unit, look.Stage));
    }

    /// <summary>Poses the card and turns the apex halo to <paramref name="beat"/>, <paramref name="haloScale"/> times as wide as built.</summary>
    public void Pose(StandeePose pose, StandeeBeat beat, float haloScale)
    {
        _card.Pose(pose);
        _pedestal.TurnHalo(beat, haloScale);
    }

    /// <summary>Turns the card's portrait to <paramref name="facing"/>.</summary>
    public void Face(StandeeFacing facing) => _card.Face(facing);

    /// <summary>Flashes the card for a hit, gold-white for a <paramref name="critical"/> one.</summary>
    public void FlashHit(bool critical) => _card.FlashHit(critical);

    /// <summary>Fades the card's hit flash over <paramref name="delta"/> seconds.</summary>
    public void FadeHitFlash(float delta) => _card.FadeHitFlash(delta);

    // The light under commanders, bosses, heroes and apex units, hidden until a look shows it.
    private static OmniLight3D AddLight(Node3D standee)
    {
        var light = new OmniLight3D
        {
            Name = "HeroAuraLight",
            Position = new Vector3(0.0f, 0.55f, 0.35f),
            OmniRange = 3.2f,
            LightEnergy = 0.85f,
            LightColor = AstralPalette.Gold,
            Visible = false
        };
        standee.AddChild(light);
        return light;
    }

    private void Resize(StandeeSize size)
    {
        if (size == _size)
        {
            return;
        }

        _size = size;
        _pedestal.Resize(size.PedestalScale);
        _card.Resize(size.CardSize);
    }

    private Texture2D PortraitOf(UnitDefId unit, PromotionStage stage)
    {
        if (_portrait is null || _portraitUnit != unit || _portraitStage != stage)
        {
            _portraitUnit = unit;
            _portraitStage = stage;
            _portrait = _art.GetUnitCutout(unit, stage);
        }

        return _portrait;
    }
}
