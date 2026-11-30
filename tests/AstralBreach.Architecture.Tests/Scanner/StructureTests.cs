using AstralBreach.Architecture.Tests.Scanning;
using AstralBreach.Architecture.Tests.Scanning.Model;
using static AstralBreach.Architecture.Tests.Scanner.ParserTestHelpers;

namespace AstralBreach.Architecture.Tests.Scanner;

public sealed class StructureTests
{
    [Fact]
    public void BracesInCommentsAndStringsDoNotBreakMemberBoundaries()
    {
        var file = Parse(""""
            namespace N;
            public class C
            {
                // } stray brace in a comment {
                private string _s = "} if (x) { ";
                private char _c = '}';
                public void A() { var t = $"{{ {_s} }}"; /* } */ }
                public void B() { var raw = """
                    } { "quoted" }
                    """; }
            }
            """");
        Assert.Equal(["C.A(0)", "C.B(0)"], file.Bodies.Select(b => b.Key));
        Assert.Single(file.TopLevelTypes);
    }

    [Fact]
    public void TypeParameterNamesAndPartialModifierAreRecorded()
    {
        var file = Parse("""
            namespace N;
            public sealed partial class Map<[Attr] in TKey, out TValue> where TKey : notnull { }
            public delegate TResult Func2<T, TResult>(T arg);
            public record Plain(int A);
            """);
        Assert.Equal(
            ["Map{TKey,TValue}", "Func2{T,TResult}", "Plain"],
            file.Types.Select(t => t.BraceName));
        Assert.Equal([true, false, false], file.Types.Select(t => t.IsPartial));
    }

    [Fact]
    public void NestedTypesAreNotTopLevelAndCarryTheirContainerPath()
    {
        var file = Parse("""
            namespace N
            {
                public sealed class Outer<T>
                {
                    private sealed class Inner { public void Run() { } }
                    public enum Kind { A, B }
                    public delegate void Handler(int a, int b);
                    public record struct Pair(int X, int Y);
                }
            }
            """);
        Assert.Equal(["Outer`1"], file.TopLevelTypes.Select(t => t.DisplayName));
        Assert.Equal(
            ["Outer`1", "Outer`1.Inner", "Outer`1.Kind", "Outer`1.Handler", "Outer`1.Pair"],
            file.Types.Select(t => t.Path));
        Assert.All(file.Types, t => Assert.Equal("N", t.Namespace));
        Assert.Equal("Outer`1.Inner.Run(0)", Assert.Single(file.Bodies).Key);
        Assert.Equal(2, file.Parameters("Outer`1.Handler.Invoke(2)").Count);
        Assert.Equal(2, file.Parameters("Outer`1.Pair.ctor(primary)").Count);
    }

    [Fact]
    public void RecordsWithPrimaryConstructorsAndPositionalBases()
    {
        var file = Parse("""
            public abstract record Base(int A);
            public sealed record Derived(int A, string B, IReadOnlyDictionary<string, int> C, int D = 1) : Base(A)
            {
                public int Sum => A + D;
            }
            public record class Plain;
            public class Service(ILogger logger, int retries)
            {
                private Plain record = new();
            }
            """);
        Assert.Equal(["Base", "Derived", "Plain", "Service"], file.TopLevelTypes.Select(t => t.Name));
        Assert.Equal(4, file.Parameters("Derived.ctor(primary)").Count);
        Assert.Equal(2, file.Parameters("Service.ctor(primary)").Count);
        Assert.Equal(1, file.Body("Derived.Sum.get").LineCount);
    }

    [Fact]
    public void ExpressionBodiedMembersAndAccessors()
    {
        var file = Parse("""
            public class C
            {
                private int _x;
                public int Twice(int a) => a * 2;
                public int X => _x;
                public int Y { get => _x; set => _x = value; }
                public int Z
                {
                    get
                    {
                        return _x;
                    }
                    private set { _x = value; }
                }
                public int Auto { get; init; } = 5;
                public int this[int i] => i;
                public event EventHandler? Changed { add { } remove { } }
                public static C operator +(C a, C b) => a;
                public static implicit operator int(C c) => c._x;
                public C() : this(1) { }
                public C(int x) { _x = x; }
                static C() { }
                ~C() { }
                int IComparable.CompareTo(object? o) => 0;
                public T Make<T>() where T : new() => new T();
            }
            """);
        string[] expected =
        [
            "C.Twice(1)", "C.X.get", "C.Y.get", "C.Y.set", "C.Z.get", "C.Z.set", "C.this[](1).get",
            "C.Changed.add", "C.Changed.remove", "C.operator +(2)", "C.operator int(1)", "C.ctor(0)", "C.ctor(1)",
            "C.cctor(0)", "C.~C(0)", "C.IComparable.CompareTo(1)", "C.Make(0)",
        ];
        Assert.Equal(expected, file.Bodies.Select(b => b.Key));
        Assert.Equal(1, file.Body("C.Z.get").LineCount);
        Assert.Equal(1, file.Body("C.Z.set").LineCount);
    }

