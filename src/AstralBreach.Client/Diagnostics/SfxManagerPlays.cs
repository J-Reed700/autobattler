using System.Collections.Frozen;
using System.Reflection;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// The public <see cref="SfxManager"/> method the game calls for each cue, found by its name: <c>Play</c> and the
/// cue, so <c>PlayUiClick</c> plays <see cref="SfxCueId.UiClick"/>. The engine check plays every cue the way the game
/// does, so a method wired to the wrong cue shows up as the wrong stream on the planned voice. A cue without its
/// method, or a public <c>Play</c> method that is not one, fails the engine check at its first play.
/// </summary>
internal static class SfxManagerPlays
{
    private const string Prefix = "Play";

    private static readonly FrozenDictionary<SfxCueId, Action<SfxManager>> ByCue = FindByName();

    public static void Play(SfxManager sfx, SfxCueId id)
    {
        ArgumentNullException.ThrowIfNull(sfx);

        // Every defined cue has its method, so only an undefined id is missing.
        if (!ByCue.TryGetValue(id, out Action<SfxManager>? play))
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "Not a defined cue.");
        }

        play(sfx);
    }

    private static FrozenDictionary<SfxCueId, Action<SfxManager>> FindByName()
    {
        var byCue = new Dictionary<SfxCueId, Action<SfxManager>>();
        foreach (MethodInfo method in typeof(SfxManager).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.Name.StartsWith(Prefix, StringComparison.Ordinal)))
        {
            SfxCueId id = CueNamedBy(method);
            byCue.Add(id, method.CreateDelegate<Action<SfxManager>>());
        }

        SfxCueId[] missing = [.. Enum.GetValues<SfxCueId>().Where(id => !byCue.ContainsKey(id))];
        if (missing.Length > 0)
        {
            throw new InvalidOperationException($"SfxManager has no Play method for {string.Join(", ", missing)}.");
        }

        return byCue.ToFrozenDictionary();
    }

    private static SfxCueId CueNamedBy(MethodInfo method)
    {
        string cueName = method.Name[Prefix.Length..];

        // The round trip turns away a name that parses but is not a cue's own, such as a number.
        bool namesACue = Enum.TryParse(cueName, ignoreCase: false, out SfxCueId id) && id.ToString() == cueName;
        if (!namesACue || method.GetParameters().Length != 0 || method.ReturnType != typeof(void))
        {
            throw new InvalidOperationException($"SfxManager.{method.Name} is not a parameterless Play method named after a cue.");
        }

        return id;
    }
}
