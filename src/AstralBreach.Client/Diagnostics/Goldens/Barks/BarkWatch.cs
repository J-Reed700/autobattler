using AstralBreach.Client.Scenes.UI;

namespace AstralBreach.Client.Diagnostics.Goldens.Barks;

/// <summary>
/// Writes into a golden each bark an ask makes the overlay show, in which slot, by whom and what it says, or that the
/// ask showed none: read off the slots' own nodes before and after the ask. A bark shown always restarts its slot's
/// slide, so a slot that looks the same after an ask showed nothing new; one that has never held a bark has no text.
/// </summary>
internal sealed class BarkWatch
{
    private readonly GoldenRecording _recording;

    public BarkWatch(GoldenRecording recording)
    {
        ArgumentNullException.ThrowIfNull(recording);
        _recording = recording;
    }

    /// <summary>Asks <paramref name="overlay"/> for a bark through <paramref name="ask"/> and writes what it shows.</summary>
    public void Call(CommanderBarkOverlay overlay, Action<CommanderBarkOverlay> ask)
    {
        IReadOnlyList<BarkLook> before = Looks(overlay);
        ask(overlay);
        IReadOnlyList<BarkLook> after = Looks(overlay);
        var shown = after.Index()
            .Where(slot => slot.Item.Bark.Length > 0 && (slot.Index >= before.Count || before[slot.Index] != slot.Item))
            .ToList();
        foreach ((int index, BarkLook look) in shown)
        {
            _recording.Event($"bark shown in the {SlotName(index)} slot: {look.Speaker} says {look.Bark}");
        }

        if (shown.Count == 0)
        {
            _recording.Event("no bark shown");
        }
    }

    /// <summary>
    /// Asks <paramref name="overlay"/> for a bark through <paramref name="ask"/>, which it must refuse with a
    /// <typeparamref name="TRefusal"/> and show nothing for, and writes the refusal.
    /// </summary>
    /// <exception cref="InvalidOperationException">The overlay did not refuse the ask, or showed a bark for it.</exception>
    public void Refused<TRefusal>(CommanderBarkOverlay overlay, Action<CommanderBarkOverlay> ask)
        where TRefusal : Exception
    {
        IReadOnlyList<BarkLook> before = Looks(overlay);
        try
        {
            ask(overlay);
        }
        catch (TRefusal)
        {
            if (!Looks(overlay).SequenceEqual(before))
            {
                throw new InvalidOperationException("The overlay refused the ask, yet changed what it shows.");
            }

            _recording.Event($"ask refused: {typeof(TRefusal).Name}");
            return;
        }

        throw new InvalidOperationException($"The overlay did not refuse the ask with {typeof(TRefusal).Name}.");
    }

    // The overlay's slots in order, the commander's then the boss's; none before the overlay builds them.
    private static IReadOnlyList<BarkLook> Looks(CommanderBarkOverlay overlay) =>
        [.. overlay.GetChildren().OfType<Godot.Control>().Select(BarkLook.Of)];

    private static string SlotName(int index) => index == BarkStage.CommanderSlot ? "commander" : "boss";
}
