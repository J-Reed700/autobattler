using AstralBreach.Architecture.Tests.Scanning;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanner;

internal static class ParserTestHelpers
{
    public static ParsedSourceFile Parse(string source, string path = "src/Test/Sample.cs") => CSharpFileParser.Parse(path, source);

    public static CodeBody Body(this ParsedSourceFile file, string key)
    {
        List<CodeBody> matches = [.. file.Bodies.Where(b => b.Key == key)];
        Assert.True(matches.Count == 1, $"expected one body '{key}', found: {string.Join(", ", file.Bodies.Select(b => b.Key))}");
        return matches[0];
    }

    public static ParameterList Parameters(this ParsedSourceFile file, string key)
    {
        List<ParameterList> matches = [.. file.ParameterLists.Where(p => p.Key == key)];
        Assert.True(matches.Count == 1, $"expected one parameter list '{key}', found: {string.Join(", ", file.ParameterLists.Select(p => p.Key))}");
        return matches[0];
    }

    /// <summary>Complexity of a single method <c>M</c> whose body is <paramref name="body"/>.</summary>
    public static int ComplexityOf(string body) => Parse($"class C {{ void M() {{ {body} }} }}").Body("C.M(0)").Complexity;
}
