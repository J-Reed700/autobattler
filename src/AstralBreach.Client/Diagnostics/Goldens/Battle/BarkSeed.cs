using System.Reflection;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// Seeds the commander bark overlay's line picker. The overlay picks each kind's first line from an unseeded Random,
/// so its barks would differ run to run; it is a composed widget with no seam of its own, so the scene swaps that
/// Random for a seeded one through reflection, and fails loudly if the field is gone.
/// </summary>
internal static class BarkSeed
{
    private const string RandomField = "_rng";

    /// <exception cref="InvalidOperationException">The screen has no bark overlay, or the overlay no Random field.</exception>
    public static void Plant(Node screen, int seed)
    {
        CommanderBarkOverlay overlay = Find(screen)
            ?? throw new InvalidOperationException("The battle screen has no CommanderBarkOverlay to seed.");
        FieldInfo field = typeof(CommanderBarkOverlay).GetField(RandomField, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"CommanderBarkOverlay has no {RandomField} field to seed.");
        field.SetValue(overlay, new Random(seed));
    }

    private static CommanderBarkOverlay? Find(Node node) => node as CommanderBarkOverlay
        ?? node.GetChildren().Select(Find).FirstOrDefault(found => found is not null);
}
