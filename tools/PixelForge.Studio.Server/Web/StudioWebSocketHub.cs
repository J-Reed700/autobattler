using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace PixelForge.Studio.Server.Web;

/// <summary>Manages active <c>/ws/studio</c> WebSocket clients with serialized per-socket sends.</summary>
public sealed class StudioWebSocketHub
{
    private readonly ConcurrentDictionary<Guid, SocketEntry> _sockets = new();

    /// <summary>Accepts and holds a WebSocket connection until the client disconnects.</summary>
    public async Task HandleConnectionAsync(WebSocket socket, object initialPayload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(socket);
        Guid id = Guid.NewGuid();
        SocketEntry entry = new(socket);

        try
        {
            byte[] helloBytes = SerializeMessage("connected", initialPayload);
            await SendLockedAsync(entry, helloBytes, cancellationToken).ConfigureAwait(false);
            _sockets[id] = entry;
            await ReceiveLoopAsync(socket, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is OperationCanceledException or WebSocketException or InvalidOperationException or ObjectDisposedException)
        {
            if (ex is not OperationCanceledException)
            {
                Console.Error.WriteLine($"WebSocket connection closed: {ex.Message}");
            }
        }
        finally
        {
            _sockets.TryRemove(id, out _);
            entry.MarkClosed();
        }
    }

    /// <summary>Broadcasts an event with <paramref name="type"/> and <paramref name="payload"/> to all connected clients.</summary>
    public async Task BroadcastAsync(string type, object payload, CancellationToken cancellationToken = default)
    {
        byte[] bytes = SerializeMessage(type, payload);
        foreach ((Guid id, SocketEntry entry) in _sockets)
        {
            if (entry.Socket.State != WebSocketState.Open || entry.IsClosed)
            {
                _sockets.TryRemove(id, out _);
                continue;
            }

            try
            {
                await SendLockedAsync(entry, bytes, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is WebSocketException or ObjectDisposedException or InvalidOperationException)
            {
                _sockets.TryRemove(id, out _);
            }
        }
    }

    private static async Task ReceiveLoopAsync(WebSocket socket, CancellationToken cancellationToken)
    {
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

    private static async Task SendLockedAsync(SocketEntry entry, byte[] bytes, CancellationToken cancellationToken)
    {
        await entry.SendLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!entry.IsClosed && entry.Socket.State == WebSocketState.Open)
            {
                await entry.Socket.SendAsync(bytes, WebSocketMessageType.Text, true, cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            entry.SendLock.Release();
        }
    }

    private static byte[] SerializeMessage(string type, object payload)
    {
        string json = JsonSerializer.Serialize(new { type, payload }, StudioJson.CamelCase);
        return Encoding.UTF8.GetBytes(json);
    }

    private sealed class SocketEntry(WebSocket socket)
    {
        private int _closed;

        public WebSocket Socket { get; } = socket;

        public SemaphoreSlim SendLock { get; } = new(1, 1);

        public bool IsClosed => Volatile.Read(ref _closed) == 1;

        public void MarkClosed() => Interlocked.Exchange(ref _closed, 1);
    }
}
