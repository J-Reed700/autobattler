using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Cosmetics;

public sealed class CommanderCosmeticAccentsTests
{
    private static readonly HeroCosmeticDefinition Mantle = Cosmetic("cos_m", CosmeticSlot.Mantle, "#112233", "#445566");
    private static readonly HeroCosmeticDefinition Crown = Cosmetic("cos_c", CosmeticSlot.Crown, "#223344", "#556677");
    private static readonly HeroCosmeticDefinition Aura = Cosmetic("cos_a", CosmeticSlot.Aura, "#334455", "#667788");
    private static readonly HeroCosmeticDefinition Frame = Cosmetic("cos_f", CosmeticSlot.Frame, "#445566", "#778899");

    [Fact]
    public void VfxAccentPrefersFrameThenAuraThenCrownThenMantle()
    {
        Assert.Null(CommanderCosmeticAccents.VfxAccentOf([]));

        Assert.Equal(AccentOf("#112233", "#445566"), CommanderCosmeticAccents.VfxAccentOf([Mantle]));
        Assert.Equal(AccentOf("#223344", "#556677"), CommanderCosmeticAccents.VfxAccentOf([Mantle, Crown]));
        Assert.Equal(AccentOf("#334455", "#667788"), CommanderCosmeticAccents.VfxAccentOf([Mantle, Crown, Aura]));
        Assert.Equal(AccentOf("#445566", "#778899"), CommanderCosmeticAccents.VfxAccentOf([Mantle, Crown, Aura, Frame]));
    }

    [Fact]
    public void TheHexIsConsecratedByTheAuraThenTheFrameAndNeverByACrownOrMantle()
    {
        Assert.Null(CommanderCosmeticAccents.ConsecrationColorOf([]));
        Assert.Null(CommanderCosmeticAccents.ConsecrationColorOf([Crown, Mantle]));

        Assert.Equal(Color.FromHtml("#445566"), CommanderCosmeticAccents.ConsecrationColorOf([Crown, Frame]));
        Assert.Equal(Color.FromHtml("#334455"), CommanderCosmeticAccents.ConsecrationColorOf([Crown, Frame, Aura]));
        Assert.Equal(Color.FromHtml("#334455"), CommanderCosmeticAccents.ConsecrationColorOf([Aura, Mantle]));
    }

    private static CommanderVfxAccent AccentOf(string primary, string secondary) =>
        new(Color.FromHtml(primary), Color.FromHtml(secondary));

    private static HeroCosmeticDefinition Cosmetic(string id, CosmeticSlot slot, string primary, string secondary) =>
        TestCosmetics.InSlot(id, slot).Painted(primary, secondary);
}
