using System.Collections.Immutable;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>How the star chart looks and reads in one act.</summary>
/// <param name="Title">The act's name.</param>
/// <param name="Subtitle">The act's place, in words.</param>
/// <param name="BackdropKey">The art key of the act's backdrop.</param>
/// <param name="Accent">The act's accent color.</param>
/// <param name="Folio">The colors of the act's folio.</param>
/// <param name="SpanTitles">The titles of the act's sector spans, from the first span to the last.</param>
internal sealed record StarChartAct(
    string Title,
    string Subtitle,
    string BackdropKey,
    Color Accent,
    FolioPalette Folio,
    ImmutableArray<string> SpanTitles);
