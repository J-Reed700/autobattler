using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class AttachmentBonusTextTests
{
    [Fact]
    public void EachBonusIsNamedInTheDossiersOrder() => Assert.Equal(
        "+12 HP · +6 ATK · +8 FLX · +2 ARM · +0.1 HST · +15% CRIT · +12% LEECH · +1.5 MANA/s · +1 RNG · +3 THORNS · +10 SHD · PROMOTES",
        AttachmentBonusText.For(new TriggerAttachment(
            StatBonuses: new StatModifier { MaxHp = 12, Attack = 6, Flux = 8, Armor = 2, Haste = 0.1, CritChance = 0.15, Leech = 0.12, ManaRegen = 1.5, Range = 1 },
            Thorns: 3,
            Shield: 10,
            PromotesTarget: true)));

    [Fact]
    public void HasteKeepsUpToTwoDecimals() =>
        Assert.Equal("+0.15 HST", AttachmentBonusText.For(new TriggerAttachment(StatBonuses: new StatModifier { Haste = 0.15 })));

    [Fact]
    public void AHasteOrLeechTooSmallToMatterIsLeftOut() =>
        Assert.Null(AttachmentBonusText.For(new TriggerAttachment(StatBonuses: new StatModifier { Haste = 1e-7, Leech = 1e-7 })));

    [Fact]
    public void AnAttachmentAddingNothingHasNoLine() => Assert.Null(AttachmentBonusText.For(new TriggerAttachment()));
}
