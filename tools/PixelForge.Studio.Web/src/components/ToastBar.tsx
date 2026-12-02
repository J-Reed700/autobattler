import { AlertCircle, CheckCircle2, Info, X } from "lucide-react";

export interface ToastMessage {
  id: number;
  kind: "info" | "success" | "error";
  text: string;
}

interface ToastBarProps {
  toasts: ToastMessage[];
  onDismiss: (id: number) => void;
}

export function ToastBar({ toasts, onDismiss }: ToastBarProps) {
  if (toasts.length === 0) return null;
  return (
    <div className="toast-stack" aria-live="polite">
      {toasts.map((t) => (
        <div key={t.id} className={`toast toast-${t.kind}`}>
          <span className="toast-icon">
            {t.kind === "success" ? (
              <CheckCircle2 size={14} />
            ) : t.kind === "error" ? (
              <AlertCircle size={14} />
            ) : (
              <Info size={14} />
            )}
          </span>
          <span className="toast-text">{t.text}</span>
          <button
            type="button"
            className="toast-close"
            onClick={() => onDismiss(t.id)}
            aria-label="Dismiss notification"
          >
            <X size={12} />
          </button>
        </div>
      ))}
    </div>
  );
}
