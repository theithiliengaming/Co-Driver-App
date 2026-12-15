// Page code for the officials' "Event Control" page (restrict the page to admins / your staff role).
//
// Elements (add them in the Wix editor with these IDs; text inputs unless noted):
//   Event:       #eventDropdown (Dropdown), #newEventButton (Button)
//   Settings:    #nameInput, #typeDropdown (Dropdown: Staggered / PointToPoint), #trackDropdown (Dropdown),
//                #startsInput ("2957-02-20 19:00", UTC), #gapInput (seconds), #countdownInput (seconds),
//                #vehicleInput, #maxInput, #seriesInput, #delayInput (broadcast delay, seconds), #seeEachOtherSwitch (Switch),
//                #partyMarkersSwitch (Switch, optional: Co-Driver party markers stay on while this event is live),
//                #statusDropdown (Dropdown: Draft / Registration / Closed), #saveButton (Button)
//   Start list:  #entriesRepeater with #entryOrder, #entryHandle, #entryDiscord (Texts), #upButton, #downButton;
//                #shuffleButton, #saveOrderButton (Buttons)
//   Race day:    #prepareButton, #startButton, #finishButton (Buttons), #summaryText (Text),
//                #boardRepeater with #bOrder, #bHandle, #bState, #bOnline, #bStart, #bTime, #bSplits (Texts),
//                #penaltyInput (Text input), #penaltyButton, #dnfButton (Buttons)
//   Messages:    #statusText (Text)
//
// Flow: create the event ▸ open Registration ▸ (racers register on the Events page) ▸ set the start list ▸
// PREPARE (links every app; drivers press Ctrl+F6) ▸ watch the ready count ▸ START RACE ▸ FINISH if needed.
import {
	listEventsForStaff, saveEvent, setStartOrder, prepareEvent, startEvent, finishEvent, ruleOnDriver, liveBoard
} from 'backend/uplink.web';
import { fetch } from 'wix-fetch';

const CORE = 'https://164-92-114-108.sslip.io';
let events = [];
let current = null;
let order = [];
let timer = null;

const say = (text, bad = false) => { $w('#statusText').text = text; $w('#statusText').style.color = bad ? '#ff5f6d' : '#5ce1e6'; };
const time = (ms) => ms == null ? '—' : `${Math.floor(ms / 60000)}:${((ms % 60000) / 1000).toFixed(3).padStart(6, '0')}`;
const utc = (iso) => iso ? new Date(iso).toISOString().slice(11, 19) + ' UTC' : '—';

async function run(what, action) {
	try {
		const answer = await action();
		say((answer && answer.message) || `${what}: done`);
		await reload();
		return answer;
	} catch (e) {
		say(`${what}: ${e.message}`, true);
		return null;
	}
}

async function reload() {
	events = await listEventsForStaff();
	$w('#eventDropdown').options = events.map((e) => ({ label: `${e.name} · ${e.type} · ${e.status}`, value: e.id }));
	if (current) current = events.find((e) => e.id === current.id) || null;
	if (current) $w('#eventDropdown').value = current.id;
	show();
}

function show() {
	const e = current || { type: 'Staggered', status: 'Draft', startGapSeconds: 60, countdownSeconds: 30, racersSeeEachOther: false, partyMarkers: false, entries: [] };
	$w('#nameInput').value = e.name || '';
	$w('#typeDropdown').value = e.type;
	$w('#trackDropdown').value = e.trackId || '';
	$w('#startsInput').value = e.startsUtc ? e.startsUtc.slice(0, 16).replace('T', ' ') : '';
	$w('#gapInput').value = String(e.startGapSeconds);
	$w('#countdownInput').value = String(e.countdownSeconds);
	$w('#vehicleInput').value = e.vehicle || '';
	$w('#maxInput').value = e.maxEntrants ? String(e.maxEntrants) : '';
	$w('#seriesInput').value = e.seriesId || '';
	$w('#delayInput').value = String(e.broadcastDelaySeconds || 0);
	$w('#seeEachOtherSwitch').checked = !!e.racersSeeEachOther;
	// Co-Driver parties: whether party markers stay on for racers while this event is live (element is optional).
	if ($w('#partyMarkersSwitch').type) $w('#partyMarkersSwitch').checked = !!e.partyMarkers;
	$w('#statusDropdown').value = ['Draft', 'Registration', 'Closed'].includes(e.status) ? e.status : 'Closed';
	order = (e.entries || []).map((x) => x.rsiHandle);
	showOrder();
}

function showOrder() {
	const entries = (current && current.entries) || [];
	$w('#entriesRepeater').data = order.map((handle, i) => {
		const entry = entries.find((x) => x.rsiHandle === handle) || {};
		return { _id: handle, order: i + 1, handle, discord: entry.discordHandle || '' };
	});
}

