using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

public sealed class FailLoudlyRuleTests
{
    [Fact]
    public void EmptyCatchBlockCatchesBareFilteredAndCommentOnlyCatches()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/X/A.cs", """
                namespace X;
                public class A
                {
                    void M()
                    {
                        try { Work(); } catch { }
                        try { Work(); } catch (Exception) { /* ignored */ }
                        try { Work(); } catch (Exception ex) when (ex.Message.Length > 0) { // comment only
                        }
                        try { Work(); } catch (Exception ex) { Log(ex); }
                    }
                    string S = "catch { }";
                }
                """),
        ], RuleTestProjects.All);

        Assert.Equal(
            [
                "EmptyCatchBlock | src/X/A.cs | catch 1",
                "EmptyCatchBlock | src/X/A.cs | catch 2",
                "EmptyCatchBlock | src/X/A.cs | catch 3",
            ],
            ViolationKeys.Of(FailLoudlyRules.EmptyCatchBlock(tree)));
    }

    [Fact]
    public void RequiredInitCountCapsNonDtoTypesAndExemptsPersistenceDtos()
    {
        string EightRequiredInit() => string.Join('\n', Enumerable.Range(1, 8).Select(i => $"    public required int P{i} {{ get; init; }}"));
        string SevenRequiredInit() => string.Join('\n', Enumerable.Range(1, 7).Select(i => $"    public required int P{i} {{ get; init; }}"));

        var tree = SourceTree.FromSources(
        [
            ("src/X/TooMany.cs", $"namespace X;\npublic sealed record TooMany\n{{\n{EightRequiredInit()}\n}}"),
            ("src/X/AtLimit.cs", $"namespace X;\npublic sealed record AtLimit\n{{\n{SevenRequiredInit()}\n}}"),
            ("src/X/AfterSemicolonRecord.cs", $"namespace X;\npublic sealed record Marker(int Id);\npublic sealed class Next\n{{\n{EightRequiredInit()}\n}}"),
            ("src/AstralBreach.Infrastructure/Persistence/RunDto.cs", $"namespace AstralBreach.Infrastructure.Persistence;\npublic sealed record RunDto\n{{\n{EightRequiredInit()}\n}}"),
            ("src/AstralBreach.Infrastructure/Catalogs/JsonContentCatalog.cs", $"namespace AstralBreach.Infrastructure.Catalogs;\npublic sealed record JsonContentCatalog\n{{\n{EightRequiredInit()}\n}}"),
            ("src/X/FieldsOnly.cs", $"namespace X;\npublic sealed class FieldsOnly\n{{\n{string.Join('\n', Enumerable.Range(1, 8).Select(i => $"    public required int F{i};"))}\n}}"),
            ("src/X/RecordStruct.cs", $"namespace X;\npublic readonly record struct RecordStruct\n{{\n{EightRequiredInit()}\n}}"),
        ], RuleTestProjects.All);

        Assert.Equal(
            [
                "RequiredInitCount | src/X/AfterSemicolonRecord.cs | Next",
                "RequiredInitCount | src/X/RecordStruct.cs | RecordStruct",
                "RequiredInitCount | src/X/TooMany.cs | TooMany",
            ],
            ViolationKeys.Of(FailLoudlyRules.RequiredInitCount(tree)));
    }

    [Fact]
    public void EnumIntegerCastFlagsNumericCastsAndAllowsUlongAndNonEnums()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/X/Mood.cs", "namespace X;\npublic enum Mood { Calm, Angry }"),
            ("src/X/Holder.cs", "namespace X;\npublic sealed record Holder(Mood CurrentMood, int Count);"),
            ("src/X/Bad.cs", """
                namespace X;
                public class Bad
                {
                    int Direct() => (int)Mood.Calm;
                    float ViaParam(Mood m) => (float)m;
                    uint ViaProp(Holder h) => (uint)h.CurrentMood;
                    long ViaReturn(Mood m) { return (long)m; }
                    int ViaPair(KeyValuePair<Mood, string> entry) => (int)entry.Key;
                    int ViaGetValues() => Enum.GetValues<Mood>().Sum(s => (int)s);
                    double ViaDouble(Mood m) => (double)m;
                    byte ViaByte(Mood m) => (byte)m;
                    int UnrelatedParam(int m) => (int)m;
                    int UnrelatedLocal() { int s = 1; return (int)s; }
                    ulong AllowedHash(Mood m) => (ulong)m;
                    int AllowedInt(Holder h) => (int)h.Count;
                    void AllowedSignature(int x) { }
                }
                """),
        ], RuleTestProjects.All);

        Assert.Equal(
            [
                "EnumIntegerCast | src/X/Bad.cs | cast 1",
                "EnumIntegerCast | src/X/Bad.cs | cast 2",
                "EnumIntegerCast | src/X/Bad.cs | cast 3",
                "EnumIntegerCast | src/X/Bad.cs | cast 4",
                "EnumIntegerCast | src/X/Bad.cs | cast 5",
                "EnumIntegerCast | src/X/Bad.cs | cast 6",
                "EnumIntegerCast | src/X/Bad.cs | cast 7",
                "EnumIntegerCast | src/X/Bad.cs | cast 8",
            ],
            ViolationKeys.Of(FailLoudlyRules.EnumIntegerCast(tree)));
    }

    [Fact]
    public void EnumIntegerCastCatchesChainedMemberAccessEvenWhenLeafNameCollidesWithString()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/X/CardRarity.cs", "namespace X;\npublic enum CardRarity { Common, Rare }"),
            ("src/X/Badges.cs", "namespace X;\npublic sealed record Badges(string? Rarity);"),
            ("src/X/ProfileInfo.cs", "namespace X;\npublic sealed record ProfileInfo(CardRarity Rarity);"),
            ("src/X/CardInfo.cs", "namespace X;\npublic sealed record CardInfo(ProfileInfo Profile);"),
            ("src/X/CardBox.cs", "namespace X;\npublic sealed class CardBox { public ProfileInfo Profile { get; init; } = new(CardRarity.Common); }"),
            ("src/X/Caller.cs", """
                namespace X;
                public class Caller
                {
                    int FromRecord(IEnumerable<CardInfo> cards) => cards.OrderByDescending(c => (int)c.Profile.Rarity).Count();
                    int FromClass(CardBox box) => (int)box.Profile.Rarity;
                    int AllowedString(Badges b) => (int)b.Rarity;
                }
                """),
        ], RuleTestProjects.All);

        Assert.Equal(
            [
                "EnumIntegerCast | src/X/Caller.cs | cast 1",
                "EnumIntegerCast | src/X/Caller.cs | cast 2",
            ],
            ViolationKeys.Of(FailLoudlyRules.EnumIntegerCast(tree)));
    }
}
