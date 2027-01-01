#!/usr/bin/env bash
# Rebuild the WebGL playtest build and package it into a zip ready to send.
#
# Usage:
#   ./build-web.sh              Rebuild from the current project and write build/RogueBoard-web.zip
#   ./build-web.sh 0.19.0       Same, but write build/RogueBoard-web-version-0.19.0.zip
#   ./build-web.sh --zip-only   Repackage the existing build/web folder without rebuilding
#
# The Unity Editor must be closed before rebuilding (save your work first).
# If the Editor is open, this script stops safely and tells you to close it.

set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)"
BUILD_DIR="$PROJECT_DIR/build/web"
LOG_FILE="$PROJECT_DIR/build/outputs/logs/webgl-build.log"

usage() {
  sed -n '2,10p' "${BASH_SOURCE[0]}" | sed 's/^# \{0,1\}//'
}

ZIP_ONLY=0
VERSION=""

for arg in "$@"; do
  case "$arg" in
    --zip-only)
      ZIP_ONLY=1
      ;;
    -h|--help)
      usage
      exit 0
      ;;
    -*)
      echo "Unknown option: $arg" >&2
      echo >&2
      usage >&2
      exit 2
      ;;
    *)
      if [ -n "$VERSION" ]; then
        echo "Only one version label can be given." >&2
        exit 2
      fi
      VERSION="$arg"
      ;;
  esac
done

# Inside the Flatpak sandbox Unity must be launched on the host so it can use
# the installed license. On a normal host terminal it runs directly.
USE_HOST=0
if [ -f /.flatpak-info ] && command -v flatpak-spawn >/dev/null 2>&1; then
  USE_HOST=1
fi

host_run() {
  if [ "$USE_HOST" = 1 ]; then
    flatpak-spawn --host "$@"
  else
    "$@"
  fi
}

if [ "$ZIP_ONLY" = 0 ]; then
  if [ ! -f "$PROJECT_DIR/Assets/Editor/BuildWebGL.cs" ]; then
    echo "ERROR: Assets/Editor/BuildWebGL.cs was not found in $PROJECT_DIR" >&2
    exit 1
  fi

  editor_running=0
  if host_run pgrep -f '^/.*/Editor/Unity( |$)' >/dev/null 2>&1; then
    editor_running=1
  fi

  if [ "$editor_running" = 1 ]; then
    echo "ERROR: Unity Editor is running." >&2
    echo "Save your changes, close Unity Editor, then run this script again." >&2
    exit 1
  fi

  if [ -e "$PROJECT_DIR/Temp/UnityLockfile" ]; then
    echo "Removing stale Temp/UnityLockfile (no Unity Editor process is running)..."
    rm -f "$PROJECT_DIR/Temp/UnityLockfile"
  fi

  if [ -n "${UNITY_BIN:-}" ]; then
    UNITY="$UNITY_BIN"
  elif [ -x "$HOME/.local/bin/unity" ]; then
    UNITY="$HOME/.local/bin/unity"
  elif [ -x "/home/cyan/.local/bin/unity" ]; then
    UNITY="/home/cyan/.local/bin/unity"
  elif command -v unity >/dev/null 2>&1; then
    UNITY="$(command -v unity)"
  else
    echo "ERROR: Could not find the Unity CLI wrapper (unity)." >&2
    echo "Set UNITY_BIN=/path/to/unity and try again." >&2
    exit 1
  fi

  if ! host_run test -x "$UNITY"; then
    echo "ERROR: Unity CLI is not executable: $UNITY" >&2
    exit 1
  fi

  mkdir -p "$(dirname "$LOG_FILE")"

  echo "==> Building WebGL (this usually takes 1-4 minutes)..."
  echo "    Unity: $UNITY"
  echo "    Log:   $LOG_FILE"

  status=0
  host_run "$UNITY" build \
    --target WebGL \
    --execute-method BuildWebGL.Build \
    --output "$BUILD_DIR" \
    --log-file "$LOG_FILE" \
    --no-tail "$PROJECT_DIR" || status=$?

  if [ "$status" -ne 0 ]; then
    echo "ERROR: WebGL build failed (exit code $status)." >&2
    if [ -f "$LOG_FILE" ]; then
      echo "--- Last lines of build log ---" >&2
      tail -n 25 "$LOG_FILE" >&2 || true
    fi
    exit "$status"
  fi

  if [ ! -f "$BUILD_DIR/index.html" ]; then
    echo "ERROR: Build reported success but $BUILD_DIR/index.html is missing." >&2
    exit 1
  fi
  if ! grep -q '\[BuildWebGL\] Result: Succeeded' "$LOG_FILE"; then
    echo "ERROR: Build did not report success. See $LOG_FILE" >&2
    tail -n 25 "$LOG_FILE" >&2 || true
    exit 1
  fi
  echo "==> Build succeeded."
