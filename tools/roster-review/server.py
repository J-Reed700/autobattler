#!/usr/bin/env python3
"""
UnitForge Roster Review Server (pure Python 3 stdlib, zero external deps).

Serves a local pixel-perfect visual review & click-to-pin feedback web UI for all
141 Astral Breach units on http://localhost:5188 (default).

Usage:
    python3 tools/roster-review/server.py [--port 5188] [--render] [--no-render]
"""
from __future__ import annotations

import argparse
import json
import os
import re
import struct
import subprocess
import sys
import threading
import time
import urllib.parse
import zlib
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "art/unitforge/scripts"))
from pngread import load as load_png  # noqa: E402

FORGE_SH = ROOT / "art/unitforge/scripts/forge.sh"
UNITS_TXT = ROOT / "art/unitforge/units.txt"
UNITS_JSON = ROOT / "data/units.json"
OVERRIDES_DIR = ROOT / "art/unitforge/overrides"
BAKED_DIR = ROOT / "src/AstralBreach.Client/Assets/Units"
RENDER_DIR = ROOT / "art/unitforge/renders/review"
REVIEW_DIR = ROOT / "art/unitforge/reviews"
FEEDBACK_JSON = REVIEW_DIR / "feedback.json"
FEEDBACK_MD = REVIEW_DIR / "feedback.md"
HTML_FILE = Path(__file__).resolve().parent / "index.html"

TIERS = ("standard", "elite", "champion")
TILE_SIZE = 150
COLOSSAL_TILE_SIZE = 300
GUTTER = 2
RENDER_LOCK = threading.Lock()


def load_colossal_ids() -> set[str]:
    if not UNITS_JSON.exists():
        return set()
    data = json.loads(UNITS_JSON.read_text())
    entries = data if isinstance(data, list) else data.get("units", [])
    return {
        u["id"]
        for u in entries
        if isinstance(u, dict) and u.get("footprint") and u.get("footprint") != "Single"
    }


