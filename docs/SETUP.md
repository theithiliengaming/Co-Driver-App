# Setting up the Interstellar Core and the website

About an hour, most of it waiting for DNS.

## 1. Rent the server

Any Linux VPS with **Ubuntu 24.04**, 1–2 vCPU, 2 GB RAM, 20 GB disk is plenty for dozens of racers
(Hetzner CX22, DigitalOcean Basic, Vultr, OVH — roughly $5–15/month). Pick a region near most racers.

## 2. Point a domain at it

In your domain's DNS, add an **A record** such as `core.interstellaresports.com` → the VPS's IPv4 address.
(Use the subdomain you want; this guide calls it `core.yourdomain.com`.) Wait until
`ping core.yourdomain.com` answers with the VPS address.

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

In `src/Uplink.Panel/Uplink.Cores.json`, set `host` to `core.yourdomain.com`, `port` to `8883` and
`fingerprint` to the printed fingerprint, then build the app. (Pairing strings carry the fingerprint as
well, so racers are protected even before this file is updated.)

## 5. Connect the Wix site

1. **Secrets**: Dashboard ▸ Developer Tools ▸ Secrets Manager ▸ add `UPLINK_ADMIN_KEY` = the admin key.
2. **Dev Mode** on. Create `backend/uplink.web.js` from `website/backend/uplink.web.js`; set `CORE` to
   `https://core.yourdomain.com`.
3. **Connect to Uplink page** (members only): add a text input `#rsiHandleInput`, a button
   `#getPairingButton`, texts `#pairingText` and `#statusText`, a button `#copyButton`; paste
   `website/pages/uplink-profile.js` as the page code. This is your equivalent of atmo.gg's
   "Connect to PathFinder".
4. **Results / Leaderboards / Events pages**: add the repeaters and dropdown named in
   `website/pages/results-and-leaderboards.js` and paste it as page code (set `CORE`).
5. **Live radar**: add an *Embed HTML* element, choose *Code*, paste `website/live-radar.html` (set
   `CORE`). It lists live, public lobbies and draws racers from above. This is the first pass; the full
   3D radar is on the roadmap.
6. Make sure your site's address is in `Core__CorsOrigins__0` in `/etc/uplink-core.env`.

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
