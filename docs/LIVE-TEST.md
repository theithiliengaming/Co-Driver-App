# Live test: DigitalOcean server, Wix page, Google Sheet, Discord, OBS

> **v2.0:** the app is now **Interstellar Uplink**, for Windows and Linux. Where this page says Co-Driver for the app, read Uplink; Co-Driver is now Uplink's ground plugin (it makes routes). See `RELEASE-NOTES.md` ▸ v2.0.

About an hour.

## 1. Create the droplet (DigitalOcean)

1. DigitalOcean ▸ **Create ▸ Droplets**.
2. **Region**: closest to most racers (New York or Toronto for North America).
3. **Image**: Ubuntu **24.04 (LTS) x64**.
4. **Size**: Basic ▸ Regular ▸ **2 GB / 1 CPU** (about $12/month; 1 GB works for a small test).
5. **Authentication**: **Password** (simplest from Windows) — pick a long one and keep it in your password manager.
   An SSH key is safer if you already use one.
6. Tick **Monitoring**. **Backups** are worth turning on before the first real event.
7. **Hostname**: `uplink-core`. **Create Droplet**, then copy its **IPv4 address** (for example `164.90.1.2`).

No firewall setup is needed: the installer turns on the server's own firewall (ports 22, 80, 443, 8883).

## 2. Get the kit

On GitHub: **theithiliengaming/Interstellar-Uplink ▸ Actions ▸ app-windows ▸ the newest green run ▸ Artifacts ▸ Uplink-kit**
(download it to your PC and unzip once: inside is `Uplink-kit.zip`). It holds the server, the installer, the
self-test, the tracks, the website code and the Windows app.

For a permanent download link instead: **Releases ▸ Draft a new release ▸ tag `v0.1.0-test` ▸ Publish**; the
build attaches `Uplink-kit.zip` to the release a few minutes later.

## 3. Copy it to the droplet and install

In **Windows PowerShell** on your PC (replace the IP; type `yes` the first time, then the droplet's password):

```powershell
cd $HOME\Downloads
scp Uplink-kit.zip root@164.90.1.2:
ssh root@164.90.1.2
```

Now you are on the droplet. Run:

```bash
apt-get update && apt-get install -y unzip
unzip -o Uplink-kit.zip
sudo bash Uplink-kit/deploy/install.sh
```

With no domain given, the server's address is `https://<your-ip-with-dashes>.sslip.io` (for example
`https://164-90-1-2.sslip.io`): a free name that points at your droplet, with a real HTTPS certificate.

The installer ends with a box listing the address, the certificate fingerprint and three secrets
(admin key, Google Sheet secret, overlay key). **Keep that window open** or copy the secrets somewhere private.

Then run the self-test (a throwaway Core on other ports; your real data is not touched):

```bash
sudo bash Uplink-kit/deploy/selftest.sh
```

It should end with `ALL CHECKS PASSED`.

## 4. Point the website at the server

Put the droplet's address into the website code with `tools/set-core-url.sh`, push it, and check from
outside that the racers' page and download work.

Check yourself: open `https://<ip-with-dashes>.sslip.io/` — the racers' page with the **Download Co-Driver**
button. The download is already set up for this server.

## 5. Wix: the Co-Driver page

Nothing existing on the site changes; you add one page and one backend file.

1. **Secrets**: Dashboard ▸ **Developer Tools ▸ Secrets Manager ▸ Store Secret**: name `UPLINK_ADMIN_KEY`,
   value = the admin key from step 3.
2. Open the **Editor**. Turn on **Dev Mode** (top bar) if it isn't on.
3. **Backend file**: in the code panel ▸ **Backend** ▸ **+** ▸ *New .web.js file* named `uplink.web.js`.
   Paste `website/backend/uplink.web.js`.
4. **The Co-Driver page**: **Pages ▸ + Add Page ▸ Blank**, name it `Uplink`. Add the elements listed at the top of
   `website/pages/uplink.js` (two *Embed a site* boxes, two buttons, the events repeater, the registration
   box, the start list and the standings repeater) and give each the ID shown (select it ▸ Properties panel ▸ ID).
   Paste `website/pages/uplink.js` into the page's code. Set `SERIES` at the top to your season's id.
5. **Event Control page** (for you and staff): add a page `Event Control`, set its permissions to
   **Admins only** (Page settings ▸ Permissions), add the elements listed in `website/pages/event-control.js`
   and paste that file as its code.
6. **Publish**. On the free plan the site is published at your `wixsite.com` address.

## 6. Google Sheet (in the the.ithilien.gaming account)

After the ownership transfer is accepted, signed in as the.ithilien.gaming@gmail.com:
**Extensions ▸ Apps Script** ▸ paste `website/google-sheets/Code.gs` ▸ Project Settings ▸ Script Properties ▸
`UPLINK_SECRET` = the Google Sheet secret ▸ **Deploy ▸ New deployment ▸ Web app** (Execute as *Me*, access
*Anyone*) ▸ copy the URL. On the droplet:

```bash
sudo nano /etc/uplink-core.env      # Core__SheetsWebhookUrl=<the web app URL>
sudo systemctl restart uplink-core
```

## 7. Discord

In the channel for results (for example `rally-leaderboard`): **Edit Channel ▸ Integrations ▸ Webhooks ▸ New
Webhook ▸ Copy Webhook URL**. On the droplet, in `/etc/uplink-core.env`:

```
Core__DiscordWebhookUrl=<the webhook URL>
Core__DiscordMention=<@&1437830651234484284>      # optional: ping the rally role when an event goes live
Core__WebsiteUrl=<your Co-Driver page URL>
```

then `sudo systemctl restart uplink-core`. The Core posts when an event goes live, the results, and the
season standings.

## 8. OBS

Open `https://<ip-with-dashes>.sslip.io/overlay/`, copy the overlays you want and add each as a
**Browser** source. Try them first with `&demo=1`. Details: `docs/STREAMING-AND-DATA.md`.

## 9. The test race (you plus one or two racers)

1. **Event Control**: New event ▸ name `Test Stage`, type **Staggered**, track **Daymar**, start gap `60`,
   countdown `30`, series `test-2957`, status **Registration** ▸ Save.
2. Each racer: Co-Driver page ▸ **Register** with RSI and Discord handles ▸ copy the pairing string ▸
   download Co-Driver ▸ **SETUP** ▸ paste ▸ **Connect**. In Star Citizen: console `r_DisplayInfo 3`.
3. Event Control: status **Closed**, arrange the start list ▸ **Prepare**. Racers' apps switch to the event.
4. Racers at the start press **Ctrl+F6**; watch the ready board fill up.
5. **Start Race**. Watch the HUDs (start position, STANDBY, 30/10/3·2·1/GO), the live tower on the Co-Driver page,
   the OBS overlays, and afterwards the results in Discord and in the Google Sheet.

If something misbehaves: `sudo journalctl -u uplink-core -n 200 --no-pager` on the droplet shows the Core's log.

## Upgrading later

Download the newer `Uplink-kit.zip`, copy it over as in step 3, unzip with `-o`, and run the installer again.
It keeps your racers, events, results, certificate and settings.
