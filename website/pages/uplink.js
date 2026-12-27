// Page code for the "Interstellar Uplink" page: everything racers and fans need on one page of the Interstellar site.
// Add it as a new page (nothing else on the site changes). Elements, with these IDs:
//
//   Live (top of the page)
//     #liveEmbed   Embed a site (Embed ▸ Embed a site; any URL - the code sets it): live standings tower
//     #mapEmbed    Embed a site: live track map
//     #liveNote    Text: "Live now: <event>" or the next event
//   App
//     #downloadButton  Button: "Download for Windows" (the code sets its link)
//     #downloadLinuxButton  Button: "Download for Linux (AppImage)" (v2.0; the code sets its link)
//     #downloadLinuxTarButton  Button: "Linux (tar.gz folder)" (v2.0; the code sets its link)
//     #downloadNote  Text (optional): what each download is for (the code fills it)
//     #racersPageButton Button: "How to connect" (opens the Core's racers' page)
//   Events and registration
//     #eventsRepeater with #evName, #evWhen, #evType, #evTrack, #evVehicle, #evEntrants (Texts),
//                          #evRegisterButton, #evStartListButton (Buttons)
//     #registerBox (Box, collapsed by the code), #registerTitle (Text), #rsiInput, #discordInput (Text inputs),
//       #confirmButton (Button), #pairingText (Text), #copyButton (Button), #registerStatus (Text)
//     #startListRepeater with #slOrder, #slHandle (Texts)
//   Season standings
//     #seasonTitle (Text), #standingsRepeater with #stRank, #stHandle, #stFinished, #stTotal (Texts)
//
// A member registers with their RSI handle and Discord handle. Their first registration also creates
// their Uplink account and shows the pairing string once - they paste it into Uplink under SETUP.
import { fetch } from 'wix-fetch';
import { registerForEvent, getMyRacer } from 'backend/uplink.web';
import { authentication } from 'wix-members-frontend';
import wixWindowFrontend from 'wix-window-frontend';

const CORE = 'https://164-92-114-108.sslip.io';
const SERIES = 'enduro-2957'; // the season shown in the standings
const get = async (path) => (await fetch(`${CORE}/api${path}`, { method: 'GET' })).json();
let chosen = null;

const typeLabel = (t) => t === 'Staggered' ? 'Staggered start' : 'Point-to-point';
const when = (iso) => new Date(iso).toLocaleString(undefined, { weekday: 'short', month: 'short', day: 'numeric', hour: '2-digit', minute: '2-digit', timeZoneName: 'short' });

async function showStartList(ev) {
	const list = await get(`/events/${ev.id}/entries`);
	$w('#startListRepeater').onItemReady(($item, row) => {
		$item('#slOrder').text = String(row.order);
		$item('#slHandle').text = row.rsiHandle;
	});
	$w('#startListRepeater').data = list.map((r) => ({ ...r, _id: r.rsiHandle }));
}

const clock = (ms) => {
	const h = Math.floor(ms / 3600000), m = Math.floor((ms % 3600000) / 60000), sec = ((ms % 60000) / 1000).toFixed(3).padStart(6, '0');
	return h > 0 ? `${h}:${String(m).padStart(2, '0')}:${sec}` : `${m}:${sec}`;
};

async function showLive() {
	$w('#liveEmbed').src = `${CORE}/overlay/overlay.html?view=tower&event=current&rows=12`;
	$w('#mapEmbed').src = `${CORE}/overlay/overlay.html?view=map&event=current`;
	const live = await get('/broadcast').catch(() => ({ current: null, events: [] }));
	const now = live.events.find((e) => e.id === live.current && e.status === 'Live');
	$w('#liveNote').text = now ? `Live now: ${now.name}` : 'No event is running right now - the board shows the latest event.';
}

async function showSeason() {
	const season = await get(`/series/${SERIES}`).catch(() => null);
	if (!season || !season.standings.length) { $w('#seasonTitle').text = 'Season standings: no results yet'; $w('#standingsRepeater').data = []; return; }
	$w('#seasonTitle').text = `Season standings · after ${season.events.length} event${season.events.length === 1 ? '' : 's'}`;
	$w('#standingsRepeater').onItemReady(($item, row) => {
		$item('#stRank').text = String(row.rank);
		$item('#stHandle').text = row.displayName || row.rsiHandle;
		$item('#stFinished').text = `${row.eventsFinished} / ${season.events.length}`;
		$item('#stTotal').text = clock(row.totalMs);
	});
	$w('#standingsRepeater').data = season.standings.map((r) => ({ ...r, _id: r.uuid }));
}

