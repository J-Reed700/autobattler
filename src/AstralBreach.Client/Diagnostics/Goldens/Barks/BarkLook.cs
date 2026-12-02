using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Barks;

/// <summary>What a player sees of a bark slot: whether it shows, its fade, where its panel has slid, who speaks and what.</summary>
internal readonly record struct BarkLook(bool Visible, Color Modulate, Vector2 PanelPosition, string Speaker, string Bark)
{
    /// <summary>The look of the slot rooted at <paramref name="slot"/>: its panel, and in it the speaker's and the bark's labels.</summary>
    /// <exception cref="InvalidOperationException">The slot holds other than two labels.</exception>
    public static BarkLook Of(Control slot)
    {
        Control panel = slot.GetChild<Control>(0);
        Label[] labels = [.. slot.FindChildren("*", nameof(Label), recursive: true, owned: false).OfType<Label>()];
        return labels is [Label speaker, Label bark]
            ? new BarkLook(slot.Visible, slot.Modulate, panel.Position, speaker.Text, bark.Text)
            : throw new InvalidOperationException($"The bark slot {slot.GetPath()} holds {labels.Length} labels, not a speaker's and a bark's.");
    }
}
