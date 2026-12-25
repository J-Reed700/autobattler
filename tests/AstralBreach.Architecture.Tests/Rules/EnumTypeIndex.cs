using System.Collections.Frozen;
using AstralBreach.Architecture.Tests.Scanning;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// Declared enum names and unambiguously enum-typed properties across a <see cref="SourceTree"/>, used by
/// <see cref="FailLoudlyRules.EnumIntegerCast"/> without Roslyn semantic analysis.
/// </summary>
internal sealed class EnumTypeIndex
{
    private static readonly FrozenSet<string> AccessModifiers =
        new[] { "public", "internal", "private", "protected", "static", "readonly", "required", "virtual", "override", "new", "sealed" }
            .ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> NonTypeKeywords =
        new[]
        {
            "get", "set", "init", "return", "var", "in", "out", "ref", "params", "this", "new",
            "class", "struct", "record", "interface", "enum", "delegate", "void", "if", "for", "foreach",
        }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> InvalidPrecedingKeywords =
        new[] { "new", "typeof", "is", "as" }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> DeclarationFollowers =
        new[] { ")", ",", "=", ";", "{", "=>", "in" }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> RecordParamFollowers =
        new[] { ",", ")", "=" }.ToFrozenSet(StringComparer.Ordinal);

    private EnumTypeIndex(
        FrozenSet<string> enumNames,
        FrozenSet<string> unambiguousEnumProperties,
        FrozenSet<(string ParentMember, string LeafMember)> chainEnumPairs)
    {
        EnumNames = enumNames;
        UnambiguousEnumProperties = unambiguousEnumProperties;
        ChainEnumPairs = chainEnumPairs;
    }

    public FrozenSet<string> EnumNames { get; }

    public FrozenSet<string> UnambiguousEnumProperties { get; }

    /// <summary>
    /// Adjacent member pairs <c>(ParentMember, LeafMember)</c> where every known type declaring
    /// <c>ParentMember</c> whose member type declares <c>LeafMember</c> types <c>LeafMember</c> as an enum.
    /// Catches chained casts such as <c>(int)c.Profile.Rarity</c> even when another type defines <c>string? Rarity</c>.
    /// </summary>
    public FrozenSet<(string ParentMember, string LeafMember)> ChainEnumPairs { get; }

    public static EnumTypeIndex Build(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        FrozenSet<string> enumNames = tree.Files
            .SelectMany(static f => f.Types)
            .Where(static t => t.Kind == "enum")
            .Select(static t => t.Name)
            .ToFrozenSet(StringComparer.Ordinal);

        var declarations = new MemberDeclarationIndex(enumNames);
        foreach (ParsedSourceFile file in tree.Files)
        {
            ScanDeclarations(file.Tokens, declarations);
        }

        return new EnumTypeIndex(
            enumNames,
            declarations.BuildUnambiguousEnumProperties(),
            declarations.BuildChainEnumPairs());
    }

    /// <summary>Collects identifiers whose type is <c>KeyValuePair&lt;SomeEnum, ...&gt;</c> in <paramref name="tokens"/>.</summary>
    public static FrozenSet<string> CollectEnumKeyValuePairs(TokenStream tokens, int start, int end, FrozenSet<string> enumNames)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        var found = new HashSet<string>(StringComparer.Ordinal);
        for (int i = start; i < end - 4; i++)
        {
            if (tokens[i].IsKeyword("KeyValuePair") && tokens[i + 1].Is("<") && enumNames.Contains(tokens[i + 2].Text))
            {
                int close = i + 1;
                if (tokens.TrySkipAngles(ref close, end) && close < end && tokens[close].IsIdentifier)
                {
                    found.Add(tokens[close].Text);
                }
            }
        }

