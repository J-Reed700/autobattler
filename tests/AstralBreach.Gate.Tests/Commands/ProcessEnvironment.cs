namespace AstralBreach.Gate.Tests.Commands;

/// <summary>Tests that set the process's environment variables, which every test shares, run one at a time.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ProcessEnvironment
{
    public const string Name = "Process environment";
}
