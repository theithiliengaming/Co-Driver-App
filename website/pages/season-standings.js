// Page code for a season standings page (for example "Enduro Rally 2957").
//
// Elements: #seasonTitle (Text), #standingsRepeater with #stRank, #stHandle, #stFinished, #stTotal (Texts).
// Set SERIES to the series id you give the season's events on the Event Control page.
import { fetch } from 'wix-fetch';

const CORE = 'https://164-92-114-108.sslip.io';
const SERIES = 'enduro-2957';

const time = (ms) => {
	const h = Math.floor(ms / 3600000), m = Math.floor((ms % 3600000) / 60000), s = ((ms % 60000) / 1000).toFixed(3).padStart(6, '0');
	return h > 0 ? `${h}:${String(m).padStart(2, '0')}:${s}` : `${m}:${s}`;
};

$w.onReady(async () => {
	const season = await (await fetch(`${CORE}/api/series/${SERIES}`, { method: 'GET' })).json();
	$w('#seasonTitle').text = `${season.events.length} event${season.events.length === 1 ? '' : 's'} so far`;
	$w('#standingsRepeater').onItemReady(($item, row) => {
		$item('#stRank').text = String(row.rank);
		$item('#stHandle').text = row.rsiHandle;
		$item('#stFinished').text = `${row.eventsFinished} / ${season.events.length} finished`;
		$item('#stTotal').text = time(row.totalMs);
	});
	$w('#standingsRepeater').data = season.standings.map((r) => ({ ...r, _id: r.uuid }));
});
