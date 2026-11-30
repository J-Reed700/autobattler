namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Names declared by a field or field-like event (<c>int a = 1, b;</c>): the identifier before each
/// depth-0 <c>=</c>, <c>,</c> or the final <c>;</c>. Before the first initializer <c>&lt;...&gt;</c>
/// is generic, so <c>Dictionary&lt;int, string&gt; map;</c> declares one name. Inside an initializer a
/// comma starts a new declarator only when followed by <c>name =</c>, <c>name ,</c> or <c>name ;</c>.
/// </summary>
internal sealed class DeclaratorScanner
{
    private readonly TokenStream _t;
    private readonly List<int> _names = [];
    private int _angle;
    private bool _inInitializer;

    private DeclaratorScanner(TokenStream tokens) => _t = tokens;

    public static List<int> Names(TokenStream tokens, int start, int semicolon)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        var scanner = new DeclaratorScanner(tokens);
        for (int i = start; i <= semicolon; i++)
        {
            i = TokenStream.IsOpener(tokens[i]) ? tokens.Match(i) : scanner.Visit(i);
        }

        return scanner._names;
    }

    private int Visit(int i)
    {
        Token t = _t[i];
        if (_inInitializer)
        {
            _inInitializer = !(t.Is(",") && StartsDeclarator(i + 1));
        }
        else if (t.Is("<") || t.Is(">"))
        {
            _angle += t.Is("<") ? 1 : -1;
        }
        else if (_angle == 0 && IsDeclaratorEnd(t))
        {
            _names.Add(i - 1);
            _inInitializer = t.Is("=");
        }

        return i;
    }

    private static bool IsDeclaratorEnd(Token t) => t.Is("=") || t.Is(",") || t.Is(";");

    private bool StartsDeclarator(int i) => _t[i].IsIdentifier && IsDeclaratorEnd(_t[i + 1]);
}
