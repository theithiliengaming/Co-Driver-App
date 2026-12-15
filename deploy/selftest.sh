#!/usr/bin/env bash
# Runs the full end-to-end test on this server against a throwaway Core (own ports and data folder in /tmp),
# so your real Core, racers and results are not touched. Takes about a minute.
#   sudo bash deploy/selftest.sh
set -uo pipefail
KIT="$(cd "$(dirname "$0")/.." && pwd)"
WORK="$(mktemp -d /tmp/uplink-selftest.XXXX)"
mkdir -p "$WORK/data/maps" && cp -r "$KIT/maps/." "$WORK/data/maps/"

if ss -ltn 2>/dev/null | grep -qE ':(5090|18883) '; then
  echo "== ports 5090/18883 are taken - an earlier self-test's Core may still be running:"
  ss -ltnp | grep -E ':(5090|18883) '
  echo "   stop it with: kill <pid>   and run the self-test again"
  exit 1
fi

echo "== starting a test Core on ports 5090 (web) and 18883 (MQTT)"
( cd "$WORK" && Core__AdminApiKey=selftest-key Core__PublicHost=localhost Core__DataDirectory="$WORK/data" \
  Core__CertificatePath="$WORK/data/mqtt.pfx" Core__MqttTlsPort=18883 Urls=http://127.0.0.1:5090 \
  Core__SheetsWebhookUrl=http://127.0.0.1:5099/ Core__SheetsWebhookSecret=e2e-sheet-secret \
  Core__DiscordWebhookUrl=http://127.0.0.1:5099/discord \
  exec dotnet "$KIT/core/Uplink.Core.dll" > "$WORK/core.log" 2>&1 ) &
CORE=$!
# Whatever happens, the test Core stops with this script (it must not keep ports 5090/18883 for the next run).
trap 'kill $CORE 2>/dev/null; wait $CORE 2>/dev/null' EXIT
for i in $(seq 1 30); do curl -sf http://127.0.0.1:5090/api/health >/dev/null && break; sleep 1; done

dotnet "$KIT/tests/Uplink.EndToEnd.dll" http://127.0.0.1:5090/ selftest-key 127.0.0.1 18883 5099
RESULT=$?
kill $CORE 2>/dev/null; wait $CORE 2>/dev/null
if [ $RESULT -eq 0 ]; then rm -rf "$WORK"; echo "== self-test passed"; else echo "== self-test FAILED - log: $WORK/core.log"; fi
exit $RESULT
