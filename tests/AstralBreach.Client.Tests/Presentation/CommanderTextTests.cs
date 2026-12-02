using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CommanderTextTests
{
    [Fact]
    public void ACommanderIsNamedWithTheirTitle() =>
        Assert.Equal(
            "Vaelis, The Aegis-Conduit  —  Hardlight Bastion & Orbital Mechs",
            CommanderText.NameAndTitle(TestContent.LoadCatalog().Commanders[new CommanderDefId("vaelis")]));

    [Fact]
    public void ACommanderOfNoNameIsRefusedAsNull() =>
        Assert.Throws<ArgumentNullException>(() => CommanderText.NameAndTitle(null!));
}