$w.onReady(async () => {
	// v2.0: one app for Windows and Linux, both set up for the same server. The Linux buttons are new: if they
	// aren't on the page yet, the Windows button still works.
	$w('#downloadButton').link = `${CORE}/download/Interstellar-Uplink-win-x64.zip`;
	const optional = (id, set) => { try { const el = $w(id); if (el && el.id) set(el); } catch (e) { /* not on the page yet */ } };
	optional('#downloadLinuxButton', (b) => { b.link = `${CORE}/download/Interstellar-Uplink-linux-x64.AppImage`; });
	optional('#downloadLinuxTarButton', (b) => { b.link = `${CORE}/download/Interstellar-Uplink-linux-x64.tar.gz`; });
	optional('#downloadNote', (t) => { t.text = 'Windows 10/11, or Linux (X11 desktops; Star Citizen through Wine, Lutris or Proton). Both are set up for the Interstellar server, so Windows and Linux racers race together. Linux AppImage: make it runnable, then open it.'; });
	$w('#racersPageButton').link = `${CORE}/`;
	$w('#racersPageButton').target = '_blank';
	showLive();
	showSeason();
	$w('#registerBox').collapse();
	$w('#pairingText').hide();
	$w('#copyButton').hide();
	const events = (await get('/events')).filter((e) => e.status !== 'Finished');

	$w('#eventsRepeater').onItemReady(($item, ev) => {
		$item('#evName').text = ev.name;
		$item('#evWhen').text = when(ev.startsUtc);
		$item('#evType').text = typeLabel(ev.type) + (ev.type === 'Staggered' ? ` · ${ev.startGapSeconds}s gaps` : '');
		$item('#evTrack').text = ev.trackName ? `${ev.trackName} · ${ev.trackLocation} · ${ev.checkpoints} checkpoints` : 'Track to be announced';
		$item('#evVehicle').text = ev.vehicle || '';
		$item('#evEntrants').text = `${ev.entrants}${ev.maxEntrants ? ' / ' + ev.maxEntrants : ''} entered`;
		if (ev.registrationOpen) $item('#evRegisterButton').enable(); else { $item('#evRegisterButton').label = ev.status === 'Live' ? 'Racing now' : 'Registration closed'; $item('#evRegisterButton').disable(); }
		$item('#evRegisterButton').onClick(async () => {
			if (!authentication.loggedIn()) { await authentication.promptLogin(); if (!authentication.loggedIn()) return; }
			chosen = ev;
			$w('#registerTitle').text = `Register for ${ev.name}`;
			const racer = await getMyRacer().catch(() => null);
			if (racer) { $w('#rsiInput').value = racer.rsiHandle; $w('#rsiInput').disable(); $w('#discordInput').value = racer.discordHandle || ''; }
			$w('#registerStatus').text = 'Your RSI handle exactly as in Star Citizen, and your Discord handle.';
			$w('#registerBox').expand();
		});
		$item('#evStartListButton').onClick(() => showStartList(ev));
	});
	$w('#eventsRepeater').data = events.map((e) => ({ ...e, _id: e.id }));

	$w('#confirmButton').onClick(async () => {
		const rsi = ($w('#rsiInput').value || '').trim();
		const discord = ($w('#discordInput').value || '').trim();
		if (!rsi) { $w('#registerStatus').text = 'Enter your RSI handle.'; return; }
		if (!discord) { $w('#registerStatus').text = 'Enter your Discord handle.'; return; }
		$w('#confirmButton').disable();
		try {
			const answer = await registerForEvent(chosen.id, rsi, discord);
			$w('#registerStatus').text = answer.message + (answer.pairing
				? ' Your Uplink pairing string is below - shown once. In Interstellar Uplink: Account ▸ paste it ▸ Connect.'
				: ' Interstellar Uplink will show the event when you connect on race day.');
			if (answer.pairing) { $w('#pairingText').text = answer.pairing; $w('#pairingText').show(); $w('#copyButton').show(); }
			await showStartList(chosen);
		} catch (e) {
			$w('#registerStatus').text = e.message;
		} finally {
			$w('#confirmButton').enable();
		}
	});
	$w('#copyButton').onClick(() => wixWindowFrontend.copyToClipboard($w('#pairingText').text));
});
