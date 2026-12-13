// Page code for the public "Events" page, with registration for signed-in members.
//
// Elements:
//   #eventsRepeater with #evName, #evWhen, #evType, #evTrack, #evVehicle, #evEntrants (Texts),
//                        #evRegisterButton, #evStartListButton (Buttons)
//   Registration box (hide it in the editor; it opens below the list):
//     #registerBox (Box), #registerTitle (Text), #rsiInput, #discordInput (Text inputs), #confirmButton (Button),
//     #pairingText (Text), #copyButton (Button), #registerStatus (Text)
//   Start list:  #startListRepeater with #slOrder, #slHandle (Texts)
//
// A member registers with their RSI handle and Discord handle. Their first registration also creates
// their Uplink account and shows the pairing string once - they paste it into Uplink under SETUP.
import { fetch } from 'wix-fetch';
import { registerForEvent, getMyRacer } from 'backend/uplink.web';
import { authentication } from 'wix-members-frontend';
import wixWindowFrontend from 'wix-window-frontend';

const CORE = 'https://164-92-114-108.sslip.io';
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

$w.onReady(async () => {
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
				? ' Your Uplink pairing string is below - shown once. In Uplink: SETUP ▸ paste it ▸ Connect.'
				: ' Uplink will show the event when you connect on race day.');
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
