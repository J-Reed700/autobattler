using System.Collections.Frozen;
using System.Globalization;
using AstralBreach.Architecture.Tests.Scanning;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>Source rules that catch silent failure patterns and <c>required init</c> bypasses of the parameter cap.</summary>
internal static class FailLoudlyRules
{
    private const string PersistenceRoot = "src/AstralBreach.Infrastructure/Persistence/";
    private const string JsonContentCatalogPath = "src/AstralBreach.Infrastructure/Catalogs/JsonContentCatalog.cs";

    private static readonly FrozenSet<string> NumericCastTypes =
        new[]
        {
            "int", "float", "uint", "long", "double", "short", "ushort", "byte", "sbyte", "decimal",
            "Int32", "Single", "UInt32", "Int64", "Double", "Int16", "UInt16", "Byte", "SByte", "Decimal",
        }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> CastPrecedingKeywords =
        new[] { "return", "throw", "case", "await", "in", "else", "do", "new" }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Forbids empty <c>catch</c> blocks across all scanned files (comments alone do not count as handling).</summary>
    public static IEnumerable<Violation> EmptyCatchBlock(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        foreach (ParsedSourceFile file in tree.Files)
        {
            TokenStream tokens = file.Tokens;
            int count = 0;
            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i].IsKeyword("catch") && IsEmptyCatch(tokens, i))
                {
                    count++;
                    yield return new Violation(
                        RuleNames.EmptyCatchBlock,
                        file.RelativePath,
                        Format($"catch {count}"),
                        "empty catch block swallows exceptions; handle, rethrow or remove it",
                        tokens[i].Line);
                }
            }
        }
    }

    /// <summary>
    /// Caps <c>required init</c> properties at <see cref="ArchitectureLimits.MaxParameters"/> per type outside
    /// persistence DTOs (<c>Infrastructure/Persistence/*Dto.cs</c>) and <c>JsonContentCatalog.cs</c>.
    /// </summary>
    public static IEnumerable<Violation> RequiredInitCount(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        foreach (ParsedSourceFile file in tree.Files)
        {
            if (IsExemptRequiredInitFile(file.RelativePath))
            {
                continue;
            }

            foreach ((string typeName, int count, int firstLine) in CountRequiredInitProperties(file.Tokens))
            {
                if (count > ArchitectureLimits.MaxParameters)
                {
                    yield return new Violation(
                        RuleNames.RequiredInitCount,
                        file.RelativePath,
                        typeName,
                        Format($"{count} required init properties (max {ArchitectureLimits.MaxParameters})"),
                        firstLine,
                        count);
                }
            }
        }
    }

    /// <summary>
    /// Forbids numeric casts (<c>int</c>, <c>uint</c>, <c>long</c>, <c>float</c>, <c>double</c>, <c>short</c>, <c>ushort</c>,
    /// <c>byte</c>, <c>sbyte</c>, <c>decimal</c>, and their BCL aliases) on enum values. <c>(ulong)</c> is left out so
    /// deterministic state hashing (<c>StateHasher</c>) can mix enum bits into FNV-1a.
    /// </summary>
    public static IEnumerable<Violation> EnumIntegerCast(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        EnumTypeIndex index = EnumTypeIndex.Build(tree);
        foreach (ParsedSourceFile file in tree.Files)
        {
            TokenStream tokens = file.Tokens;
            int count = 0;
            foreach ((int start, int end, FrozenSet<string> typedIds, FrozenSet<string> enumPairs) in EnumMemberScopes.Enumerate(tokens, index.EnumNames))
            {
                for (int i = start; i < end - 3; i++)
                {
                    if (IsEnumNumericCast(tokens, i, index, typedIds, enumPairs, out string castExpr))
                    {
                        count++;
                        yield return new Violation(
                            RuleNames.EnumIntegerCast,
                            file.RelativePath,
                            Format($"cast {count}"),
                            $"casts enum value '{castExpr}' to '{tokens[i + 1].Text}'; use an exhaustive switch or owner query",
                            tokens[i].Line);
                    }
                }
            }
        }
    }

    private static bool IsEmptyCatch(TokenStream tokens, int catchIndex)
    {
        int j = catchIndex + 1;
        if (tokens[j].Is("("))
        {
            j = tokens.Match(j) + 1;
        }

        if (tokens[j].IsKeyword("when"))
        {
            j++;
            if (tokens[j].Is("("))
            {
                j = tokens.Match(j) + 1;
            }
        }

        return tokens[j].Is("{") && tokens.Match(j) == j + 1;
    }

    private static bool IsExemptRequiredInitFile(string relativePath) =>
        string.Equals(relativePath, JsonContentCatalogPath, StringComparison.Ordinal)
        || (relativePath.StartsWith(PersistenceRoot, StringComparison.Ordinal)
            && relativePath.EndsWith("Dto.cs", StringComparison.Ordinal));

    private static IEnumerable<(string TypeName, int Count, int FirstLine)> CountRequiredInitProperties(TokenStream tokens)
    {
        var scopes = new Stack<TypeInitScope>();
        string? pendingType = null;
        int braceDepth = 0;

        for (int i = 0; i < tokens.Count; i++)
        {
            Token token = tokens[i];
            if (TryReadTypeHeader(tokens, i, out string typeName))
            {
                pendingType = typeName;
            }
            else if (token.Is(";") && IsAtScopeDepth(scopes, braceDepth))
            {
                pendingType = null;
            }

            if (token.Is("{"))
            {
                braceDepth++;
                PushPendingScope(scopes, ref pendingType, braceDepth);
            }
            else if (token.Is("}"))
            {
                if (TryPopClosingScope(scopes, braceDepth, out TypeInitScope? closed))
                {
                    yield return (closed.TypeName, closed.Count, closed.FirstLine);
                }

                braceDepth--;
            }
            else if (IsRequiredInitAtScope(tokens, i, scopes, braceDepth))
            {
                scopes.Peek().Record(token.Line);
            }
        }
    }

    private static bool IsRequiredInitAtScope(TokenStream tokens, int index, Stack<TypeInitScope> scopes, int braceDepth) =>
        tokens[index].IsKeyword("required")
        && scopes.Count > 0
        && scopes.Peek().BraceDepth == braceDepth
        && HasInitAccessor(tokens, index);

    private static bool IsAtScopeDepth(Stack<TypeInitScope> scopes, int braceDepth) =>
        scopes.Count == 0 || scopes.Peek().BraceDepth == braceDepth;

    private static void PushPendingScope(Stack<TypeInitScope> scopes, ref string? pendingType, int braceDepth)
    {
        if (pendingType is not null)
        {
            scopes.Push(new TypeInitScope(pendingType, braceDepth));
            pendingType = null;
        }
    }

    private static bool TryPopClosingScope(
        Stack<TypeInitScope> scopes, int braceDepth, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out TypeInitScope? closed)
    {
        if (scopes.Count > 0 && scopes.Peek().BraceDepth == braceDepth)
        {
            closed = scopes.Pop();
            return true;
        }

        closed = null;
        return false;
    }

    private static bool TryReadTypeHeader(TokenStream tokens, int index, out string typeName)
    {
        typeName = string.Empty;
        Token t = tokens[index];
        if (!t.IsKeyword("class") && !t.IsKeyword("struct") && !t.IsKeyword("record"))
        {
            return false;
        }

        if (index > 0 && (tokens[index - 1].IsKeyword("record") || tokens[index - 1].Is(":")))
        {
            return false;
        }

        int nameIndex = index + 1;
        if (tokens[nameIndex].IsKeyword("class") || tokens[nameIndex].IsKeyword("struct"))
        {
            nameIndex++;
        }

        if (!tokens[nameIndex].IsIdentifier)
        {
            return false;
        }

        typeName = tokens[nameIndex].Text;
        return true;
    }

    private static bool HasInitAccessor(TokenStream tokens, int requiredIndex)
    {
        for (int i = requiredIndex + 1; i < tokens.Count; i++)
        {
            Token t = tokens[i];
            if (t.Is(";"))
            {
                return false;
            }

            if (t.Is("{"))
            {
                int close = tokens.Match(i);
                for (int j = i + 1; j < close; j++)
                {
                    if (tokens[j].IsKeyword("init"))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        return false;
    }

    private static bool IsEnumNumericCast(
        TokenStream tokens,
        int index,
        EnumTypeIndex enumIndex,
        FrozenSet<string> typedIds,
        FrozenSet<string> enumPairs,
        out string castExpr)
    {
        castExpr = string.Empty;
        if (!IsNumericCastHeader(tokens, index) || !TryReadCastOperand(tokens, index + 3, out List<string> parts))
        {
            return false;
        }

        castExpr = string.Join('.', parts);
        return MatchesEnumOperand(parts, enumIndex, typedIds, enumPairs);
    }

    private static bool IsNumericCastHeader(TokenStream tokens, int index)
    {
        if (!tokens[index].Is("(") || !NumericCastTypes.Contains(tokens[index + 1].Text) || !tokens[index + 2].Is(")"))
        {
            return false;
        }

        return index == 0 || !tokens[index - 1].IsIdentifier || CastPrecedingKeywords.Contains(tokens[index - 1].Text);
    }

    private static bool TryReadCastOperand(TokenStream tokens, int operandStart, out List<string> parts)
    {
        parts = [];
        int start = tokens[operandStart].Is("(") ? operandStart + 1 : operandStart;
        if (!tokens[start].IsIdentifier)
        {
            return false;
        }

        parts.Add(tokens[start].Text);
        int cursor = start + 1;
        while (tokens[cursor].Is(".") && tokens[cursor + 1].IsIdentifier)
        {
            parts.Add(tokens[cursor + 1].Text);
            cursor += 2;
        }

        return !tokens[cursor].Is("(");
    }

    private static bool MatchesEnumOperand(
        List<string> parts, EnumTypeIndex enumIndex, FrozenSet<string> typedIds, FrozenSet<string> enumPairs) =>
        (parts.Count >= 2 && enumIndex.EnumNames.Contains(parts[0]))
        || (parts.Count == 1 && typedIds.Contains(parts[0]))
        || (parts.Count == 2 && parts[1] == "Key" && enumPairs.Contains(parts[0]))
        || (parts.Count >= 3 && enumIndex.ChainEnumPairs.Contains((parts[^2], parts[^1])))
        || (parts.Count >= 2 && enumIndex.UnambiguousEnumProperties.Contains(parts[^1]));

    private static string Format(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

    private sealed class TypeInitScope(string typeName, int braceDepth)
    {
        public string TypeName { get; } = typeName;

        public int BraceDepth { get; } = braceDepth;

        public int Count { get; private set; }

        public int FirstLine { get; private set; }

        public void Record(int line)
        {
            if (Count == 0)
            {
                FirstLine = line;
            }

            Count++;
        }
    }
}
