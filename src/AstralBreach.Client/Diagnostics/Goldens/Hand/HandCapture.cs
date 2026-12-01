using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// The hand golden's state: the scene's node tree, then the point BattleScreen starts the board's targeting arc
/// from, read the way BattleScreen reads it.
/// </summary>
internal sealed class HandCapture
{
    private const string OriginKey = "targeting origin of the selected card";

    private readonly NodeTreeDump _dump = new();
    private readonly Node _scene;
    private readonly CardHandView _hand;

    public HandCapture(Node scene, CardHandView hand)
    {
        _scene = scene;
        _hand = hand;
    }

    public GoldenState Capture() => _dump.Capture(_scene).Append([TargetingOrigin()]);

    private GoldenBlock TargetingOrigin() =>
        new(OriginKey, $"{OriginKey}: {(_hand.GetSelectedCardScreenOrigin() is { } origin ? VariantText.Vector(origin) : "none")}");
}
