using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Records every dotted chain of identifiers (<c>a.b.c</c>, optionally after <c>global::</c>) outside
/// using/namespace directives that is not itself the tail of a member access. Generic arguments, calls
/// and indexers end the chain, so <c>AstralBreach.Domain.Run.Result&lt;int&gt;.Ok</c> records
/// <c>AstralBreach.Domain.Run.Result</c>. Most chains are ordinary member accesses (<c>unit.Stats.Hp</c>);
/// rules resolve them against the declared namespaces and keep only the ones that name a namespace.
/// </summary>
internal static class QualifiedReferenceCollector
{
    public static void Collect(ParseContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        TokenStream t = context.Tokens;
        for (int k = 0; k < t.Count; k++)
        {
            if (!StartsChain(context, k))
            {
                continue;
            }

            int last = k;
            while (t[last + 1].Is(".") && t[last + 2].IsIdentifier)
            {
                last += 2;
            }

            context.File.QualifiedReferences.Add(new QualifiedReference(context.JoinTokens(k, last + 1), t[k].Line));
            k = last;
        }
    }

    private static bool StartsChain(ParseContext context, int k)
    {
        TokenStream t = context.Tokens;
        Token previous = t[k - 1];
        bool afterAlias = previous.Is("::") && !t[k - 2].IsKeyword("global");
        bool isTail = previous.Is(".") || previous.Is("?.") || afterAlias;
        return !context.IsInDirective(k) && t[k].IsIdentifier && !isTail && t[k + 1].Is(".") && t[k + 2].IsIdentifier;
    }
}
