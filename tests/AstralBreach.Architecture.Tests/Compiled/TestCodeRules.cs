namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>
/// What marks test code in a built assembly: a reference to the test-support library or to an xunit assembly, or a
/// type of the test-support namespace compiled into it, as a source file taken from <c>tests/</c> would be.
/// </summary>
internal static class TestCodeRules
{
    /// <summary>The test-support library's assembly name, which is also its namespace.</summary>
    public const string TestSupport = "AstralBreach.TestSupport";

    // xunit ships as xunit.core, xunit.assert, xunit.abstractions and so on (xunit.v3.* in version 3).
    private const string Xunit = "xunit";

    /// <summary>Whether <paramref name="name"/> is the test-support library or an xunit assembly.</summary>
    public static bool IsTestAssembly(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return string.Equals(name, TestSupport, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, Xunit, StringComparison.OrdinalIgnoreCase)
            || name.StartsWith(Xunit + ".", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Each test assembly <paramref name="assembly"/> references, and each test-support type it defines.</summary>
    public static IEnumerable<string> TestCode(CompiledAssembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        return assembly.ReferencedAssemblies.Where(IsTestAssembly).Select(name => $"references {name}")
            .Concat(assembly.DefinedTypes.Where(type => type.IsIn(TestSupport)).Select(type => $"defines {type.FullName}"));
    }
}
