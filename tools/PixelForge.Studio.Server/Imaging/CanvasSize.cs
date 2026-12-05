using System.Text.Json;
using System.Text.Json.Serialization;

namespace PixelForge.Studio.Server.Imaging;

/// <summary>
/// The size in native art pixels of a canvas that layers or annotations were drawn on. JSON carries it as
/// <c>[width, height]</c>, and it is checked as it is read, so every <see cref="CanvasSize"/> is a real canvas.
/// </summary>
[JsonConverter(typeof(CanvasSizeJsonConverter))]
public sealed record CanvasSize
{
    /// <summary>A canvas <paramref name="width"/> by <paramref name="height"/> pixels, both positive.</summary>
    public CanvasSize(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Width = width;
        Height = height;
    }

    /// <summary>The width in pixels.</summary>
    public int Width { get; }

    /// <summary>The height in pixels.</summary>
    public int Height { get; }

    /// <summary>The size as <c>WxH</c>, the way refusals name it.</summary>
    public override string ToString() => $"{Width}x{Height}";

    /// <summary>Reads only a pair of positive sizes, so a size that would fail <see cref="CanvasSize"/> fails where it is read.</summary>
    private sealed class CanvasSizeJsonConverter : JsonConverter<CanvasSize>
    {
        // A null canvasSize is refused like any other bad shape, rather than read as a missing size.
        public override bool HandleNull => true;

        public override CanvasSize Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            int[]? pair = JsonSerializer.Deserialize<int[]>(ref reader, options);
            if (pair is not [int width, int height])
            {
                throw new JsonException("A canvasSize is [width, height].");
            }

            try
            {
                return new CanvasSize(width, height);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                throw new JsonException($"A canvasSize is positive, not [{width}, {height}].", ex);
            }
        }

        public override void Write(Utf8JsonWriter writer, CanvasSize value, JsonSerializerOptions options)
        {
            ArgumentNullException.ThrowIfNull(writer);
            ArgumentNullException.ThrowIfNull(value);
            writer.WriteStartArray();
            writer.WriteNumberValue(value.Width);
            writer.WriteNumberValue(value.Height);
            writer.WriteEndArray();
        }
    }
}
