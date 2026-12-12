using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Tests.Support;

namespace AstralBreach.Gate.Tests.Fingerprints;

public sealed class GateSourceTests
{
    private static MemorySnapshot Gate(string program, string script) => MemorySnapshot.Of(
        (GateProjects.Gate, "<Project />"),
        ("tools/AstralBreach.Gate/Program.cs", program),
        (GateSource.EntryScript, script),
        ("src/Domain/Unit.cs", "class Unit {}"));

    [Fact]
    public void AnEditToTheGateOrItsScriptChangesTheHash()
    {
        Fingerprint original = GateSource.Hash(Gate("main", "run"));

        Assert.NotEqual(original, GateSource.Hash(Gate("main edited", "run")));
        Assert.NotEqual(original, GateSource.Hash(Gate("main", "run edited")));
    }

    [Fact]
    public void AnEditElsewhereDoesNot()
    {
        MemorySnapshot edited = MemorySnapshot.Of(
            (GateProjects.Gate, "<Project />"),
            ("tools/AstralBreach.Gate/Program.cs", "main"),
            (GateSource.EntryScript, "run"),
            ("src/Domain/Unit.cs", "class Unit { int hp; }"));

        Assert.Equal(GateSource.Hash(Gate("main", "run")), GateSource.Hash(edited));
    }
}
