namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Produces a copy of C# source text with the same length and the same line breaks in which
/// nothing but code remains:
/// <list type="bullet">
/// <item>comments (<c>//</c>, <c>/* */</c>, XML doc) become spaces;</item>
/// <item>preprocessor lines (<c>#if</c>, <c>#region</c>, <c>#pragma</c>, ...) become spaces;</item>
/// <item>string and char literals (regular, verbatim, interpolated, raw, UTF-8) become runs of <c>0</c>,
/// so they tokenize as an inert number and multi-line literals still occupy their lines;</item>
/// <item>interpolation holes keep their code, with the hole braces rewritten as parentheses and any
/// format specifier (<c>{x:N2}</c>) blanked, so branches inside holes are still measured but the
/// braces never disturb block matching.</item>
/// </list>
/// Heuristic limits: both branches of <c>#if/#else</c> are kept as code; an unterminated literal ends at
/// the end of its line (regular) or the end of the file (verbatim/raw).
/// </summary>
internal sealed class SourceSanitizer
{
    private const char LiteralMarker = '0';

    private readonly string _source;
    private readonly char[] _output;

    private SourceSanitizer(string source)
    {
        _source = source;
        _output = source.ToCharArray();
    }

    public static string Sanitize(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var sanitizer = new SourceSanitizer(source);
        sanitizer.ScanCode(0, 0);
        return new string(sanitizer._output);
    }

    private char At(int index) => index < _source.Length ? _source[index] : '\0';

    /// <summary>
    /// Scans code. When <paramref name="holeBraces"/> is positive the scan is inside an interpolation
    /// hole closed by that many <c>}</c>; it returns the index just past the hole.
    /// </summary>
    private int ScanCode(int index, int holeBraces)
    {
        int depth = 0;
        bool atLineStart = true;
        while (index < _source.Length)
        {
            char c = _source[index];
            if (char.IsWhiteSpace(c))
            {
                atLineStart |= c == '\n';
                index++;
                continue;
            }

            if (atLineStart && c == '#' && holeBraces == 0)
            {
                index = Blank(index, LineEnd(index), ' ');
                continue;
            }

            atLineStart = false;
            int next = TryScanTriviaOrLiteral(index);
            int holeEnd = next < 0 && holeBraces > 0 ? TryEndHole(index, holeBraces, ref depth) : -1;
            if (holeEnd >= 0)
            {
                return holeEnd;
            }

            index = next >= 0 ? next : index + 1;
        }

        return index;
    }

    private int TryScanTriviaOrLiteral(int index)
    {
        int next = TryScanTrivia(index);
        return next >= 0 ? next : TryScanLiteral(index);
    }

    /// <summary>Handles comments; returns -1 if <paramref name="index"/> does not start one.</summary>
    private int TryScanTrivia(int index)
    {
        if (_source[index] != '/')
        {
            return -1;
        }

        if (At(index + 1) == '/')
        {
            return Blank(index, LineEnd(index), ' ');
        }

        if (At(index + 1) == '*')
        {
            int close = _source.IndexOf("*/", index + 2, StringComparison.Ordinal);
            int end = close < 0 ? _source.Length : close + 2;
            return Blank(index, end, ' ');
        }

        return -1;
    }

    /// <summary>Tracks nesting inside a hole and closes it; returns -1 while the hole continues.</summary>
    private int TryEndHole(int index, int holeBraces, ref int depth)
    {
        char c = _source[index];
        if (c is '(' or '[' or '{')
        {
            depth++;
        }
        else if (c is ')' or ']')
        {
            depth--;
        }
        else if (c == '}' && depth > 0)
        {
            depth--;
        }
        else if (c == '}')
        {
            return CloseHole(index, holeBraces);
        }
        else if (c == ':' && depth == 0 && At(index + 1) != ':' && At(index - 1) != ':')
        {
            int close = index;
            while (close < _source.Length && _source[close] != '}')
            {
                close++;
            }

            Blank(index, close, ' ');
            return CloseHole(close, holeBraces);
        }

        return -1;
    }

    private int CloseHole(int index, int holeBraces)
    {
        int end = index;
        while (end < _source.Length && end < index + holeBraces && _source[end] == '}')
        {
            end++;
        }

        Blank(index, end, ' ');
        if (index < _source.Length)
        {
            _output[index] = ')';
        }

        return end;
    }

