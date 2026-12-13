// Page code for public Results, Leaderboard, Tracks and Events pages. These only read public data,
// so they call the Core straight from the browser (allowed by Core__CorsOrigins).
//
// Elements (IDs):
//   #resultsRepeater   Repeater with #raceName, #raceTrack, #raceWhen, #raceWinner, #raceTime
//   #trackDropdown     Dropdown of tracks
//   #boardRepeater     Repeater with #boardRank, #boardHandle, #boardTime
//   #eventsRepeater    Repeater with #eventName, #eventWhen, #eventSystem
// Delete the parts for elements a page does not have.
import { fetch } from 'wix-fetch';

const CORE = 'https://164-92-114-108.sslip.io';
const get = async (path) => (await fetch(`${CORE}/api${path}`, { method: 'GET' })).json();

export function formatTime(ms) {
	if (ms == null) return '—';
	const minutes = Math.floor(ms / 60000);
	const seconds = ((ms % 60000) / 1000).toFixed(3).padStart(6, '0');
	return minutes > 0 ? `${minutes}:${seconds}` : `${(ms / 1000).toFixed(3)} s`;
}

$w.onReady(async () => {
	if ($w('#resultsRepeater').type) {
		const races = await get('/results?limit=20');
		$w('#resultsRepeater').onItemReady(($item, race) => {
			const winner = race.entries.find((e) => e.position === 1);
			$item('#raceName').text = race.name;
			$item('#raceTrack').text = race.mapName || 'No track';
			$item('#raceWhen').text = new Date(race.startUtc).toLocaleString();
			$item('#raceWinner').text = winner ? winner.rsiHandle : 'No finishers';
			$item('#raceTime').text = winner ? formatTime(winner.elapsedMs) : '';
		});
		$w('#resultsRepeater').data = races.map((r) => ({ ...r, _id: r.raceId }));
	}

	if ($w('#trackDropdown').type) {
		const tracks = await get('/tracks');
		$w('#trackDropdown').options = tracks.map((t) => ({ label: `${t.name} · ${t.location}`, value: t.id }));
		const showBoard = async (trackId) => {
			const rows = await get(`/leaderboard/${trackId}?limit=50`);
			$w('#boardRepeater').onItemReady(($item, row) => {
				$item('#boardRank').text = String(row.rank);
				$item('#boardHandle').text = row.rsiHandle;
				$item('#boardTime').text = formatTime(row.bestMs);
			});
			$w('#boardRepeater').data = rows.map((r) => ({ ...r, _id: `${r.rank}` }));
		};
		$w('#trackDropdown').onChange((e) => showBoard(e.target.value));
		if (tracks.length) {
			$w('#trackDropdown').value = tracks[0].id;
			await showBoard(tracks[0].id);
		}
	}

	if ($w('#eventsRepeater').type) {
		const events = await get('/events');
		$w('#eventsRepeater').onItemReady(($item, ev) => {
			$item('#eventName').text = ev.name;
			$item('#eventWhen').text = new Date(ev.startsUtc).toLocaleString();
			$item('#eventSystem').text = ev.system || '';
		});
		$w('#eventsRepeater').data = events.map((e) => ({ ...e, _id: e.id }));
	}
});
