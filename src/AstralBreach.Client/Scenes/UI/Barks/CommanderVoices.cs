using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using AstralBreach.Domain.Primitives;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>
/// The commanders' voices in combat: the tag each commander's barks go out under, the faction whose accent they wear
/// when none is given, and its lines for each moment of a battle.
/// </summary>
internal static class CommanderVoices
{
    private static readonly FrozenDictionary<string, CommanderVoice> Voices = new Dictionary<string, CommanderVoice>
    {
        ["commander_vaelis"] = Voice("VAELIS", "aegis", new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Formation tight. Do not scratch the paint.",
                "Check your firing arcs. I will not repeat the briefing.",
                "Standard sweep. Shields up, chatter down."
            ],
            [BarkTrigger.BossStart] =
            [
                "That turret costs more than this moon. Cover it.",
                "Big target, sloppy footwork. Box it in.",
                "Heavy contact ahead. Hold the line by the numbers."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Finally—someone promoted to competent.",
                "Field commission approved. Earn the stripes.",
                "Good. Now hold that corner like you mean it."
            ],
            [BarkTrigger.BigHit] =
            [
                "Clean shot. Log it and keep moving.",
                "Right through the seam. Textbook.",
                "That is what calibrated optics buy you."
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Watch the flank! Who cleared that lane?",
                "Hull nick on my quarter. Tighten up.",
                "Dented my pauldrons. Unacceptable."
            ],
            [BarkTrigger.Victory] =
            [
                "Sector clear. Sweep the scrap before we move.",
                "Ahead of schedule. Barely.",
                "Acceptable work. Debrief in five."
            ]
        }),
        ["commander_ossuary"] = Voice("KAELEN", "ossuary", new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Lovely soil here. Shame about the tenants.",
                "Sun's out, spores out. Let's plant something.",
                "Mind your boots—the seedlings bite."
            ],
            [BarkTrigger.BossStart] =
            [
                "Oh, heavy armor. Crunchy.",
                "My, what a generous compost heap!",
                "Look at all that marrow waiting to sprout."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Look at you—already in full bloom!",
                "Pruned, fed, and twice as hungry.",
                "Grew a fresh set of teeth overnight."
            ],
            [BarkTrigger.BigHit] =
            [
                "Feed the bloom. Nothing goes to waste.",
                "Ooh, popped right open!",
                "Fresh mulch on aisle three."
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Careful! You'll bruise the cuttings.",
                "Rude. That took weeks to regrow.",
                "Ow—spilled my favorite spores."
            ],
            [BarkTrigger.Victory] =
            [
                "Tidy harvest. The reef thanks you.",
                "All weeded out. Smells like rain.",
                "Everything's rooted nicely. Shall we?"
            ]
        }),
        ["commander_vexia"] = Voice("VEXIA", "chrono", new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Already watched this fight. You lose in six seconds.",
                "Let's skip to the part where they stop moving.",
                "Clock's running. Try to keep up."
            ],
            [BarkTrigger.BossStart] =
            [
                "Big frame, glacial windup. Boring.",
                "Killed this thing twice tomorrow. Let's make it three.",
                "Too slow to live, too stubborn to drop."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Good. Faster cuts, shorter shift.",
                "Sharp enough now. Don't waste a tick.",
                "Finally moving at my speed."
            ],
            [BarkTrigger.BigHit] =
            [
                "Too slow. Try again last week.",
                "Stopped clock. Still dead.",
                "Right on the second."
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Lucky graze. Won't happen next loop.",
                "That stung. Rewinding my patience.",
                "Sloppy timeline. Fixing it."
            ],
            [BarkTrigger.Victory] =
            [
                "Three seconds over par. Still counts.",
                "Done before the tea cooled.",
                "Next sector. I hate waiting."
            ]
        }),
        ["commander_solarius"] = Voice("SOLARIUS", "forge", new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Back to the anvil. Hit it until it shines.",
                "Stoke the bellows! Let's test fresh steel.",
                "Step up and see what real metalwork looks like."
            ],
            [BarkTrigger.BossStart] =
            [
                "Hah! Finally something heavy enough to hammer!",
                "Big slab of scrap. Let's melt it down.",
                "Heat the tongs—this one's gonna take a swing."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Now THAT is real iron.",
                "Tempered in battle—no finer edge!",
                "Brighter, heavier, sharper. My best work yet!"
            ],
            [BarkTrigger.BigHit] =
            [
                "Pour more starlight on it!",
                "Hear that ring? Pure strike!",
                "Sparks flying—just how I like it!"
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Hah! Barely scratched the apron!",
                "Good swing—my turn with the sledge.",
                "Hot hit! Woke my arms right up."
            ],
            [BarkTrigger.Victory] =
            [
                "Stamped, cooled, and finished.",
                "Nothing holds up to a proper hammer.",
                "Sweep the slag. We've got more to forge."
            ]
        }),
        ["commander_selene"] = Voice("SELENE", "eclipse", new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Sun burns. Moon collects.",
                "Watch the tide turn. Step when I say.",
                "Two halves, one edge. Begin."
            ],
            [BarkTrigger.BossStart] =
            [
                "Wrong phase, wrong fight.",
                "Even giants cast long shadows.",
                "Daylight will crack it. Night will finish it."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Aligned and sharpened. Hold the cycle.",
                "Light and dusk answer in step.",
                "Stronger on the turn."
            ],
            [BarkTrigger.BigHit] =
            [
                "Shadows always catch up.",
                "Caught squarely in the flare.",
                "Clean cut between light and dark."
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "A sting in the dark. Shift the veil.",
                "They reached past the guard. Close it.",
                "Let them burn their hands on the barrier."
            ],
            [BarkTrigger.Victory] =
            [
                "Cycle closed. Quiet skies ahead.",
                "The balance settles. Move on.",
                "Dusk takes the field."
            ]
        }),
        ["commander_varek"] = Voice("VAREK", "kinetic", new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Wall's right behind 'em. You know what to do.",
                "Less talking, more slamming!",
                "Boots locked, thrusters hot—break the door down!"
            ],
            [BarkTrigger.BossStart] =
            [
                "Oh yeah! A wall that punches back!",
                "Bigger they are, louder the crunch!",
                "First one to dent it buys drinks!"
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Now you're built for a headbutt!",
                "Heavy metal! Put that shoulder into it!",
                "Bigger boosters, bigger bruise!"
            ],
            [BarkTrigger.BigHit] =
            [
                "BOOM! Check the dent on that one!",
                "Sent 'em into next Tuesday!",
                "Right through the floorboards!"
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Hit me harder—I'm still awake!",
                "Ha! That all you packed?!",
                "Good shot! Now eat bumper!"
            ],
            [BarkTrigger.Victory] =
            [
                "Cleared the room! Anybody else?!",
                "Not a single wall left standing. Nice.",
                "Thrusters cooling. Who's next?"
            ]
        })
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <summary>The ids of the commanders with a voice.</summary>
    public static ImmutableArray<string> CommanderIds => Voices.Keys;

    /// <summary>The voice of the commander <paramref name="commanderId"/>; false for a commander without one.</summary>
    public static bool TryFind(UnitDefId commanderId, [NotNullWhen(true)] out CommanderVoice? voice) =>
        Voices.TryGetValue(commanderId.Value, out voice);

    private static CommanderVoice Voice(string speaker, string defaultFaction, Dictionary<BarkTrigger, ImmutableArray<string>> lines) =>
        new(speaker, defaultFaction, lines.ToFrozenDictionary());
}