    [Fact]
    public void TupleReturnTypesAreNotParameterLists()
    {
        var file = Parse("""
            public class C
            {
                public (int A, int B) Pair => (1, 2);
                private (int, int) _field = (0, 0);
                public (int, string) Split(string s, int at) { return (at, s); }
            }
            """);
        Assert.Equal(["C.Pair.get", "C.Split(2)"], file.Bodies.Select(b => b.Key));
    }

    [Fact]
    public void LocalFunctionsAreSeparateBodiesButStillCountTowardEnclosingLength()
    {
        var file = Parse("""
            public class C
            {
                public int M(int a)
                {
                    int total = Helper(a);
                    return total;

                    int Helper(int v)
                    {
                        static int Square(int s) => s * s;
                        return Square(v);
                    }
                }

                public void Calls()
                {
                    Foo(1);
                    var x = new Bar(2) { Value = Baz(3) };
                    Generic<int>(4);
                    await Task.Delay(5);
                    return;
                }
            }
            """);
        Assert.Equal(["C.M(1)/Helper(1)/Square(1)", "C.M(1)/Helper(1)", "C.M(1)", "C.Calls(0)"], file.Bodies.Select(b => b.Key));
        Assert.Equal(8, file.Body("C.M(1)").LineCount);
        Assert.Equal(1, file.Parameters("C.M(1)/Helper(1)").Count);
    }

    [Fact]
    public void SwitchExpressionsAndObjectInitializersDoNotConfuseMembers()
    {
        var file = Parse("""
            public class C
            {
                private static readonly Func<int, string> Map = x => x switch { 1 => "a", _ => "b" };
                private readonly Dictionary<int, int> _d = new() { [1] = 2 };
                public string Name(int k) => k switch
                {
                    0 => "zero",
                    > 0 when k < 10 => "small",
                    _ => "big",
                };
                public void After() { }
            }
            """);
        Assert.Equal(["C.Name(1)", "C.After(0)"], file.Bodies.Select(b => b.Key));
        Assert.Equal(6, file.Body("C.Name(1)").LineCount);
        Assert.Equal(4, file.Body("C.Name(1)").Complexity);
    }

    [Theory]
    [InlineData("void M() { }", 0)]
    [InlineData("void M() { x(); }", 1)]
    [InlineData("void M()\n{\n    a();\n\n    b();\n}", 3)]
    [InlineData("void M() {\n    a();\n    b(); }", 2)]
    [InlineData("int M() =>\n    1 +\n    2;", 2)]
    [InlineData("void M()\n{\n    // only a comment\n}", 0)]
    public void BodyLineCountsArePhysicalLinesInsideTheBraces(string member, int expected) =>
        Assert.Equal(expected, Parse($"class C {{\n{member}\n}}").Body("C.M(0)").LineCount);

    [Fact]
    public void ParameterCountsHandleGenericsDefaultsAttributesAndModifiers()
    {
        var file = Parse("""
            public static class C
            {
                public static void A(this IDictionary<int, (string, int)> d, [NotNull] ref int x, out int y, params int[] rest) { y = 0; }
                public static void B(int a = 1 << 2, string b = "x,y", Func<int, int, int>? f = null) { }
                public static void C2() { }
                public static int this[int i, int j] => 0;
            }
            """);
        Assert.Equal(4, file.Parameters("C.A(4)").Count);
        Assert.Equal(3, file.Parameters("C.B(3)").Count);
        Assert.Equal(0, file.Parameters("C.C2(0)").Count);
        Assert.Equal(2, file.Parameters("C.this[](2)").Count);
    }

    [Fact]
    public void OverloadsGetDeterministicKeysWithoutLineNumbers()
    {
        var file = Parse("""
            public class C
            {
                public void Put(int a) { }
                public void Put(string a) { }
                public void Put(int a, int b) { }
                public void Other() { }
            }
            """);
        Assert.Equal(["C.Put(1:int)", "C.Put(1:string)", "C.Put(2)", "C.Other(0)"], file.Bodies.Select(b => b.Key));
    }

    [Fact]
    public void StaticStateDetection()
    {
        var file = Parse("""
            public class C
            {
                private static int _counter;
                public static string Name = "x", Other;
                private static readonly int Fine = 1;
                private const int AlsoFine = 2;
                private static readonly IReadOnlyList<int> ReadOnlyView = new List<int>();
                private static readonly Dictionary<string, int> Cache = new();
                public static event Action? Changed;
                public static int Auto { get; set; }
                public static int Computed => _counter;
                public static int InitOnly { get; } = 3;
                private int _instance;
                public event Action? InstanceEvent;
            }
            """);
        Assert.Equal(
            [
                ("C._counter", StaticStateKind.MutableField),
                ("C.Name", StaticStateKind.MutableField),
                ("C.Other", StaticStateKind.MutableField),
                ("C.Cache", StaticStateKind.ReadonlyMutableCollection),
                ("C.Changed", StaticStateKind.Event),
                ("C.Auto", StaticStateKind.MutableAutoProperty),
            ],
            file.StaticState.Select(s => (s.Key, s.Kind)));
    }