        return found.ToFrozenSet(StringComparer.Ordinal);
    }

    public static void CollectIdentifiersByKind(
        TokenStream tokens, int start, int end, FrozenSet<string> enumNames, HashSet<string> enumIds, HashSet<string> nonEnumIds)
    {
        for (int i = start; i < end - 1; i++)
        {
            Token typeToken = tokens[i];
            if (!typeToken.IsIdentifier || NonTypeKeywords.Contains(typeToken.Text) || AccessModifiers.Contains(typeToken.Text))
            {
                continue;
            }

            int nameIndex = tokens[i + 1].Is("?") ? i + 2 : i + 1;
            if (nameIndex >= end || !IsDeclaredVariableName(tokens, nameIndex))
            {
                continue;
            }

            if (enumNames.Contains(typeToken.Text))
            {
                enumIds.Add(tokens[nameIndex].Text);
            }
            else
            {
                nonEnumIds.Add(tokens[nameIndex].Text);
            }
        }
    }

    public static void CollectEnumGetValuesLambdas(
        TokenStream tokens, int start, int end, FrozenSet<string> enumNames, HashSet<string> found)
    {
        for (int i = start; i < end - 6; i++)
        {
            if (!tokens[i].IsKeyword("Enum")
                || !tokens[i + 1].Is(".")
                || !tokens[i + 2].IsKeyword("GetValues")
                || !tokens[i + 3].Is("<")
                || !enumNames.Contains(tokens[i + 4].Text))
            {
                continue;
            }

            int limit = Math.Min(end, i + 24);
            for (int j = i + 5; j < limit - 1; j++)
            {
                if (tokens[j].Is("=>") && tokens[j - 1].IsIdentifier)
                {
                    found.Add(tokens[j - 1].Text);
                }
            }
        }
    }

    private static bool IsDeclaredVariableName(TokenStream tokens, int nameIndex)
    {
        Token name = tokens[nameIndex];
        if (!name.IsIdentifier || NonTypeKeywords.Contains(name.Text))
        {
            return false;
        }

        Token prev = tokens[nameIndex - 1].Is("?") ? tokens[nameIndex - 2] : tokens[nameIndex - 1];
        if (prev.Is(".") || InvalidPrecedingKeywords.Contains(prev.Text))
        {
            return false;
        }

        return DeclarationFollowers.Contains(tokens[nameIndex + 1].Text);
    }

    private static void ScanDeclarations(TokenStream tokens, MemberDeclarationIndex declarations)
    {
        var typeScopes = new Stack<(string Name, int Depth)>();
        string? pendingType = null;
        int braceDepth = 0;

        for (int i = 0; i < tokens.Count - 2; i++)
        {
            TrackTypeScope(tokens, i, ref pendingType, ref braceDepth, typeScopes);
            if (tokens[i].IsKeyword("record") && TryReadRecordName(tokens, i, out string recordName, out int afterName))
            {
                ScanRecordParameters(tokens, recordName, afterName, declarations);
            }

            if (!AccessModifiers.Contains(tokens[i].Text))
            {
                continue;
            }

            int typeIndex = i + 1;
            while (typeIndex < tokens.Count && AccessModifiers.Contains(tokens[typeIndex].Text))
            {
                typeIndex++;
            }

            string? owner = typeScopes.Count > 0 ? typeScopes.Peek().Name : null;
            RecordMemberType(tokens, owner, typeIndex, declarations);
        }
    }

    private static void TrackTypeScope(
        TokenStream tokens, int index, ref string? pendingType, ref int braceDepth, Stack<(string Name, int Depth)> typeScopes)
    {
        Token token = tokens[index];
        if (TryReadDeclaredTypeName(tokens, index, out string declaredName))
        {
            pendingType = declaredName;
        }
        else if (token.Is(";") && (typeScopes.Count == 0 || typeScopes.Peek().Depth == braceDepth))
        {
            pendingType = null;
        }
        else if (token.Is("{"))
        {
            braceDepth++;
            if (pendingType is not null)
            {
                typeScopes.Push((pendingType, braceDepth));
                pendingType = null;
            }
        }
        else if (token.Is("}"))
        {
            if (typeScopes.Count > 0 && typeScopes.Peek().Depth == braceDepth)
            {
                typeScopes.Pop();
            }

            braceDepth--;
        }
    }

    private static bool TryReadDeclaredTypeName(TokenStream tokens, int index, out string typeName)
    {
        typeName = string.Empty;
        Token t = tokens[index];
        if (!t.IsKeyword("class") && !t.IsKeyword("struct") && !t.IsKeyword("record") && !t.IsKeyword("interface"))
        {
            return false;
        }

        if (index > 0 && (tokens[index - 1].IsKeyword("record") || tokens[index - 1].Is(":")))
        {
            return false;
        }

        int nameIndex = (tokens[index + 1].IsKeyword("class") || tokens[index + 1].IsKeyword("struct")) ? index + 2 : index + 1;
        if (!tokens[nameIndex].IsIdentifier)
        {
            return false;
        }

        typeName = tokens[nameIndex].Text;
        return true;
    }

    private static bool TryReadRecordName(TokenStream tokens, int recordIndex, out string recordName, out int afterName)
    {
        recordName = string.Empty;
        afterName = -1;
        int nameIndex = (tokens[recordIndex + 1].IsKeyword("class") || tokens[recordIndex + 1].IsKeyword("struct"))
            ? recordIndex + 2
            : recordIndex + 1;
        if (!tokens[nameIndex].IsIdentifier)
        {
            return false;
        }

        recordName = tokens[nameIndex].Text;
        afterName = nameIndex + 1;
        return true;
    }

    private static void ScanRecordParameters(TokenStream tokens, string owner, int index, MemberDeclarationIndex declarations)
    {
        int i = index;
        if (tokens[i].Is("<") && !tokens.TrySkipAngles(ref i, tokens.Count))
        {
            return;
        }

        if (!tokens[i].Is("("))
        {
            return;
        }

        int close = tokens.Match(i);
        for (int j = i + 1; j < close - 1; j++)
        {
            if (TryReadRecordParameter(tokens, j, close, out int nameIndex))
            {
                declarations.Record(owner, tokens[j].Text, tokens[nameIndex].Text);
                j = nameIndex;
            }
        }
    }

    private static bool TryReadRecordParameter(TokenStream tokens, int typeIndex, int close, out int nameIndex)
    {
        nameIndex = -1;
        Token typeToken = tokens[typeIndex];
        if (!typeToken.IsIdentifier || NonTypeKeywords.Contains(typeToken.Text) || AccessModifiers.Contains(typeToken.Text))
        {
            return false;
        }

        int candidate = tokens[typeIndex + 1].Is("?") ? typeIndex + 2 : typeIndex + 1;
        if (candidate >= close || !tokens[candidate].IsIdentifier || !RecordParamFollowers.Contains(tokens[candidate + 1].Text))
        {
            return false;
        }

        nameIndex = candidate;
        return true;
    }

    private static void RecordMemberType(TokenStream tokens, string? owner, int typeIndex, MemberDeclarationIndex declarations)
    {
        if (typeIndex + 2 >= tokens.Count || !tokens[typeIndex].IsIdentifier || NonTypeKeywords.Contains(tokens[typeIndex].Text))
        {
            return;
        }

        int nameIndex = tokens[typeIndex + 1].Is("?") ? typeIndex + 2 : typeIndex + 1;
        if (nameIndex + 1 >= tokens.Count || !tokens[nameIndex].IsIdentifier)
        {
            return;
        }

        Token after = tokens[nameIndex + 1];
        if (after.Is("{") || after.Is("=>") || after.Is(";") || after.Is("="))
        {
            declarations.Record(owner, tokens[typeIndex].Text, tokens[nameIndex].Text);
        }
    }
}
