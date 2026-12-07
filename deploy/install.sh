#!/usr/bin/env bash
# First-time setup of the Uplink Core on a fresh Ubuntu 24.04 VPS. Run as root from the unzipped kit:
#   sudo bash deploy/install.sh core.yourdomain.com https://www.yourwebsite.com
set -euo pipefail
HOST="${1:?usage: install.sh <core host name> <website url>}"
SITE="${2:?usage: install.sh <core host name> <website url>}"
KIT="$(cd "$(dirname "$0")/.." && pwd)"

echo "== packages"
apt-get update -q
apt-get install -y -q aspnetcore-runtime-10.0 debian-keyring debian-archive-keyring apt-transport-https curl ufw
if ! command -v caddy >/dev/null; then
  curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/gpg.key' | gpg --dearmor -o /usr/share/keyrings/caddy-stable-archive-keyring.gpg
  curl -1sLf 'https://dl.cloudsmith.io/public/caddy/stable/debian.deb.txt' > /etc/apt/sources.list.d/caddy-stable.list
  apt-get update -q && apt-get install -y -q caddy
fi

echo "== service user and files"
id uplink >/dev/null 2>&1 || useradd --system --home /opt/uplink-core --shell /usr/sbin/nologin uplink
mkdir -p /opt/uplink-core/data/maps
cp -r "$KIT/core/." /opt/uplink-core/
cp -rn "$KIT/maps/." /opt/uplink-core/data/maps/
chown -R uplink:uplink /opt/uplink-core

if [ ! -f /etc/uplink-core.env ]; then
  sed -e "s#core.example.com#$HOST#" -e "s#https://www.example.com#$SITE#" -e "s#CHANGE-ME#$(openssl rand -hex 32)#" -e "s#OVERLAY-KEY#$(openssl rand -hex 16)#" -e "s#SHEET-SECRET#$(openssl rand -hex 24)#" "$KIT/deploy/uplink-core.env.example" > /etc/uplink-core.env
  chmod 600 /etc/uplink-core.env
fi
cp "$KIT/deploy/uplink-core.service" /etc/systemd/system/
sed "s#core.example.com#$HOST#" "$KIT/deploy/Caddyfile" > /etc/caddy/Caddyfile

echo "== firewall: ssh, https, mqtt"
ufw allow OpenSSH && ufw allow 80/tcp && ufw allow 443/tcp && ufw allow 8883/tcp && ufw --force enable

systemctl daemon-reload
systemctl enable --now uplink-core
systemctl reload caddy || systemctl restart caddy
sleep 4
echo
echo "== done"
echo "Admin API key (put it in the Wix Secrets Manager as UPLINK_ADMIN_KEY):"
grep '^Core__AdminApiKey=' /etc/uplink-core.env | cut -d= -f2
echo "Google Sheet secret (Apps Script ▸ Project Settings ▸ Script Properties ▸ UPLINK_SECRET):"
grep '^Core__SheetsWebhookSecret=' /etc/uplink-core.env | cut -d= -f2
echo "Overlay key (only for OBS overlays that should skip the broadcast delay):"
grep '^Core__OverlayKey=' /etc/uplink-core.env | cut -d= -f2
echo "MQTT certificate fingerprint (goes into Uplink.Cores.json; pairing strings carry it too):"
curl -s http://127.0.0.1:5080/api/core; echo
