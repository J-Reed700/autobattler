using System.Collections.Frozen;
using System.Reflection;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// Enforces "saves are versioned DTOs": everything the save envelopes serialize is an Infrastructure persistence
/// DTO, a published primitive (IDs, enums) or a BCL value, so no Domain refactor can reach the file format.
/// The walk follows every public property and the type arguments of nullables, arrays and collections.
/// </summary>
public sealed class SaveFormatTypeGraphTests
{
    private const string PersistenceNamespace = "AstralBreach.Infrastructure.Persistence";

    private static readonly string PrimitivesNamespace = typeof(UnitId).Namespace!;

    private static readonly FrozenSet<Type> BclValues = new[]
    {
        typeof(string), typeof(decimal), typeof(DateTime), typeof(DateTimeOffset), typeof(TimeSpan), typeof(Guid)
    }.ToFrozenSet();

    private static readonly FrozenSet<Type> BclSequences = new[]
    {
        typeof(IEnumerable<>), typeof(IReadOnlyCollection<>), typeof(IReadOnlyList<>), typeof(ICollection<>),
        typeof(IList<>), typeof(List<>)
    }.ToFrozenSet();

    private static readonly FrozenSet<Type> BclDictionaries = new[]
    {
        typeof(IReadOnlyDictionary<,>), typeof(IDictionary<,>), typeof(Dictionary<,>)
    }.ToFrozenSet();

    public static TheoryData<string> Envelopes() => new(["RunSaveEnvelope", "MetaSaveEnvelope"]);

    [Theory]
    [MemberData(nameof(Envelopes))]
    public void SaveEnvelopeHoldsOnlyPersistenceDtosPrimitivesAndBclTypes(string envelopeName)
    {
        // The envelopes are internal to Infrastructure, so they are found by name; a rename fails here loudly.
        Type envelope = typeof(JsonRunRepository).Assembly.GetType($"{PersistenceNamespace}.{envelopeName}", throwOnError: true)!;

        Assert.Empty(Violations(envelope));
    }

    [Fact]
    public void WalkReportsDomainTypesInsideCollectionsDictionariesAndNullablesByPropertyPath()
    {
        Assert.Equal(
            [
                $"{nameof(SampleWithDomainTypes)}.{nameof(SampleWithDomainTypes.Cards)}[]: {typeof(RunCardEntry).FullName}",
                $"{nameof(SampleWithDomainTypes)}.{nameof(SampleWithDomainTypes.Profiles)}{{value}}: {typeof(MetaProfile).FullName}",
                $"{nameof(SampleWithDomainTypes)}.{nameof(SampleWithDomainTypes.Reward)}: {typeof(BattleRewardState).FullName}"
            ],
            Violations(typeof(SampleWithDomainTypes)));
    }

    private static List<string> Violations(Type root)
    {
        var violations = new List<string>();
        WalkProperties(root, root.Name, [root], violations);
        return violations;
    }

    private static void WalkProperties(Type owner, string path, HashSet<Type> visited, List<string> violations)
    {
        foreach (PropertyInfo property in owner.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            Check(property.PropertyType, $"{path}.{property.Name}", visited, violations);
        }
    }

    private static void Check(Type type, string path, HashSet<Type> visited, List<string> violations)
    {
        Type? nullableOf = Nullable.GetUnderlyingType(type);
        if (nullableOf is not null)
        {
            Check(nullableOf, path, visited, violations);
        }
        else if (type.IsArray)
        {
            Check(type.GetElementType()!, path + "[]", visited, violations);
        }
        else if (type.IsGenericType && BclSequences.Contains(type.GetGenericTypeDefinition()))
        {
            Check(type.GetGenericArguments()[0], path + "[]", visited, violations);
        }
        else if (type.IsGenericType && BclDictionaries.Contains(type.GetGenericTypeDefinition()))
        {
            Check(type.GetGenericArguments()[0], path + "{key}", visited, violations);
            Check(type.GetGenericArguments()[1], path + "{value}", visited, violations);
        }
        else if (IsPersistenceType(type))
        {
            if (visited.Add(type))
            {
                WalkProperties(type, path, visited, violations);
            }
        }
        else if (!type.IsPrimitive && !BclValues.Contains(type) && type.Namespace != PrimitivesNamespace)
        {
            violations.Add($"{path}: {type.FullName}");
        }
    }

    private static bool IsPersistenceType(Type type) =>
        type.Namespace is { } ns &&
        (ns == PersistenceNamespace || ns.StartsWith(PersistenceNamespace + ".", StringComparison.Ordinal));

    /// <summary>Stands in for a DTO that leaks Domain records, so the walk itself is tested.</summary>
    private sealed class SampleWithDomainTypes
    {
        public required IReadOnlyList<RunCardEntry> Cards { get; init; }
        public required IReadOnlyDictionary<string, MetaProfile> Profiles { get; init; }
        public BattleRewardState? Reward { get; init; }
        public required IReadOnlyList<CardDefId> AllowedIds { get; init; }
    }
}
