using AstralBreach.Architecture.Tests.Scanning.Model;
using static AstralBreach.Architecture.Tests.Scanner.ParserTestHelpers;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>Static mutable state rules for get-only mutable properties, C# 14 field backing and expanded collections.</summary>
public sealed class StaticMutableStateRuleTests
{
    [Fact]
    public void StaticGetOnlyMutableCollectionAutoPropertiesAreState()
    {
        var file = Parse("""
            public class C
            {
                public static List<int> Items { get; } = [];
                internal static Dictionary<string, int> Cache { get; } = new();
                private static int[] Table { get; } = [1, 2];
                private static string[]? Maybe { get; } = null;
                public static IReadOnlyList<int> Safe { get; } = [];
                public static ImmutableArray<int> ImmutableSafe { get; } = [];
                public static List<int> Computed => [];
                public List<int> InstanceItems { get; } = [];
            }
            """);
        Assert.Equal(["C.Items", "C.Cache", "C.Table", "C.Maybe"], file.StaticState.Select(s => s.Key));
        Assert.All(file.StaticState, s => Assert.Equal(StaticStateKind.ReadonlyMutableCollection, s.Kind));
    }

    [Fact]
    public void StaticFieldBackedPropertiesAreStateAndEscapedOrMemberAccessAreNot()
    {
        var file = Parse("""
            public class C
            {
                private static string _other = "";
                public static int Counter
                {
                    get => field;
                    set => field = value;
                }
                public static List<int> Lazy => field ??= [];
                public static string AutoLazy { get => field ??= "x"; }
                public static string SafeEscaped
                {
                    get
                    {
                        int @field = 1;
                        return @field.ToString();
                    }
                }
                public static int SafeMemberAccess
                {
                    get { return Holder.field; }
                }
            }
            """);
        Assert.Equal(["C._other", "C.Counter", "C.Lazy", "C.AutoLazy"], file.StaticState.Select(s => s.Key));
        Assert.Equal(
            [
                StaticStateKind.MutableField,
                StaticStateKind.MutableAutoProperty,
                StaticStateKind.MutableAutoProperty,
                StaticStateKind.MutableAutoProperty,
            ],
            file.StaticState.Select(s => s.Kind));
    }

    [Fact]
    public void ExpandedMutableCollectionTypesAreDetectedInFieldsAndProperties()
    {
        var file = Parse("""
            public class C
            {
                private static readonly OrderedDictionary LegacyOrder = new();
                private static readonly OrderedDictionary<string, int> GenericOrder = new();
                private static readonly BitArray Flags = new(8);
                private static readonly BlockingCollection<int> Pipe = new();
                private static readonly IList<string> ListInterface = new List<string>();
                private static readonly IDictionary LegacyDict = new Hashtable();
                private static readonly ISet<int> SetInterface = new HashSet<int>();
                private static readonly ICollection<int> CollInterface = new List<int>();
                public static SortedList LegacySorted { get; } = new();
                private static readonly IReadOnlyCollection<int> ReadOnlyOk = [];
            }
            """);
        Assert.Equal(
            [
                "C.LegacyOrder",
                "C.GenericOrder",
                "C.Flags",
                "C.Pipe",
                "C.ListInterface",
                "C.LegacyDict",
                "C.SetInterface",
                "C.CollInterface",
                "C.LegacySorted",
            ],
            file.StaticState.Select(s => s.Key));
        Assert.All(file.StaticState, s => Assert.Equal(StaticStateKind.ReadonlyMutableCollection, s.Kind));
    }
}