    [Fact]
    public void StaticReadonlyImmutableLookupTablesAreNotState()
    {
        var file = Parse("""
            public class C
            {
                private static readonly FrozenSet<string> Keywords = new[] { "if" }.ToFrozenSet();
                private static readonly FrozenDictionary<string, int> Map = new Dictionary<string, int>().ToFrozenDictionary();
                private static readonly ImmutableArray<int> Values = [1, 2];
                private static readonly ImmutableDictionary<int, int> Lookup = ImmutableDictionary<int, int>.Empty;
                private static readonly IReadOnlySet<string> View = new HashSet<string>();
                private static readonly IReadOnlyDictionary<int, List<int>> Nested = new Dictionary<int, List<int>>();
                private static readonly ImmutableArray<(string A, int B)> Pairs = [("a", 1)];
                private static readonly System.Collections.Immutable.ImmutableArray<int[]> Jagged = [];
                private static readonly HashSet<string> Mutable = [];
            }
            """);
        Assert.Equal(["C.Mutable"], file.StaticState.Select(s => s.Key));
    }

    [Fact]
    public void StaticReadonlyArraysAreState()
    {
        var file = Parse("""
            public class C
            {
                private static readonly string[] Table = ["a"];
                public static readonly (string A, int B)[] Pairs = [("a", 1)];
                internal static readonly List<int>[] Buckets = [];
                private static readonly int[,] Grid = new int[2, 2];
                private static readonly int[][] Jagged = [];
                private static readonly string[]? Maybe = null;
                private static readonly System.String[] Qualified = [], Second = [];
                private readonly int[] _instance = [];
                private const string NotArray = "[]";
            }
            """);
        Assert.Equal(
            ["C.Table", "C.Pairs", "C.Buckets", "C.Grid", "C.Jagged", "C.Maybe", "C.Qualified", "C.Second"],
            file.StaticState.Select(s => s.Key));
        Assert.All(file.StaticState, s => Assert.Equal(StaticStateKind.ReadonlyMutableCollection, s.Kind));
    }

    [Fact]
    public void UsingDirectivesAndQualifiedReferences()
    {
        var file = Parse("""
            global using AstralBreach.Domain.Run;
            using static System.Math;
            using Agg = AstralBreach.Domain.Battle.BattleAggregate;
            using global::Godot;
            namespace AstralBreach.Client.Scenes;
            public class V
            {
                private global::AstralBreach.Infrastructure.Catalogs.JsonContentCatalog? _c;
                public void M() { var x = AstralBreach.Domain.Deck.DeckAggregate.Create(); var y = this.Value.Length; }
            }
            """);
        Assert.Equal(
            [
                new UsingDirective("AstralBreach.Domain.Run", null, true, false, 1),
                new UsingDirective("System.Math", null, false, true, 2),
                new UsingDirective("AstralBreach.Domain.Battle.BattleAggregate", "Agg", false, false, 3),
                new UsingDirective("Godot", null, false, false, 4),
            ],
            file.Usings);
        Assert.Equal(["AstralBreach.Client.Scenes"], file.Namespaces);
        string[] references = [.. file.QualifiedReferences.Select(r => r.Name)];
        Assert.Contains("AstralBreach.Infrastructure.Catalogs.JsonContentCatalog", references);
        Assert.Contains("AstralBreach.Domain.Deck.DeckAggregate.Create", references);
        Assert.DoesNotContain(references, r => r.StartsWith("Value", StringComparison.Ordinal));
    }

    [Fact]
    public void AttributesPreprocessorAndGenericsAreSkipped()
    {
        var file = Parse("""
            #nullable enable
            namespace N;
            [Serializable]
            public partial class C<TKey, TValue> where TKey : notnull
            {
                #region Fields
                [Export] private int _a;
                #endregion
                [Obsolete("use { other }")]
                [return: NotNull]
                public Dictionary<TKey, List<TValue>> Build<TOut>(Func<TKey, TOut> f) where TOut : class { return new(); }
            #if DEBUG
                public void DebugOnly() { }
            #endif
            }
            """);
        Assert.Equal("C`2", Assert.Single(file.TopLevelTypes).DisplayName);
        Assert.Equal(["C`2.Build(1)", "C`2.DebugOnly(0)"], file.Bodies.Select(b => b.Key));
    }

    [Fact]
    public void UnbalancedBracesFailLoudly()
    {
        Assert.Throws<ScanException>(() => Parse("class C { void M() { }"));
    }

    [Fact]
    public void FileLineCountIgnoresTrailingNewline()
    {
        Assert.Equal(2, Parse("class C\n{ }\n").LineCount);
        Assert.Equal(2, Parse("class C\n{ }").LineCount);
    }
}