async function refreshBoard() {
	if (!current || current.status !== 'Live') return;
	try {
		const board = (await liveBoard(current.id)).data;
		const s = board.summary;
		$w('#summaryText').text =
			`${s.ready} of ${s.entered} ready · ${s.online} online · ${s.racing} racing · ${s.finished} finished` +
			(s.notReady.length ? `\nNot ready: ${s.notReady.join(', ')}` : '') +
			(s.offline.length ? `\nOffline: ${s.offline.join(', ')}` : '');
		$w('#boardRepeater').data = board.drivers.map((d) => ({ ...d, _id: d.uuid }));
	} catch (e) {
		say(e.message, true);
	}
}

$w.onReady(async () => {
	const tracks = await (await fetch(`${CORE}/api/tracks`, { method: 'GET' })).json();
	$w('#trackDropdown').options = tracks.map((t) => ({ label: `${t.name} · ${t.location} · ${t.gates} gates`, value: t.id }));
	$w('#typeDropdown').options = [{ label: 'Staggered start (WRC-style)', value: 'Staggered' }, { label: 'Point-to-point (all start together)', value: 'PointToPoint' }];
	$w('#statusDropdown').options = ['Draft', 'Registration', 'Closed'].map((v) => ({ label: v, value: v }));

	$w('#entriesRepeater').onItemReady(($item, row) => {
		$item('#entryOrder').text = String(row.order);
		$item('#entryHandle').text = row.handle;
		$item('#entryDiscord').text = row.discord;
		$item('#upButton').onClick(() => { const i = order.indexOf(row.handle); if (i > 0) { [order[i - 1], order[i]] = [order[i], order[i - 1]]; showOrder(); } });
		$item('#downButton').onClick(() => { const i = order.indexOf(row.handle); if (i < order.length - 1) { [order[i + 1], order[i]] = [order[i], order[i + 1]]; showOrder(); } });
	});

	$w('#boardRepeater').onItemReady(($item, d) => {
		$item('#bOrder').text = `#${d.order}`;
		$item('#bHandle').text = `${d.rsiHandle}  (${d.discordHandle})`;
		$item('#bState').text = d.state;
		$item('#bOnline').text = d.online ? 'online' : 'OFFLINE';
		$item('#bStart').text = utc(d.startUtc);
		$item('#bTime').text = time(d.elapsedMs) + (d.penaltyMs ? `  +${d.penaltyMs / 1000}s` : '');
		$item('#bSplits').text = `${d.checkpointsPassed}/${d.checkpoints} gates`;
		$item('#dnfButton').onClick(() => run(`DNF ${d.rsiHandle}`, () => ruleOnDriver(current.id, d.uuid, 'Withdrawn')));
		$item('#penaltyButton').onClick(() => {
			const seconds = Number($item('#penaltyInput').value);
			if (!Number.isFinite(seconds)) return say('Enter the penalty in seconds.', true);
			return run(`Penalty ${d.rsiHandle}`, () => ruleOnDriver(current.id, d.uuid, null, seconds, 'officials'));
		});
	});

	$w('#eventDropdown').onChange((e) => { current = events.find((x) => x.id === e.target.value) || null; show(); refreshBoard(); });
	$w('#newEventButton').onClick(() => { current = null; $w('#eventDropdown').value = undefined; show(); say('New event: fill in the settings and Save.'); });

	$w('#saveButton').onClick(() => {
		const name = ($w('#nameInput').value || '').trim();
		if (!name) return say('Give the event a name.', true);
		if (!$w('#trackDropdown').value) return say('Choose a track.', true);
		const starts = ($w('#startsInput').value || '').trim();
		return run('Save', async () => {
			const saved = await saveEvent({
				id: current ? current.id : undefined,
				name,
				type: $w('#typeDropdown').value,
				trackId: $w('#trackDropdown').value,
				startsUtc: starts ? new Date(starts.replace(' ', 'T') + ':00Z').toISOString() : new Date().toISOString(),
				startGapSeconds: Number($w('#gapInput').value) || 60,
				countdownSeconds: Number($w('#countdownInput').value) || 30,
				vehicle: $w('#vehicleInput').value || null,
				maxEntrants: Number($w('#maxInput').value) || null,
				seriesId: $w('#seriesInput').value || null,
				broadcastDelaySeconds: Number($w('#delayInput').value) || 0,
				racersSeeEachOther: $w('#seeEachOtherSwitch').checked,
				partyMarkers: $w('#partyMarkersSwitch').type ? $w('#partyMarkersSwitch').checked : false,
				status: $w('#statusDropdown').value
			});
			current = saved;
			return { message: `Saved ${saved.name} (${saved.status}).` };
		});
	});

	$w('#shuffleButton').onClick(() => current && run('Draw', () => setStartOrder(current.id, [], true)));
	$w('#saveOrderButton').onClick(() => current && run('Start list', () => setStartOrder(current.id, order, false)));
	$w('#prepareButton').onClick(() => current && run('Prepare', () => prepareEvent(current.id)));
	$w('#startButton').onClick(() => current && run('Start race', () => startEvent(current.id)));
	$w('#finishButton').onClick(() => current && run('Finish', () => finishEvent(current.id)));

	await reload();
	timer = setInterval(refreshBoard, 2000);
});