else
  if [ ! -f "$BUILD_DIR/index.html" ]; then
    echo "ERROR: No existing build found at $BUILD_DIR/index.html" >&2
    echo "Run ./build-web.sh without --zip-only first." >&2
    exit 1
  fi
fi

# Remove Python cache folders that can appear when play.py is tested locally.
rm -rf "$BUILD_DIR/__pycache__"

# Make sure the launchers stay executable on macOS/Linux.
chmod +x "$BUILD_DIR/play.py" "$BUILD_DIR/Start Game.command" "$BUILD_DIR/Start Game.sh"

if [ -n "$VERSION" ]; then
  # Keep filenames safe for any OS / upload form.
  SAFE_VERSION="$(printf '%s' "$VERSION" | sed 's/[^A-Za-z0-9._-]/_/g')"
  OUT_ZIP="$PROJECT_DIR/build/RogueBoard-web-version-$SAFE_VERSION.zip"
else
  OUT_ZIP="$PROJECT_DIR/build/RogueBoard-web.zip"
fi

echo "==> Packaging $OUT_ZIP ..."

python3 - "$BUILD_DIR" "$OUT_ZIP" <<'PY'
import hashlib
import os
import sys
import zipfile

build_dir, out_zip = sys.argv[1], sys.argv[2]

files = [
    "index.html",
    "HOW TO PLAY.txt",
    "play.py",
    "play.ps1",
    "Start Game.bat",
    "Start Game.command",
    "Start Game.sh",
]
required = files + ["Build"]
optional = ["unity-build.provenance.json"]

for name in required:
    if not os.path.exists(os.path.join(build_dir, name)):
        sys.exit("ERROR: Missing from build/web: " + name)

executables = {"play.py", "Start Game.command", "Start Game.sh"}

def add_file(zf, rel_path):
    full_path = os.path.join(build_dir, rel_path)
    arcname = rel_path.replace(os.sep, "/")
    info = zipfile.ZipInfo.from_file(full_path, arcname)
    info.compress_type = zipfile.ZIP_DEFLATED
    # Explicit Unix permissions so .command/.sh stay executable after unzip.
    mode = 0o100755 if arcname in executables else 0o100644
    info.external_attr = (mode & 0xFFFF) << 16
    with open(full_path, "rb") as handle:
        zf.writestr(info, handle.read())

tmp_zip = out_zip + ".tmp"
try:
    with zipfile.ZipFile(tmp_zip, "w", compression=zipfile.ZIP_DEFLATED, compresslevel=9) as zf:
        # Directory entry for Build/
        dir_info = zipfile.ZipInfo("Build/")
        dir_info.external_attr = (0o040755 << 16) | 0x10
        dir_info.compress_type = zipfile.ZIP_STORED
        zf.writestr(dir_info, b"")

        for name in files:
            add_file(zf, name)

        for name in optional:
            if os.path.isfile(os.path.join(build_dir, name)):
                add_file(zf, name)

        build_subdir = "Build"
        for root, dirs, filenames in os.walk(os.path.join(build_dir, build_subdir)):
            dirs[:] = sorted(d for d in dirs if d != "__pycache__")
            for filename in sorted(filenames):
                if filename.startswith("."):
                    continue
                rel = os.path.relpath(os.path.join(root, filename), build_dir)
                add_file(zf, rel)

    os.replace(tmp_zip, out_zip)
except Exception:
    try:
        os.remove(tmp_zip)
    except OSError:
        pass
    raise

size = os.path.getsize(out_zip)
digest = hashlib.sha256()
with open(out_zip, "rb") as handle:
    for chunk in iter(lambda: handle.read(1024 * 1024), b""):
        digest.update(chunk)

print("")
print("  Ready to send: " + out_zip)
print("  Size:          %.1f MB" % (size / (1024.0 * 1024.0)))
print("  SHA-256:       " + digest.hexdigest())
print("")
PY
