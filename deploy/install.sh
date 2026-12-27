#!/usr/bin/env bash
# First-time setup (or upgrade) of the Uplink Core on a fresh Ubuntu 24.04 droplet. Run as root from the unzipped kit:
#
#   sudo bash deploy/install.sh                                   # test address: <your-ip>.sslip.io, no domain needed
#   sudo bash deploy/install.sh core.yourdomain.com               # your own (sub)domain, once its DNS points here
#   sudo bash deploy/install.sh core.yourdomain.com https://www.yourwebsite.com
#
# Running it again upgrades the Core and keeps your data and /etc/uplink-core.env (secrets, sheet, Discord).
set -euo pipefail
KIT="$(cd "$(dirname "$0")/.." && pwd)"

PUBLIC_IP="$(curl -4 -s --max-time 5 https://api.ipify.org || curl -4 -s --max-time 5 https://ifconfig.me || hostname -I | awk '{print $1}')"
HOST="${1:-${PUBLIC_IP//./-}.sslip.io}"
SITE="${2:-}"
echo "== Uplink Core for https://$HOST  (this droplet: $PUBLIC_IP)"

echo "== packages"
export DEBIAN_FRONTEND=noninteractive
apt-get update -q
if ! apt-get install -y -q aspnetcore-runtime-10.0; then
  echo "   .NET 10 not in this Ubuntu's feed - adding the Ubuntu .NET backports archive"
  apt-get install -y -q software-properties-common
  add-apt-repository -y ppa:dotnet/backports
  apt-get update -q
  apt-get install -y -q aspnetcore-runtime-10.0
fi
apt-get install -y -q debian-keyring debian-archive-keyring apt-transport-https curl ufw unzip zip
if ! command -v caddy >/dev/null; then
  curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' | gpg --dearmor -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
  curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' > /etc/apt/sources.list.d/caddy-stable.list
  apt-get update -q && apt-get install -y -q caddy
fi

echo "== service user and files"
id uplink >/dev/null 2>&1 || useradd --system --home /opt/uplink-core --shell /usr/sbin/nologin uplink
systemctl stop uplink-core 2>/dev/null || true
mkdir -p /opt/uplink-core/data/maps
find /opt/uplink-core -mindepth 1 -maxdepth 1 ! -name data -exec rm -rf {} +   # old program files; data stays
cp -r "$KIT/core/." /opt/uplink-core/
cp -r --update=none "$KIT/maps/." /opt/uplink-core/data/maps/
chown -R uplink:uplink /opt/uplink-core

if [ ! -f /etc/uplink-core.env ]; then
  sed -e "s#core.example.com#$HOST#" -e "s#CHANGE-ME#$(openssl rand -hex 32)#" -e "s#OVERLAY-KEY#$(openssl rand -hex 16)#" \
      -e "s#SHEET-SECRET#$(openssl rand -hex 24)#" "$KIT/deploy/uplink-core.env.example" > /etc/uplink-core.env
  [ -n "$SITE" ] && sed -i "s#^Core__WebsiteUrl=.*#Core__WebsiteUrl=$SITE#" /etc/uplink-core.env
  chmod 600 /etc/uplink-core.env
else
  # Upgrade: add settings that newer Cores know about, keep everything already set.
  for key in Core__OverlayKey Core__SheetsWebhookUrl Core__SheetsWebhookSecret Core__DiscordWebhookUrl Core__DiscordMention Core__DiscordSupportWebhookUrl Core__DiscordSupportMention Core__DiscordIndustryWebhookUrl Core__WebsiteUrl; do
    grep -q "^$key=" /etc/uplink-core.env || grep "^$key=" "$KIT/deploy/uplink-core.env.example" \
      | sed -e "s#OVERLAY-KEY#$(openssl rand -hex 16)#" -e "s#SHEET-SECRET#$(openssl rand -hex 24)#" >> /etc/uplink-core.env
  done
  HOST="$(grep '^Core__PublicHost=' /etc/uplink-core.env | cut -d= -f2)"
fi
cp "$KIT/deploy/uplink-core.service" /etc/systemd/system/
sed "s#core.example.com#$HOST#" "$KIT/deploy/Caddyfile" > /etc/caddy/Caddyfile

echo "== firewall: ssh, http(s), mqtt"
ufw allow OpenSSH && ufw allow 80/tcp && ufw allow 443/tcp && ufw allow 8883/tcp && ufw --force enable