    /// <summary>Handles string and char literals; returns -1 if <paramref name="index"/> does not start one.</summary>
    private int TryScanLiteral(int index)
    {
        char c = _source[index];
        if (c == '\'')
        {
            return ScanCharLiteral(index);
        }

        if (c is not ('"' or '$' or '@'))
        {
            return -1;
        }

        int cursor = index;
        int dollars = 0;
        bool verbatim = false;
        while (At(cursor) is '$' or '@')
        {
            if (At(cursor) == '$')
            {
                dollars++;
            }
            else
            {
                verbatim = true;
            }

            cursor++;
        }

        if (At(cursor) != '"')
        {
            return -1;
        }

        int quotes = CountRun(cursor, '"');
        if (quotes >= 3)
        {
            return ScanRawString(index, cursor, quotes, dollars);
        }

        return verbatim ? ScanVerbatimString(index, cursor + 1, dollars > 0) : ScanRegularString(index, cursor + 1, dollars > 0);
    }

    private int ScanCharLiteral(int index)
    {
        int cursor = index + 1;
        while (cursor < _source.Length && _source[cursor] != '\'' && _source[cursor] != '\n')
        {
            cursor += _source[cursor] == '\\' ? 2 : 1;
        }

        return Blank(index, Math.Min(cursor + 1, _source.Length), LiteralMarker);
    }

    private int ScanRegularString(int start, int cursor, bool interpolated)
    {
        Blank(start, cursor, LiteralMarker);
        while (cursor < _source.Length)
        {
            char c = _source[cursor];
            if (c == '\n')
            {
                return cursor;
            }

            if (c == '\\')
            {
                cursor = Blank(cursor, Math.Min(cursor + 2, _source.Length), LiteralMarker);
                continue;
            }

            if (c == '"')
            {
                return Blank(cursor, cursor + 1, LiteralMarker);
            }

            cursor = ScanContentChar(cursor, interpolated);
        }

        return cursor;
    }

    private int ScanVerbatimString(int start, int cursor, bool interpolated)
    {
        Blank(start, cursor, LiteralMarker);
        while (cursor < _source.Length)
        {
            char c = _source[cursor];
            if (c == '"' && At(cursor + 1) == '"')
            {
                cursor = Blank(cursor, cursor + 2, LiteralMarker);
                continue;
            }

            if (c == '"')
            {
                return Blank(cursor, cursor + 1, LiteralMarker);
            }

            cursor = ScanContentChar(cursor, interpolated);
        }

        return cursor;
    }

    /// <summary>One content position of a non-raw string: a <c>{{</c>/<c>}}</c> escape, a hole, or a plain char.</summary>
    private int ScanContentChar(int cursor, bool interpolated)
    {
        char c = _source[cursor];
        if (interpolated && (c is '{' or '}') && At(cursor + 1) == c)
        {
            return Blank(cursor, cursor + 2, LiteralMarker);
        }

        if (interpolated && c == '{')
        {
            _output[cursor] = '(';
            return ScanCode(cursor + 1, 1);
        }

        return Blank(cursor, cursor + 1, LiteralMarker);
    }

    private int ScanRawString(int start, int quoteStart, int quotes, int dollars)
    {
        int cursor = Blank(start, quoteStart + quotes, LiteralMarker);
        while (cursor < _source.Length)
        {
            char c = _source[cursor];
            if (c == '"' && CountRun(cursor, '"') >= quotes)
            {
                return Blank(cursor, cursor + CountRun(cursor, '"'), LiteralMarker);
            }

            int braces = c == '{' ? CountRun(cursor, '{') : 0;
            if (dollars > 0 && braces >= dollars)
            {
                // In a $$"""...""" string a run of k >= n braces is (k - n) literal braces then a hole opener.
                int holeStart = cursor + braces - dollars;
                Blank(cursor, holeStart + dollars, ' ');
                Blank(cursor, holeStart, LiteralMarker);
                _output[holeStart] = '(';
                cursor = ScanCode(holeStart + dollars, dollars);
                continue;
            }

            cursor = Blank(cursor, cursor + Math.Max(braces, 1), LiteralMarker);
        }

        return cursor;
    }

    private int CountRun(int index, char c)
    {
        int end = index;
        while (end < _source.Length && _source[end] == c)
        {
            end++;
        }

        return end - index;
    }

    private int LineEnd(int index)
    {
        int newline = _source.IndexOf('\n', index);
        return newline < 0 ? _source.Length : newline;
    }

    /// <summary>Overwrites [start, end) with <paramref name="fill"/>, preserving line breaks. Returns <paramref name="end"/>.</summary>
    private int Blank(int start, int end, char fill)
    {
        for (int i = start; i < end; i++)
        {
            if (_source[i] is not ('\n' or '\r'))
            {
                _output[i] = fill;
            }
        }

        return end;
    }
}