def write_png_rgba(path: Path, w: int, h: int, rows: list[bytes]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    raw = bytearray()
    for r in rows:
        raw.append(0)
        raw.extend(r)

    def chunk(tag: bytes, data: bytes) -> bytes:
        crc = zlib.crc32(tag + data) & 0xFFFFFFFF
        return struct.pack(">I", len(data)) + tag + data + struct.pack(">I", crc)

    ihdr = struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", ihdr) + chunk(b"IDAT", zlib.compress(bytes(raw), 6)) + chunk(b"IEND", b"")
    tmp = path.with_suffix(".tmp.png")
    tmp.write_bytes(png)
    tmp.replace(path)


def parse_units() -> list[dict]:
    units: list[dict] = []
    if not UNITS_TXT.exists():
        return units
    colossal_ids = load_colossal_ids()
    for raw in UNITS_TXT.read_text().splitlines():
        line = raw.strip()
        if not line or line.startswith("#"):
            continue
        parts = line.split(":")
        if len(parts) < 2:
            continue
        uid = parts[1]
        units.append({
            "id": uid,
            "spec": line,
            "faction": infer_faction(uid),
            "isColossal": uid in colossal_ids,
            "hasOverride": (OVERRIDES_DIR / f"{uid}.pfo.json").exists(),
            "hasOriginal": (BAKED_DIR / f"{uid}_champion.png").exists(),
        })
    return units


def infer_faction(uid: str) -> str:
    if uid.startswith("boss_"):
        return "boss"
    if uid.startswith("commander_"):
        return "commander"
    if uid.startswith("enemy_"):
        return "enemy"
    for prefix in ("forge_", "chrono_", "aegis_", "eclipse_", "kinetic_", "ossuary_", "void_", "neutral_", "nether_"):
        if uid.startswith(prefix):
            return prefix.rstrip("_")
    return "core"


def slice_ladder_png(ladder_path: Path, unit_ids: list[str], tile_size: int = TILE_SIZE) -> None:
    w, h, rows = load_png(str(ladder_path))
    step = tile_size + GUTTER
    for row_idx, uid in enumerate(unit_ids):
        y0 = row_idx * step
        if y0 + tile_size > h:
            break
        for col_idx, tier in enumerate(TIERS):
            x0 = col_idx * step
            if x0 + tile_size > w:
                break
            tile_rows = [bytes(rows[y][x0 * 4:(x0 + tile_size) * 4]) for y in range(y0, y0 + tile_size)]
            write_png_rgba(RENDER_DIR / f"{uid}_{tier}.png", tile_size, tile_size, tile_rows)


def render_specs(specs: list[tuple[str, str]], use_overrides: bool = False) -> None:
    if not specs:
        return
    colossal_ids = load_colossal_ids()
    normal_specs = [(uid, s) for uid, s in specs if uid not in colossal_ids]
    colossal_specs = [(uid, s) for uid, s in specs if uid in colossal_ids]
    with RENDER_LOCK:
        RENDER_DIR.mkdir(parents=True, exist_ok=True)
        env = os.environ.copy()
        if not use_overrides:
            env["UNITFORGE_NO_OVERRIDES"] = "1"
        else:
            env.pop("UNITFORGE_NO_OVERRIDES", None)
        for group, tile_size, chunk_size in (
            (normal_specs, TILE_SIZE, 36),
            (colossal_specs, COLOSSAL_TILE_SIZE, 6),
        ):
            for i in range(0, len(group), chunk_size):
                batch = group[i:i + chunk_size]
                ladder_tmp = RENDER_DIR / f"_ladder_batch_{tile_size}_{i}.png"
                cmd = [str(FORGE_SH), str(ladder_tmp), str(tile_size), "1", "ladder", *[s for _, s in batch]]
                proc = subprocess.run(cmd, cwd=str(ROOT), env=env, capture_output=True, text=True)
                if proc.returncode != 0:
                    raise RuntimeError(f"forge.sh failed:\n{proc.stderr}\n{proc.stdout}")
                slice_ladder_png(ladder_tmp, [uid for uid, _ in batch], tile_size=tile_size)
                ladder_tmp.unlink(missing_ok=True)


def compute_diff_pct(uid: str) -> float | None:
    cur_p = RENDER_DIR / f"{uid}_champion.png"
    orig_p = BAKED_DIR / f"{uid}_champion.png"
    if not cur_p.exists() or not orig_p.exists():
        return None
    try:
        cw, ch, crows = load_png(str(cur_p))
        ow, oh, orows = load_png(str(orig_p))
        if (cw, ch) != (ow, oh):
            return 100.0
        diff = 0
        total = cw * ch
        for y in range(ch):
            cr, orr = crows[y], orows[y]
            if cr == orr:
                continue
            for x in range(0, cw * 4, 4):
                if cr[x:x + 4] != orr[x:x + 4]:
                    diff += 1
        return round((diff * 100.0) / total, 2)
    except Exception:
        return None


def region_hint(x: int, y: int) -> str:
    if y < 48:
        v = "top/head"
    elif y < 80:
        v = "upper-torso/chest"
    elif y < 105:
        v = "waist/belt"
    else:
        v = "legs/feet"
    if x < 52:
        h = "screen-left"
    elif x > 98:
        h = "screen-right"
    else:
        h = "center"
    return f"{v}, {h}"


def load_feedback() -> dict:
    if not FEEDBACK_JSON.exists():
        return {"version": 1, "updatedAt": None, "units": {}}
    raw = FEEDBACK_JSON.read_text(encoding="utf-8")
    try:
        data = json.loads(raw)
    except json.JSONDecodeError as exc:
        raise ValueError(f"Corrupt feedback file '{FEEDBACK_JSON}': {exc}") from exc
    if not isinstance(data, dict) or not isinstance(data.get("units"), dict):
        raise ValueError(f"Corrupt feedback file '{FEEDBACK_JSON}': expected JSON object with a 'units' object.")
    return data


def save_feedback(data: dict) -> dict:
    REVIEW_DIR.mkdir(parents=True, exist_ok=True)
    data["version"] = 1
    data["updatedAt"] = time.strftime("%Y-%m-%dT%H:%M:%S")
    FEEDBACK_JSON.write_text(json.dumps(data, indent=2) + "\n")
    write_feedback_markdown(data)
    return data


def write_feedback_markdown(data: dict) -> None:
    units = data.get("units", {})
    flagged = []
    approved = []
    for uid, entry in sorted(units.items()):
        status = entry.get("status", "unreviewed")
        pins = entry.get("pins", [])
        note = (entry.get("note") or "").strip()
        if status == "flagged" or pins or note:
            flagged.append((uid, entry))
        elif status == "approved":
            approved.append(uid)

    lines = [
        "# UnitForge Roster Review Feedback",
        "",
        f"- **Updated:** {data.get('updatedAt')}",
        f"- **Flagged / With Notes:** {len(flagged)}",
        f"- **Approved:** {len(approved)}",
        "",
    ]
    if not flagged:
        lines.append("_No units flagged yet._")
    else:
        lines.append("## Flagged Units & Pixel Pins")
        lines.append("")
        for uid, entry in flagged:
            status = entry.get("status", "unreviewed").upper()
            lines.append(f"### `{uid}` ({status})")
            note = (entry.get("note") or "").strip()
            if note:
                lines.append(f"- **Unit note:** {note}")
            for idx, pin in enumerate(entry.get("pins", []), 1):
                tier = pin.get("tier", "champion")
                px, py = int(pin.get("x", 0)), int(pin.get("y", 0))
                text = (pin.get("text") or "").strip()
                tags = pin.get("tags") or []
                tag_str = f" [{', '.join(tags)}]" if tags else ""
                lines.append(
                    f"- **Pin #{idx}** (`{tier}` @ `x={px}, y={py}` — {region_hint(px, py)}){tag_str}: {text}"
                )
            lines.append("")
    FEEDBACK_MD.write_text("\n".join(lines) + "\n")


class ReviewAppState:
    def __init__(self, only_ids: list[str] | None = None) -> None:
        all_units = parse_units()
        if only_ids is not None:
            by_id = {u["id"]: u for u in all_units}
            unknown = [uid for uid in only_ids if uid not in by_id]
            if unknown:
                raise ValueError(f"Unknown unit id(s) passed to --only: {', '.join(unknown)}")
            self.units = [by_id[uid] for uid in only_ids]
        else:
            self.units = all_units
        self.spec_by_id = {u["id"]: u["spec"] for u in self.units}
        self.diff_cache: dict[str, float | None] = {}
        self.render_version: dict[str, int] = {}

    def ensure_renders(self, force: bool = False) -> None:
        missing = []
        for u in self.units:
            uid = u["id"]
            if force or not all((RENDER_DIR / f"{uid}_{t}.png").exists() for t in TIERS):
                missing.append((uid, u["spec"]))
        if missing:
            print(f"[roster-review] Rendering {len(missing)} unit(s) (3 tiers each)...", flush=True)
            t0 = time.time()
            render_specs(missing)
            print(f"[roster-review] Rendered {len(missing)} unit(s) in {time.time() - t0:.1f}s.", flush=True)
            for uid, _ in missing:
                self.diff_cache[uid] = compute_diff_pct(uid)
                self.render_version[uid] = self.render_version.get(uid, 0) + 1
        for u in self.units:
            uid = u["id"]
            if uid not in self.diff_cache:
                self.diff_cache[uid] = compute_diff_pct(uid)

    def version_for(self, uid: str) -> int:
        mtime = 0
        for tier in TIERS:
            p = RENDER_DIR / f"{uid}_{tier}.png"
            if p.exists():
                mtime = max(mtime, int(p.stat().st_mtime))
        return max(mtime, self.render_version.get(uid, 1))

    def rerender_one(self, uid: str) -> bool:
        spec = self.spec_by_id.get(uid)
        if not spec:
            return False
        render_specs([(uid, spec)])
        self.diff_cache[uid] = compute_diff_pct(uid)
        self.render_version[uid] = max(self.version_for(uid), self.render_version.get(uid, 0)) + 1
        return True


STATE: ReviewAppState = ReviewAppState()


class Handler(BaseHTTPRequestHandler):
    def log_message(self, fmt: str, *args) -> None:
        pass

    def _send_json(self, obj, code: int = 200) -> None:
        body = json.dumps(obj).encode("utf-8")
        self.send_response(code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Cache-Control", "no-store")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def _send_bytes(self, data: bytes, ctype: str, code: int = 200, cache: str = "no-store") -> None:
        self.send_response(code)
        self.send_header("Content-Type", ctype)
        self.send_header("Cache-Control", cache)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def do_GET(self) -> None:
        parsed = urllib.parse.urlparse(self.path)
        path = parsed.path

        if path in ("/", "/index.html"):
            self._send_bytes(HTML_FILE.read_bytes(), "text/html; charset=utf-8")
            return

        if path == "/api/roster":
            items = []
            for u in STATE.units:
                uid = u["id"]
                items.append({
                    **u,
                    "diffPct": STATE.diff_cache.get(uid),
                    "v": STATE.version_for(uid),
                })
            self._send_json({
                "total": len(items),
                "feedbackFile": str(FEEDBACK_JSON),
                "feedbackMd": str(FEEDBACK_MD),
                "units": items,
            })
            return

        if path == "/api/feedback":
            self._send_json(load_feedback())
            return

        m = re.fullmatch(r"/img/(current|original)/([a-z0-9_]+)/(standard|elite|champion)\.png", path)
        if m:
            kind, uid, tier = m.groups()
            target = (RENDER_DIR if kind == "current" else BAKED_DIR) / f"{uid}_{tier}.png"
            if not target.exists():
                self.send_error(404, "Image not found")
                return
            self._send_bytes(target.read_bytes(), "image/png", cache="no-store")
            return

        self.send_error(404, "Not found")

    def do_POST(self) -> None:
        parsed = urllib.parse.urlparse(self.path)
        path = parsed.path
        length = int(self.headers.get("Content-Length", "0"))
        body = self.rfile.read(length) if length > 0 else b"{}"

        if path == "/api/feedback":
            try:
                payload = json.loads(body.decode("utf-8"))
                saved = save_feedback(payload)
                self._send_json({"ok": True, "updatedAt": saved["updatedAt"]})
            except Exception as exc:
                self._send_json({"ok": False, "error": str(exc)}, code=400)
            return

        m = re.fullmatch(r"/api/rerender/([a-z0-9_]+)", path)
        if m:
            uid = m.group(1)
            try:
                ok = STATE.rerender_one(uid)
                if not ok:
                    self._send_json({"ok": False, "error": "Unknown unit"}, code=404)
                    return
                self._send_json({
                    "ok": True,
                    "id": uid,
                    "diffPct": STATE.diff_cache.get(uid),
                    "v": STATE.version_for(uid),
                })
            except Exception as exc:
                self._send_json({"ok": False, "error": str(exc)}, code=500)
            return

        if path == "/api/rerender_all":
            try:
                STATE.ensure_renders(force=True)
                self._send_json({"ok": True})
            except Exception as exc:
                self._send_json({"ok": False, "error": str(exc)}, code=500)
            return

        self.send_error(404, "Not found")


def main() -> None:
    global STATE
    parser = argparse.ArgumentParser(description="UnitForge Roster Review Server")
    parser.add_argument("--port", type=int, default=5188)
    parser.add_argument("--render", action="store_true", help="Force re-render selected units before serving")
    parser.add_argument("--no-render", action="store_true", help="Skip missing render check on startup")
    parser.add_argument("--render-only", action="store_true", help="Render all missing/forced units and exit")
    parser.add_argument(
        "--only",
        action="append",
        default=None,
        help="Comma-separated unit IDs (repeatable) to restrict the reviewer to only those units",
    )
    args = parser.parse_args()

    only_ids: list[str] | None = None
    if args.only:
        seen: set[str] = set()
        only_ids = []
        for group in args.only:
            for item in group.split(","):
                uid = item.strip()
                if uid and uid not in seen:
                    seen.add(uid)
                    only_ids.append(uid)
        if not only_ids:
            parser.error("--only requires at least one non-empty unit id")

    STATE = ReviewAppState(only_ids=only_ids)

    if not args.no_render:
        STATE.ensure_renders(force=args.render)
    else:
        for u in STATE.units:
            STATE.diff_cache[u["id"]] = compute_diff_pct(u["id"])
    if args.render_only:
        return

    try:
        server = ThreadingHTTPServer(("127.0.0.1", args.port), Handler)
    except OSError as exc:
        print(
            f"[roster-review] Port {args.port} is already in use ({exc}). "
            f"Open http://127.0.0.1:{args.port} or pass --port {args.port + 1}.",
            file=sys.stderr,
        )
        sys.exit(1)
    print(f"[roster-review] Serving {len(STATE.units)} units at http://127.0.0.1:{args.port}", flush=True)
    print(f"[roster-review] Feedback saves live to {FEEDBACK_JSON}", flush=True)
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()


if __name__ == "__main__":
    main()
