#!/usr/bin/env bash
# Builds Uplink-kit.zip: everything the server needs (Core, self-test, installer, tracks) plus the website code and docs.
#   bash tools/make-kit.sh [extra dotnet arguments]     e.g. the offline-reference flags used in the sandbox
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$ROOT/out/Uplink-kit"
rm -rf "$ROOT/out" && mkdir -p "$OUT"
dotnet publish "$ROOT/src/Uplink.Core/Uplink.Core.csproj" -c Release -o "$OUT/core" "$@"
dotnet publish "$ROOT/tests/Uplink.EndToEnd/Uplink.EndToEnd.csproj" -c Release -o "$OUT/tests" "$@"
find "$OUT" \( -name '*.pdb' -o -name 'web.config' -o -name '*.gz' -o -name '*.br' \) -delete
cp -r "$ROOT/deploy" "$ROOT/maps" "$ROOT/website" "$ROOT/docs" "$OUT/"
cp "$ROOT/README.md" "$OUT/"
if [ -n "${APP_DIR:-}" ]; then   # the Windows app, without debug symbols or the CI smoke test's log
  mkdir -p "$OUT/app" && cp -r "$APP_DIR" "$OUT/app/Interstellar-Uplink"
  find "$OUT/app" \( -name '*.pdb' -o -name '*.log' \) -delete
fi
if [ -n "${APP_LINUX_DIR:-}" ]; then   # v2.0: Uplink for Linux, the same way
  mkdir -p "$OUT/app-linux" && cp -r "$APP_LINUX_DIR" "$OUT/app-linux/Interstellar-Uplink"
  find "$OUT/app-linux" \( -name '*.pdb' -o -name '*.log' \) -delete
fi
(cd "$ROOT/out" && zip -qr Uplink-kit.zip Uplink-kit)
echo "built $ROOT/out/Uplink-kit.zip ($(du -h "$ROOT/out/Uplink-kit.zip" | cut -f1))"
