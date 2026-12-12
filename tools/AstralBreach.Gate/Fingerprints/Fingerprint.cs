using System.Security.Cryptography;
using System.Text;

namespace AstralBreach.Gate.Fingerprints;

/// <summary>A SHA-256 of lines that describe everything that can change a result, in lowercase hex.</summary>
internal sealed record Fingerprint(string Value)
{
    public static Fingerprint Of(IEnumerable<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        byte[] text = Encoding.UTF8.GetBytes(string.Concat(lines.Select(line => line + "\n")));
        return new Fingerprint(Convert.ToHexStringLower(SHA256.HashData(text)));
    }

    public override string ToString() => Value;
}
