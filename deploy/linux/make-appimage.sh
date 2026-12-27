#!/bin/bash
# Builds Interstellar-Uplink-linux-x64.AppImage from an Uplink folder (CI, and the server's install.sh, which adds
# Uplink.Cores.json first so the AppImage knows the server). Usage: make-appimage.sh <Uplink folder> <out.AppImage>
# Needs appimagetool beside this script (the kit brings it); runs without FUSE.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
src="$1"; out="$2"
dir="$(mktemp -d)/Interstellar-Uplink.AppDir"
mkdir -p "$dir"
cp -a "$src" "$dir/Interstellar-Uplink"
cp "$here/AppRun" "$dir/AppRun"; chmod +x "$dir/AppRun"
cp "$here/interstellar-uplink.desktop" "$dir/"
cp "$here/interstellar-uplink.png" "$dir/interstellar-uplink.png"
chmod +x "$dir/Interstellar-Uplink/Uplink"
ARCH=x86_64 "$here/appimagetool" --appimage-extract-and-run --no-appstream "$dir" "$out" >/dev/null
chmod +x "$out"
rm -rf "$(dirname "$dir")"
echo "made $out ($(du -h "$out" | cut -f1))"
