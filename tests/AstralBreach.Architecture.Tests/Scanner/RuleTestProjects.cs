using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>The projects behind the paths that <see cref="RuleTests"/> invents, so every synthetic file has an owner.</summary>
internal static class RuleTestProjects
{
    public static IReadOnlyList<ProjectRoot> All { get; } =
    [
        new("src/AstralBreach.Domain/", "AstralBreach.Domain"),
        new("src/AstralBreach.Application/", "AstralBreach.Application"),
        new("src/AstralBreach.Client/", "AstralBreach.Client"),
        new("src/AstralBreach.Art/", "AstralBreach.Art"),
        new("src/AstralBreach.Infrastructure/", "AstralBreach.Infrastructure"),
        new("tests/AstralBreach.Domain.Tests/", "AstralBreach.Domain.Tests"),
        new("src/X/", "X"),
    ];
}
