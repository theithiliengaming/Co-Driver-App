#!/usr/bin/env bash
# Puts the Core's address into every website file, so they can be pasted into Wix as they are.
#   bash tools/set-core-url.sh https://164-90-1-2.sslip.io
set -euo pipefail
URL="${1:?usage: set-core-url.sh https://your-core-address}"
URL="${URL%/}"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
grep -rlE "const CORE = '[^']*'" "$ROOT/website" | while read -r f; do
  sed -i -E "s#const CORE = '[^']*'#const CORE = '$URL'#" "$f"
  echo "  $f"
done
