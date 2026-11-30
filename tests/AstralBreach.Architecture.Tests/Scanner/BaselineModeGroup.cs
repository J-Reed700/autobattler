namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>
/// Runs its tests on their own, after every test that runs in parallel, so a test that sets the baseline's update
/// variable cannot reach the scan.
/// </summary>
[CollectionDefinition(nameof(BaselineModeGroup), DisableParallelization = true)]
public sealed class BaselineModeGroup;
