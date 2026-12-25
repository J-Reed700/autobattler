namespace AstralBreach.Gate.Catalog;

/// <summary>The project files the gate's steps build, test or run, by repository path.</summary>
internal static class GateProjects
{
    public const string Client = "src/AstralBreach.Client/AstralBreach.Client.csproj";
    public const string BalanceRunner = "tools/AstralBreach.BalanceRunner/AstralBreach.BalanceRunner.csproj";
    public const string Gate = "tools/AstralBreach.Gate/AstralBreach.Gate.csproj";
    public const string TestSupport = "tests/AstralBreach.TestSupport/AstralBreach.TestSupport.csproj";
    public const string DomainTests = "tests/AstralBreach.Domain.Tests/AstralBreach.Domain.Tests.csproj";
    public const string ApplicationTests = "tests/AstralBreach.Application.Tests/AstralBreach.Application.Tests.csproj";
    public const string ArchitectureTests = "tests/AstralBreach.Architecture.Tests/AstralBreach.Architecture.Tests.csproj";
    public const string AudioTests = "tests/AstralBreach.Audio.Tests/AstralBreach.Audio.Tests.csproj";
    public const string ArtTests = "tests/AstralBreach.Art.Tests/AstralBreach.Art.Tests.csproj";
    public const string ClientTests = "tests/AstralBreach.Client.Tests/AstralBreach.Client.Tests.csproj";
    public const string TestSupportTests = "tests/AstralBreach.TestSupport.Tests/AstralBreach.TestSupport.Tests.csproj";
    public const string BalanceRunnerTests = "tests/AstralBreach.BalanceRunner.Tests/AstralBreach.BalanceRunner.Tests.csproj";
    public const string GateTests = "tests/AstralBreach.Gate.Tests/AstralBreach.Gate.Tests.csproj";
    public const string PixelForgeTests = "external/PixelForge/tests/PixelForge.Tests/PixelForge.Tests.csproj";

    /// <summary>The solution the gate restores in one pass before it builds anything with restore turned off.</summary>
    public const string Solution = "AstralBreach.slnx";
}
