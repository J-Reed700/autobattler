import type { WsStudioEvent } from "../types/studio";

export type WsConnectionStatus = "connecting" | "connected" | "disconnected";

export function connectStudioWs(
  onEvent: (event: WsStudioEvent) => void,
  onStatusChange: (status: WsConnectionStatus) => void
): () => void {
  let disposed = false;
  let ws: WebSocket | null = null;
  let reconnectTimer: number | null = null;
  let attempt = 0;

  const connect = () => {
    if (disposed) return;
    onStatusChange("connecting");
    const proto = window.location.protocol === "https:" ? "wss:" : "ws:";
    const url = `${proto}//${window.location.host}/ws/studio`;
    try {
      ws = new WebSocket(url);
    } catch {
      scheduleReconnect();
      return;
    }

    ws.onopen = () => {
      attempt = 0;
      onStatusChange("connected");
    };

    ws.onmessage = (ev) => {
      if (typeof ev.data !== "string") return;
      try {
        const parsed = JSON.parse(ev.data) as WsStudioEvent;
        onEvent(parsed);
      } catch {
        // Ignore malformed non-JSON messages
      }
    };

    ws.onclose = () => {
      ws = null;
      if (!disposed) {
        onStatusChange("disconnected");
        scheduleReconnect();
      }
    };

    ws.onerror = () => {
      ws?.close();
    };
  };

  const scheduleReconnect = () => {
    if (disposed || reconnectTimer !== null) return;
    const delay = Math.min(8000, 800 * Math.pow(1.5, attempt));
    attempt++;
    reconnectTimer = window.setTimeout(() => {
      reconnectTimer = null;
      connect();
    }, delay);
  };

  connect();

  return () => {
    disposed = true;
    if (reconnectTimer !== null) {
      window.clearTimeout(reconnectTimer);
    }
    ws?.close();
  };
}
