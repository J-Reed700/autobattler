import { useState } from "react";
import { Check, Copy, FileCode2, X } from "lucide-react";
import type { ExportBundleResponse } from "../types/studio";

interface ExportModalProps {
  result: ExportBundleResponse | null;
  onClose: () => void;
}

export function ExportModal({ result, onClose }: ExportModalProps) {
  const [copied, setCopied] = useState(false);
  if (!result) return null;

  const handleCopy = async () => {
    try {
      await navigator.clipboard.writeText(result.promptMarkdown);
      setCopied(true);
      window.setTimeout(() => setCopied(false), 1800);
    } catch {
      setCopied(false);
    }
  };

  return (
    <div className="modal-backdrop" role="dialog" aria-modal="true">
      <div className="modal-card">
        <div className="modal-header">
          <div className="modal-title-wrap">
            <FileCode2 size={16} />
            <h3>Feedback Bundle Exported — {result.batchId}</h3>
          </div>
          <button
            type="button"
            className="icon-btn"
            onClick={onClose}
            aria-label="Close modal"
          >
            <X size={15} />
          </button>
        </div>

        <div className="modal-body">
          <div className="export-paths">
            <div className="path-row">
              <span className="path-label">Bundle JSON:</span>
              <code className="mono">{result.bundlePath}</code>
            </div>
            <div className="path-row">
              <span className="path-label">Prompt File:</span>
              <code className="mono">{result.promptPath}</code>
            </div>
            {result.annotatedFiles.length > 0 && (
              <div className="path-row">
                <span className="path-label">
                  Annotated PNGs ({result.annotatedFiles.length}):
                </span>
                <div className="path-list mono">
                  {result.annotatedFiles.map((f) => (
                    <div key={f}>{f}</div>
                  ))}
                </div>
              </div>
            )}
            {result.cropFiles.length > 0 && (
              <div className="path-row">
                <span className="path-label">
                  8× Crops ({result.cropFiles.length}):
                </span>
                <div className="path-list mono">
                  {result.cropFiles.map((f) => (
                    <div key={f}>{f}</div>
                  ))}
                </div>
              </div>
            )}
          </div>

          <div className="prompt-preview-wrap">
            <div className="prompt-preview-header">
              <span>Agent Prompt Markdown</span>
              <button
                type="button"
                className="btn btn-primary btn-sm"
                onClick={() => void handleCopy()}
              >
                {copied ? <Check size={13} /> : <Copy size={13} />}
                <span>{copied ? "Copied!" : "Copy Prompt"}</span>
              </button>
            </div>
            <pre className="prompt-preview mono">{result.promptMarkdown}</pre>
          </div>
        </div>
      </div>
    </div>
  );
}
