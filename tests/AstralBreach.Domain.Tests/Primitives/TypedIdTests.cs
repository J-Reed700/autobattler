using System.Reflection;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Primitives;

/// <summary>
/// Every strongly typed ID refuses a value that names nothing: a content ID a blank name, an allocated ID a number below
/// the first one handed out. The ID types are found by reflection, so a new one is covered without listing it here.
/// </summary>
public sealed class TypedIdTests
{
    public static TheoryData<string, string> BlankNames()
    {
        var rows = new TheoryData<string, string>();
        foreach (Type idType in IdTypesOf(typeof(string)))
        {
            foreach (string blank in new[] { "", " ", "\t" })
            {
                rows.Add(idType.Name, blank);
            }
        }

        return rows;
    }

    public static TheoryData<string, int> UnallocatedNumbers()
    {
        var rows = new TheoryData<string, int>();
        foreach (Type idType in IdTypesOf(typeof(int)))
        {
            rows.Add(idType.Name, 0);
            rows.Add(idType.Name, -1);
        }

        return rows;
    }

    /// <summary>Guards the reflection: if it stopped finding the ID types, the theories would pass on no rows.</summary>
    [Fact]
    public void TheIdTypesAreFound()
    {
        Assert.Contains(typeof(CardDefId), IdTypesOf(typeof(string)));
        Assert.Contains(typeof(EncounterDefId), IdTypesOf(typeof(string)));
        Assert.Contains(typeof(MapNodeId), IdTypesOf(typeof(int)));
        Assert.Contains(typeof(CardInstanceId), IdTypesOf(typeof(int)));
    }

    [Theory]
    [MemberData(nameof(BlankNames))]
    public void AContentIdRefusesABlankName(string idTypeName, string blank) =>
        AssertRefused(idTypeName, typeof(string), blank);

    [Theory]
    [MemberData(nameof(UnallocatedNumbers))]
    public void AnAllocatedIdRefusesANumberBelowTheFirst(string idTypeName, int number) =>
        AssertRefused(idTypeName, typeof(int), number);

    [Fact]
    public void AContentIdRefusesNull()
    {
        foreach (Type idType in IdTypesOf(typeof(string)))
        {
            AssertRefused(idType.Name, typeof(string), null);
        }
    }

    [Fact]
    public void AnIdKeepsAValueThatNamesSomething()
    {
        Assert.All(IdTypesOf(typeof(string)), static idType => Assert.Equal("card_strike", ValueOf(Create(idType, typeof(string), "card_strike"))));
        Assert.All(IdTypesOf(typeof(int)), static idType => Assert.Equal(1, ValueOf(Create(idType, typeof(int), 1))));
    }

    [Fact]
    public void ADefaultIdThrowsWhenRead()
    {
        foreach (Type idType in IdTypesOf(typeof(string)).Concat(IdTypesOf(typeof(int))))
        {
            object uninitialized = Activator.CreateInstance(idType)!;
            TargetInvocationException thrown = Assert.Throws<TargetInvocationException>(() => ValueOf(uninitialized));
            InvalidOperationException error = Assert.IsType<InvalidOperationException>(thrown.InnerException);
            Assert.Contains(idType.Name, error.Message, StringComparison.Ordinal);
        }
    }

    private static void AssertRefused(string idTypeName, Type valueType, object? value)
    {
        Type idType = IdTypesOf(valueType).Single(type => type.Name == idTypeName);

        TargetInvocationException thrown = Assert.Throws<TargetInvocationException>(() => Create(idType, valueType, value));

        InvalidIdException error = Assert.IsType<InvalidIdException>(thrown.InnerException);
        Assert.Contains(idTypeName, error.Message, StringComparison.Ordinal);
    }

    /// <summary>The ID types: the record structs in Domain.Primitives built from a single <c>value</c>.</summary>
    private static IEnumerable<Type> IdTypesOf(Type valueType) =>
        typeof(CardDefId).Assembly.GetExportedTypes()
            .Where(static type => type.IsValueType && type.Namespace == typeof(CardDefId).Namespace && type.Name.EndsWith("Id", StringComparison.Ordinal))
            .Where(type => type.GetConstructor([valueType]) is { } constructor && constructor.GetParameters()[0].Name == "value");

    private static object Create(Type idType, Type valueType, object? value) =>
        idType.GetConstructor([valueType])!.Invoke([value]);

    private static object? ValueOf(object id) => id.GetType().GetProperty("Value")!.GetValue(id);
}
