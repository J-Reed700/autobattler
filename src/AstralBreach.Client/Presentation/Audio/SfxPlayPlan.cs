using AstralBreach.Audio.Cues;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>How one admitted play sounds: which cue, on which pooled voice, at what volume and pitch scale.</summary>
public readonly record struct SfxPlayPlan(SfxCueId Cue, int Voice, float VolumeDb, float PitchScale);
