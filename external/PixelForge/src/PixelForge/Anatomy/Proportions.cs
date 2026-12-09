namespace PixelForge.Anatomy;

/// <summary>
/// How a figure is drawn, as opposed to how it is built (<see cref="BodyBuild"/>). A realistic adult stands about
/// eight heads tall, which leaves a sprite a hundred pixels high with a face half a dozen pixels across; game
/// figures enlarge the head, hands and feet and square the shoulders so the face, the grip and the stance survive
/// at that size. Each factor scales the realistic size of its part.
/// </summary>
public sealed record Proportions
{
    public Proportions(float head, float hands, float feet, float shoulders)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(head);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hands);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(feet);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(shoulders);
        Head = head;
        Hands = hands;
        Feet = feet;
        Shoulders = shoulders;
    }

    /// <summary>An adult as a figure-drawing manual measures one: eight heads tall.</summary>
    public static Proportions Realistic { get; } = new(1f, 1f, 1f, 1f);

    /// <summary>The action-game hero: about five and three-quarter heads tall, square-shouldered, with hands that read as fists.</summary>
    public static Proportions Heroic { get; } = new(1.5f, 1.3f, 1.15f, 1.1f);

    public float Head { get; }

    public float Hands { get; }

    public float Feet { get; }

    public float Shoulders { get; }
}
