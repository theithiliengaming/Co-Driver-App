# Setting up the Interstellar Core and the website

> **v2.0:** the app is now **Interstellar Uplink**, for Windows and Linux. Where this page says Co-Driver for the app, read Uplink; Co-Driver is now Uplink's ground plugin (it makes routes). See `RELEASE-NOTES.md` ▸ v2.0.

About an hour, most of it waiting for DNS.

## 1. Create the DigitalOcean droplet

1. DigitalOcean ▸ **Create ▸ Droplets**.
2. Region: closest to most racers (for example New York or Toronto for North America).
3. Image: **Ubuntu 24.04 (LTS) x64**.
4. Size: **Basic ▸ Regular**, 2 GB RAM / 1 vCPU (1 GB works for a small group; resize later if needed).
5. Authentication: **SSH key** (add your PC's public key) — safer than a password.
6. Options: tick **Monitoring**; **Backups** are worth it (they hold your racers and the certificate).
7. Hostname: `uplink-core`. Create, then copy the droplet's **IPv4 address**.
8. **Networking ▸ Firewalls ▸ Create Firewall** named `uplink-core`, inbound rules: SSH (TCP 22),
   HTTP (TCP 80), HTTPS (TCP 443), and Custom TCP **8883**. Apply it to the `uplink-core` droplet.
   Leave outbound as is.

## 2. Point a subdomain at it (domain on Wix)

1. Wix account ▸ **Domains** ▸ the domain's **⋯ (Domain Actions)** ▸ **Manage DNS Records**.
2. In **A (Host)** click **+ Add Record**: Host Name `core`, Value = the droplet's IPv4. Save.
   (If the domain is only *pointed* to Wix, add the record at the company that hosts its DNS instead.)
3. Wait until `ping core.yourdomain.com` answers with the droplet's address (minutes, sometimes hours).

## 3. Install the Core

Copy this kit to the server and run the installer as root:

```bash
scp Uplink-kit.zip root@core.yourdomain.com:
ssh root@core.yourdomain.com
apt-get install -y unzip && unzip Uplink-kit.zip && cd Uplink-kit
sudo bash deploy/install.sh core.yourdomain.com https://www.yourwebsite.com
```

It installs the .NET runtime and Caddy, creates a locked-down `uplink` service user, opens ports
22, 80, 443 and 8883, starts the Core, and prints two things — **keep both**:

* **Admin API key** — goes into the Wix Secrets Manager (step 5). Never put it in page code.
* **Certificate fingerprint** — the Core's MQTT certificate. It is pinned by every racer.

Check it: `https://core.yourdomain.com/api/core` should show your label, host, port 8883 and fingerprint.

**Back up `/opt/uplink-core/data/`** (racers, lobbies, results, events, maps, and the certificate).
If the certificate is lost, every racer needs a new pairing string.

Settings live in `/etc/uplink-core.env`; after a change, `sudo systemctl restart uplink-core`.
Logs: `journalctl -u uplink-core -f`.

## 4. Point the app at your Core

GitHub ▸ the `uplink` repo ▸ **Settings ▸ Secrets and variables ▸ Actions ▸ Variables**: add
`UPLINK_CORE_HOST` = `core.yourdomain.com` and `UPLINK_CORE_FINGERPRINT` = the printed fingerprint
(`UPLINK_CORE_PORT` only if not 8883). The next Windows build points at your Core. (Alternatively edit
`src/Uplink.Panel/Uplink.Cores.json` by hand.)

### Old manual way

In `src/Uplink.Panel/Uplink.Cores.json`, set `host` to `core.yourdomain.com`, `port` to `8883` and
`fingerprint` to the printed fingerprint, then build the app. (Pairing strings carry the fingerprint as
well, so racers are protected even before this file is updated.)

## 5. Connect the Wix site

1. **Secrets**: Dashboard ▸ Developer Tools ▸ Secrets Manager ▸ add `UPLINK_ADMIN_KEY` = the admin key.
2. **Dev Mode** on. Create `backend/uplink.web.js` from `website/backend/uplink.web.js`; set `CORE` to
   `https://core.yourdomain.com`.
3. **Connect to Co-Driver page** (members only): add a text input `#rsiHandleInput`, a button
   `#getPairingButton`, texts `#pairingText` and `#statusText`, a button `#copyButton`; paste
   `website/pages/uplink-profile.js` as the page code. This is your equivalent of atmo.gg's
   "Connect to PathFinder".
4. **Results / Leaderboards / Events pages**: add the repeaters and dropdown named in
   `website/pages/results-and-leaderboards.js` and paste it as page code (set `CORE`).
5. **Live radar**: add an *Embed HTML* element, choose *Code*, paste `website/live-radar.html` (set
   `CORE`). It lists live, public lobbies and draws racers from above. This is the first pass; the full
   3D radar is on the roadmap.
6. Make sure your site's address is in `Core__CorsOrigins__0` in `/etc/uplink-core.env`.

## 5b. Google Sheet and stream overlays

Connect the results sheet in your Drive and set up the OBS overlays: `docs/STREAMING-AND-DATA.md`.
Upgrading an older install: add `Core__OverlayKey`, `Core__SheetsWebhookUrl` and
`Core__SheetsWebhookSecret` to `/etc/uplink-core.env` (see `deploy/uplink-core.env.example`), copy the new
`deploy/Caddyfile` to `/etc/caddy/Caddyfile` (it adds `/overlay/`), and `sudo systemctl reload caddy`.

## 6. Add tracks

Each track is a folder with a `map.json` (and any `.glb` models) in `/opt/uplink-core/data/maps/`.
PathFinder maps work as they are. After adding or changing one:

```bash
curl -X POST -H "X-Api-Key: <admin key>" https://core.yourdomain.com/api/admin/tracks/reload
```

Connected racers get the new list immediately. A track's **gates** are timed in file order; the last
gate is the finish line. A track with one gate is a sprint to that gate.

## 7. Create an event (optional)

```bash
curl -X POST https://core.yourdomain.com/api/admin/events -H "X-Api-Key: <admin key>" -H "Content-Type: application/json" \
  -d '{"name":"Nyx Opener","startsUtc":"2027-01-10T19:00:00Z","system":"Nyx","mapIds":["<track id>"]}'
```

Events show on the website's Events page.

## API reference

Public (no key): `GET /api/core`, `/api/tracks`, `/api/tracks/{id}`, `/api/tracks/{id}/package`,
`/api/events`, `/api/events/{id}`, `/api/results?limit=&eventId=&trackId=`, `/api/results/{raceId}`,
`/api/leaderboard/{trackId}?limit=&eventId=`, `/api/live`, `/api/live/{lobbyId}` (Server-Sent Events).

Admin (header `X-Api-Key`): `POST /api/admin/racers` `{rsiHandle, displayName, memberId}` → pairing
string; `GET /api/admin/racers`; `GET /api/admin/racers/by-member/{memberId}`;
`POST /api/admin/racers/{uuid}/rotate-key | enable | disable`; `GET /api/admin/online`;
`GET /api/admin/lobbies`; `GET|POST /api/admin/events`; `DELETE /api/admin/events/{id}`;
`GET /api/admin/results`; `POST /api/admin/results/{raceId}/visibility?isPublic=`;
`POST /api/admin/tracks/reload`.

Races are public on the website only when the lobby's host agreed (the app's "recordings may be shown
publicly" setting); staff can hide any result with the visibility call.

## Racers' downloads (v2.0)

The server's installer (`deploy/install.sh`) builds three downloads from the kit, each with this server's
`Uplink.Cores.json` inside, and lists them in `/download/version.json` for Settings ▸ Updates:

| File | For |
|---|---|
| `Interstellar-Uplink-win-x64.zip` | Windows 10/11. v1.x apps update themselves to it; `Co-Driver-win-x64.zip` and `Uplink-win-x64.zip` still work as links. |
| `Interstellar-Uplink-linux-x64.AppImage` | Linux (X11 or XWayland), one file. Built on the server with `appimagetool` from the kit. |
| `Interstellar-Uplink-linux-x64.tar.gz` | Linux, as a folder. |

The racers' page (`/`) shows the Windows button and an "On Linux" section with both Linux files.