systemctl daemon-reload
systemctl enable uplink-core
systemctl restart uplink-core
systemctl reload caddy 2>/dev/null || systemctl restart caddy
for i in $(seq 1 30); do curl -sf http://127.0.0.1:5080/api/health >/dev/null && break; sleep 1; done

FP="$(curl -s http://127.0.0.1:5080/api/core | sed -n 's/.*"fingerprint":"\([0-9a-fA-F]*\)".*/\1/p')"

# The racers' app is Interstellar Uplink from v2.0 (app/Interstellar-Uplink); older kits carry it as app/Co-Driver
# or app/Uplink.
APPSRC=""
[ -d "$KIT/app/Uplink" ] && APPSRC="$KIT/app/Uplink"
[ -d "$KIT/app/Co-Driver" ] && APPSRC="$KIT/app/Co-Driver"
[ -d "$KIT/app/Interstellar-Uplink" ] && APPSRC="$KIT/app/Interstellar-Uplink"
if [ -n "$APPSRC" ] && [ -n "$FP" ]; then
  echo "== Windows app download (Interstellar Uplink), set up for this server"
  command -v zip >/dev/null || apt-get install -y -q zip
  TMPAPP="$(mktemp -d)"
  cp -r "$APPSRC" "$TMPAPP/app"
  printf '[{"host":"%s","port":8883,"fingerprint":"%s","label":"Interstellar"}]\n' "$HOST" "$FP" > "$TMPAPP/app/Uplink.Cores.json"
  mkdir -p /opt/uplink-core/wwwroot/download
  DL=/opt/uplink-core/wwwroot/download
  rm -f "$DL/Interstellar-Uplink-win-x64.zip" "$DL/Co-Driver-win-x64.zip" "$DL/Uplink-win-x64.zip"
  # v2.0: the files go at the top of the zip. Racers' v1.x updaters read a zip that way (or with a Co-Driver folder),
  # find Co-Driver.exe - now the small launcher - copy everything in and restart it, which starts Uplink.exe.
  if [ -f "$TMPAPP/app/Uplink.exe" ]; then
    (cd "$TMPAPP/app" && zip -qr "$DL/Interstellar-Uplink-win-x64.zip" .)
  else
    # An older kit (Co-Driver.exe only): the zip as v1.x made it.
    mv "$TMPAPP/app" "$TMPAPP/Co-Driver" && (cd "$TMPAPP" && zip -qr "$DL/Interstellar-Uplink-win-x64.zip" Co-Driver)
  fi
  # What the app's Settings ▸ Updates checks: the version on offer, and the zip's SHA-256 so the app can check its download.
  ZIP="$DL/Interstellar-Uplink-win-x64.zip"
  SHA="$(sha256sum "$ZIP" | cut -d' ' -f1)"
  SIZE="$(stat -c %s "$ZIP")"
  if [ -f "$APPSRC/version.json" ]; then
    VER="$(sed -n 's/.*"version": *"\([^"]*\)".*/\1/p' "$APPSRC/version.json" | head -1)"
    BUILD="$(sed -n 's/.*"build": *\([0-9]*\).*/\1/p' "$APPSRC/version.json" | head -1)"
    COMMIT="$(sed -n 's/.*"commit": *"\([^"]*\)".*/\1/p' "$APPSRC/version.json" | head -1)"
  fi
  # v2.0: Uplink for Linux, from the same kit, set up for this same server (Windows and Linux racers race together).
  LINUXJSON=""
  if [ -d "$KIT/app-linux/Interstellar-Uplink" ]; then
    echo "== Linux app downloads (tar.gz and AppImage), set up for this server"
    TMPLX="$(mktemp -d)"
    cp -r "$KIT/app-linux/Interstellar-Uplink" "$TMPLX/Interstellar-Uplink"
    cp "$TMPAPP/app/Uplink.Cores.json" "$TMPLX/Interstellar-Uplink/Uplink.Cores.json" 2>/dev/null || cp "$TMPAPP/Co-Driver/Uplink.Cores.json" "$TMPLX/Interstellar-Uplink/Uplink.Cores.json"
    chmod +x "$TMPLX/Interstellar-Uplink/Uplink"
    rm -f "$DL/Interstellar-Uplink-linux-x64.tar.gz" "$DL/Interstellar-Uplink-linux-x64.AppImage"
    tar -C "$TMPLX" -czf "$DL/Interstellar-Uplink-linux-x64.tar.gz" Interstellar-Uplink
    LSHA="$(sha256sum "$DL/Interstellar-Uplink-linux-x64.tar.gz" | cut -d' ' -f1)"; LSIZE="$(stat -c %s "$DL/Interstellar-Uplink-linux-x64.tar.gz")"
    LINUXJSON=",\"linuxUrl\":\"/download/Interstellar-Uplink-linux-x64.tar.gz\",\"linuxSha256\":\"$LSHA\",\"linuxSize\":$LSIZE"
    if [ -x "$KIT/deploy/linux/appimagetool" ] || chmod +x "$KIT/deploy/linux/appimagetool" 2>/dev/null; then
      if bash "$KIT/deploy/linux/make-appimage.sh" "$TMPLX/Interstellar-Uplink" "$DL/Interstellar-Uplink-linux-x64.AppImage"; then
        ASHA="$(sha256sum "$DL/Interstellar-Uplink-linux-x64.AppImage" | cut -d' ' -f1)"; ASIZE="$(stat -c %s "$DL/Interstellar-Uplink-linux-x64.AppImage")"
        LINUXJSON="$LINUXJSON,\"appImageUrl\":\"/download/Interstellar-Uplink-linux-x64.AppImage\",\"appImageSha256\":\"$ASHA\",\"appImageSize\":$ASIZE"
      else
        echo "   (the AppImage couldn't be built; the tar.gz is offered)"
      fi
    fi
    rm -rf "$TMPLX"
    echo "   Linux downloads ready"
  fi
  printf '{"version":"%s","build":%s,"commit":"%s","url":"/download/Interstellar-Uplink-win-x64.zip","sha256":"%s","size":%s%s}\n' \
    "${VER:-dev}" "${BUILD:-0}" "${COMMIT:-}" "$SHA" "$SIZE" "$LINUXJSON" > /opt/uplink-core/wwwroot/download/version.json
  echo "   Interstellar Uplink ${VER:-dev} (build ${BUILD:-0}) offered to racers' Settings ▸ Updates"
  # Old links to the Co-Driver and Uplink downloads keep working.
  ln -f "$ZIP" "$DL/Co-Driver-win-x64.zip"
  ln -f "$ZIP" "$DL/Uplink-win-x64.zip"
  chown -R uplink:uplink /opt/uplink-core/wwwroot
  rm -rf "$TMPAPP"
fi
echo
echo "================================================================"
echo " Uplink Core is running"
echo "================================================================"
echo " Address (app, website, overlays):  https://$HOST"
echo " MQTT port:                         8883"
echo " Certificate fingerprint:           $FP"
echo
echo " Racers' page (Interstellar Uplink download + how to connect):  https://$HOST/"
echo " Overlay launcher:  https://$HOST/overlay/"
echo " Health check:      https://$HOST/api/health   (HTTPS can take a minute the first time)"
echo
FIRSTKEY=/opt/uplink-core/data/first-coordinator-key.txt
for i in $(seq 1 10); do [ -f "$FIRSTKEY" ] && break; sleep 1; done
if [ -f "$FIRSTKEY" ]; then
  echo " Your event coordinator key (Uplink ▸ Race Control ▸ Event coordinator ▸ Unlock - works once):"
  echo "    $(cat "$FIRSTKEY")"
  echo "    (to see it again later:  sudo cat $FIRSTKEY )"
  echo
fi
echo " Keep these private:"
echo "  Admin API key  (Wix Secrets Manager ▸ UPLINK_ADMIN_KEY):"
echo "    $(grep '^Core__AdminApiKey=' /etc/uplink-core.env | cut -d= -f2)"
echo "  Google Sheet secret  (Apps Script ▸ Script Properties ▸ UPLINK_SECRET):"
echo "    $(grep '^Core__SheetsWebhookSecret=' /etc/uplink-core.env | cut -d= -f2)"
echo "  Overlay key  (only in OBS, see docs):"
echo "    $(grep '^Core__OverlayKey=' /etc/uplink-core.env | cut -d= -f2)"
echo
echo " Settings: sudo nano /etc/uplink-core.env  then  sudo systemctl restart uplink-core"
echo " Self-test (a throwaway Core, your data untouched):  sudo bash $KIT/deploy/selftest.sh"
echo "================================================================"
