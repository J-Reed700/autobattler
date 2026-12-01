using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class DossierSubCardModelTests
{
    [Fact]
    public void ASubCardsTitleIsInCapitals() => Assert.Equal(
        new DossierSubCardModel("ACTIVE · OVERDRIVE", "Shields allies.", AstralPalette.ManaBlue),
        DossierSubCardModel.Titled("ACTIVE · Overdrive", "Shields allies.", AstralPalette.ManaBlue));
}
