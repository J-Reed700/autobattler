using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CommanderTextTests
{
    [Fact]
    public void ACommanderIsNamedWithTheirTitle() =>
        Assert.Equal(
            "Vaelis, The Aegis-Conduit  —  Hardlight Bastion & Orbital Mechs",
            CommanderText.NameAndTitle(ShippedContent.Catalog.Commanders[new CommanderDefId("vaelis")]));

    [Fact]
    public void ACommanderOfNoNameIsRefusedAsNull() =>
        Assert.Throws<ArgumentNullException>(() => CommanderText.NameAndTitle(null!));
}
