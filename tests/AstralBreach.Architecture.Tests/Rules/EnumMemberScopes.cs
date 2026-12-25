using System.Collections.Frozen;
using AstralBreach.Architecture.Tests.Scanning;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// Splits a file's token stream into per-member scopes so enum-typed parameters and locals in one method
/// cannot taint unrelated variables with the same name in another method.
/// </summary>
internal static class EnumMemberScopes
{
    private static readonly FrozenSet<string> ContainerKeywords =
        new[] { "class", "struct", "record", "interface", "namespace" }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>
    /// Yields each member token slice <c>(Start, End)</c> with the enum-typed identifiers and
    /// <c>KeyValuePair&lt;Enum, ...&gt;</c> variables visible inside that member (type fields shadowed by local/param declarations).
    /// </summary>
    public static IEnumerable<(int Start, int End, FrozenSet<string> EnumIds, FrozenSet<string> EnumPairs)> Enumerate(
        TokenStream tokens, FrozenSet<string> enumNames)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        var result = new List<(int, int, FrozenSet<string>, FrozenSet<string>)>();
        var empty = FrozenSet<string>.Empty;
        CollectContainerScopes(tokens, -1, tokens.Count, enumNames, empty, empty, result);
        return result;
    }

    private static void CollectContainerScopes(
        TokenStream tokens,
        int bodyOpen,
        int bodyClose,
        FrozenSet<string> enumNames,
        FrozenSet<string> inheritedEnumIds,
        FrozenSet<string> inheritedEnumPairs,
        List<(int Start, int End, FrozenSet<string> EnumIds, FrozenSet<string> EnumPairs)> result)
    {
        List<(int Start, int End)> slices = SliceDirectMembers(tokens, bodyOpen + 1, bodyClose);
        (FrozenSet<string> typeEnumIds, FrozenSet<string> typeEnumPairs) =
            MergeFieldIds(tokens, slices, enumNames, inheritedEnumIds, inheritedEnumPairs);

        foreach ((int start, int end) in slices)
        {
            if (TryFindNestedContainerBody(tokens, start, end, out int nestedOpen, out int nestedClose))
            {
                CollectContainerScopes(tokens, nestedOpen, nestedClose, enumNames, typeEnumIds, typeEnumPairs, result);
                continue;
            }

            (FrozenSet<string> memberIds, FrozenSet<string> memberPairs) =
                MergeMemberIds(tokens, start, end, enumNames, typeEnumIds, typeEnumPairs);
            result.Add((start, end, memberIds, memberPairs));
        }
    }

    private static (FrozenSet<string> EnumIds, FrozenSet<string> EnumPairs) MergeFieldIds(
        TokenStream tokens,
        List<(int Start, int End)> slices,
        FrozenSet<string> enumNames,
        FrozenSet<string> inheritedEnumIds,
        FrozenSet<string> inheritedEnumPairs)
    {
        var enumIds = new HashSet<string>(inheritedEnumIds, StringComparer.Ordinal);
        var nonEnumIds = new HashSet<string>(StringComparer.Ordinal);
        var enumPairs = new HashSet<string>(inheritedEnumPairs, StringComparer.Ordinal);
        foreach ((int start, int end) in slices)
        {
            if (TryFindNestedContainerBody(tokens, start, end, out _, out _) || IsExecutableMember(tokens, start, end))
            {
                continue;
            }

            EnumTypeIndex.CollectIdentifiersByKind(tokens, start, end, enumNames, enumIds, nonEnumIds);
            enumPairs.UnionWith(EnumTypeIndex.CollectEnumKeyValuePairs(tokens, start, end, enumNames));
        }

        enumIds.ExceptWith(nonEnumIds);
        return (enumIds.ToFrozenSet(StringComparer.Ordinal), enumPairs.ToFrozenSet(StringComparer.Ordinal));
    }

    private static (FrozenSet<string> EnumIds, FrozenSet<string> EnumPairs) MergeMemberIds(
        TokenStream tokens,
        int start,
        int end,
        FrozenSet<string> enumNames,
        FrozenSet<string> typeEnumIds,
        FrozenSet<string> typeEnumPairs)
    {
        var localEnum = new HashSet<string>(StringComparer.Ordinal);
        var localNonEnum = new HashSet<string>(StringComparer.Ordinal);
        EnumTypeIndex.CollectIdentifiersByKind(tokens, start, end, enumNames, localEnum, localNonEnum);
        EnumTypeIndex.CollectEnumGetValuesLambdas(tokens, start, end, enumNames, localEnum);

        var effectiveIds = new HashSet<string>(typeEnumIds, StringComparer.Ordinal);
        effectiveIds.ExceptWith(localNonEnum);
        effectiveIds.UnionWith(localEnum);

        var effectivePairs = new HashSet<string>(typeEnumPairs, StringComparer.Ordinal);
        effectivePairs.UnionWith(EnumTypeIndex.CollectEnumKeyValuePairs(tokens, start, end, enumNames));
        return (effectiveIds.ToFrozenSet(StringComparer.Ordinal), effectivePairs.ToFrozenSet(StringComparer.Ordinal));
    }

    private static List<(int Start, int End)> SliceDirectMembers(TokenStream tokens, int start, int limit)
    {
        var slices = new List<(int Start, int End)>();
        int sliceStart = start;
        for (int i = start; i < limit; i++)
        {
            Token token = tokens[i];
            if (token.Is("(") || token.Is("["))
            {
                i = tokens.Match(i);
            }
            else if (token.Is("{"))
            {
                int close = tokens.Match(i);
                slices.Add((sliceStart, close + 1));
                sliceStart = close + 1;
                i = close;
            }
            else if (token.Is(";"))
            {
                slices.Add((sliceStart, i + 1));
                sliceStart = i + 1;
            }
        }

        if (sliceStart < limit)
        {
            slices.Add((sliceStart, limit));
        }

        return slices;
    }

    private static bool TryFindNestedContainerBody(TokenStream tokens, int start, int end, out int openBrace, out int closeBrace)
    {
        openBrace = -1;
        closeBrace = -1;
        bool sawContainer = false;
        for (int i = start; i < end; i++)
        {
            Token token = tokens[i];
            if (token.Is("(") || token.Is("["))
            {
                i = tokens.Match(i);
            }
            else if (token.IsIdentifier && ContainerKeywords.Contains(token.Text))
            {
                sawContainer = true;
            }
            else if (token.Is("{"))
            {
                if (!sawContainer)
                {
                    return false;
                }

                openBrace = i;
                closeBrace = tokens.Match(i);
                return true;
            }
        }

        return false;
    }

    private static bool IsExecutableMember(TokenStream tokens, int start, int end)
    {
        for (int i = start; i < end; i++)
        {
            if (tokens[i].Is("="))
            {
                return false;
            }

            if (tokens[i].Is("(") || tokens[i].Is("{") || tokens[i].Is("=>"))
            {
                return true;
            }
        }

        return false;
    }
}
