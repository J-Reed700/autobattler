using AstralBreach.Gate.Commands;

namespace AstralBreach.Gate.Tests.Commands;

[Collection(ProcessEnvironment.Name)]
public sealed class EnvironmentGuardTests
{
    private const string Golden = "ASTRAL_UPDATE_GOLDEN";

    [Fact]
    public void ATestModeVariableStopsTheRun()
    {
        Environment.SetEnvironmentVariable(Golden, "1");
        try
        {
            GateException refused = Assert.Throws<GateException>(EnvironmentGuard.RequireCheckingMode);
            Assert.Contains(Golden, refused.Message, StringComparison.Ordinal);
        }
        finally
        {
            Environment.SetEnvironmentVariable(Golden, null);
        }
    }

    [Fact]
    public void AnEmptyVariableIsUnset()
    {
        Environment.SetEnvironmentVariable(Golden, "");
        try
        {
            EnvironmentGuard.RequireCheckingMode();
        }
        finally
        {
            Environment.SetEnvironmentVariable(Golden, null);
        }
    }
}
