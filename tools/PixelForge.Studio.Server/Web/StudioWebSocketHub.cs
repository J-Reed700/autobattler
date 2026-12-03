using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace PixelForge.Studio.Server.Web;

/// <summary>Manages active <c>/ws/studio</c> WebSocket clients and broadcasts JSON events.</summary>
public sealed class StudioWebSocketHub
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly ConcurrentDictionary<Guid, WebSocket> _sockets = new();

    /// <summary>Accepts and holds a WebSocket connection until the client disconnects.</summary>
    public async Task HandleConnectionAsync(WebSocket socket, object initialPayload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(socket);
        Guid id = Guid.NewGuid();
        _sockets[id] = socket;

        try
        {
            await SendToSocketAsync(socket, "connected", initialPayload, cancellationToken).ConfigureAwait(false);
            byte[] buffer = new byte[4096];
            while (socket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                WebSocketReceiveResult result = await socket.ReceiveAsync(buffer, cancellationToken).ConfigureAwait(false);
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", cancellationToken).ConfigureAwait(false);
                    break;
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (WebSocketException)
        {
        }
        finally
        {
            _sockets.TryRemove(id, out _);
        }
    }

    /// <summary>Broadcasts an event with <paramref name="type"/> and <paramref name="payload"/> to all connected clients.</summary>
    public async Task BroadcastAsync(string type, object payload, CancellationToken cancellationToken = default)
    {
        byte[] bytes = SerializeMessage(type, payload);
        foreach ((Guid id, WebSocket socket) in _sockets)
        {
            if (socket.State != WebSocketState.Open)
            {
                _sockets.TryRemove(id, out _);
                continue;
            }

            try
            {
                await socket.SendAsync(bytes, WebSocketMessageType.Text, true, cancellationToken).ConfigureAwait(false);
            }
            catch (WebSocketException)
            {
                _sockets.TryRemove(id, out _);
            }
            catch (ObjectDisposedException)
            {
                _sockets.TryRemove(id, out _);
            }
        }
    }

    private static async Task SendToSocketAsync(WebSocket socket, string type, object payload, CancellationToken cancellationToken)
    {
        byte[] bytes = SerializeMessage(type, payload);
        await socket.SendAsync(bytes, WebSocketMessageType.Text, true, cancellationToken).ConfigureAwait(false);
    }

    private static byte[] SerializeMessage(string type, object payload)
    {
        string json = JsonSerializer.Serialize(new { type, payload }, JsonOptions);
        return Encoding.UTF8.GetBytes(json);
    }
}
