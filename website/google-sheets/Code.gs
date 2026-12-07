/**
 * Uplink ▸ Google Sheet
 *
 * Paste this into the sheet's Extensions ▸ Apps Script editor (replace everything), then:
 *   1. Project Settings ▸ Script Properties ▸ add  UPLINK_SECRET = <the same secret as Core__SheetsWebhookSecret>
 *   2. Deploy ▸ New deployment ▸ type "Web app" ▸ Execute as: Me ▸ Who has access: Anyone ▸ Deploy ▸ authorise.
 *   3. Copy the Web app URL (ends in /exec) into the Core as Core__SheetsWebhookUrl.
 * After a code change: Deploy ▸ Manage deployments ▸ edit ▸ Version: New version (the URL stays the same).
 *
 * POST (from the Core only, checked by the secret): replaces the tabs Racers, Events, Entries, Results,
 *   Standings and Leaderboards with the Core's current data. Rows are written in one go, so readers never
 *   see an empty tab. Don't edit those tabs by hand - the next sync overwrites them. Add your own tabs freely
 *   (charts, pivot tables, formulas that read these tabs all keep working).
 *
 * GET (public, for the website, Discord bots and embeds): JSON, private columns removed.
 *   ?table=Results|Standings|Leaderboards|Events|Entries|Racers   (default Standings)
 *   &series=enduro-2957  &event=<event id>  &track=<track id or name>  &race=<race id>  &handle=<RSI handle>
 *   &limit=50
 *   Answer: { ok, table, updated, rows: [ { "Rank": 1, "RSI handle": "...", ... } ] }
 */

const TABLES = ['Racers', 'Events', 'Entries', 'Results', 'Standings', 'Leaderboards'];

/** Columns never served by GET. */
const PRIVATE = ['Discord', 'Uplink id', 'Website member', 'Enabled', 'Last seen (UTC)'];

/** Columns kept as text so Sheets doesn't turn "1:23.456" into a clock time. */
const TEXT = /^(Time|Total time|Best time|Gap|Splits|Event times|RSI handle|Display name|Race id|Event id|Track id|Series)$/;

const HEADER_BG = '#071012', HEADER_FG = '#5ce1e6';

function doPost(e) {
	const lock = LockService.getScriptLock();
	try {
		const body = JSON.parse(e.postData.contents);
		const secret = PropertiesService.getScriptProperties().getProperty('UPLINK_SECRET');
		if (!secret || body.secret !== secret) return json({ ok: false, error: 'wrong secret' });
		lock.waitLock(30000);
		const book = SpreadsheetApp.getActiveSpreadsheet();
		const counts = {};
		for (const name of TABLES) {
			const table = body.tables[name];
			if (!table) continue;
			writeTable(book, name, table.headers, table.rows);
			counts[name] = table.rows.length;
		}
		writeMeta(book, body.generatedUtc, counts);
		CacheService.getScriptCache().removeAll(cacheKeys());
		return json({ ok: true, counts });
	} catch (err) {
		return json({ ok: false, error: String(err) });
	} finally {
		try { lock.releaseLock(); } catch (_) { /* not held */ }
	}
}

function doGet(e) {
	const p = (e && e.parameter) || {};
	const table = TABLES.includes(p.table) ? p.table : 'Standings';
	const key = 'get:' + JSON.stringify(p);
	const cache = CacheService.getScriptCache();
	const hit = cache.get(key);
	if (hit) return ContentService.createTextOutput(hit).setMimeType(ContentService.MimeType.JSON);

	const book = SpreadsheetApp.getActiveSpreadsheet();
	const sheet = book.getSheetByName(table);
	let rows = [];
	if (sheet && sheet.getLastRow() > 1) {
		const values = sheet.getRange(1, 1, sheet.getLastRow(), sheet.getLastColumn()).getDisplayValues();
		const headers = values[0];
		rows = values.slice(1).map((r) => {
			const o = {};
			headers.forEach((h, i) => { if (!PRIVATE.includes(h)) o[h] = typed(h, r[i]); });
			return o;
		});
	}
	const eq = (a, b) => String(a || '').toLowerCase() === String(b || '').toLowerCase();
	// Each filter applies only to tables that have its column (series= is ignored by Leaderboards, say).
	const by = (value, ...cols) => {
		if (!value || !rows.length) return;
		const present = cols.filter((c) => c in rows[0]);
		if (present.length) rows = rows.filter((r) => present.some((c) => eq(r[c], value)));
	};
	by(p.series, 'Series');
	by(p.event, 'Event id');
	by(p.race, 'Race id');
	by(p.handle, 'RSI handle');
	by(p.track, 'Track id', 'Track');
	if (p.limit) rows = rows.slice(0, Number(p.limit));
	const meta = book.getSheetByName('Meta');
	const updated = meta ? meta.getRange('B1').getDisplayValue() : null;
	const text = JSON.stringify({ ok: true, table, updated, rows });
	rememberKey(key);
	try { cache.put(key, text, 30); } catch (_) { /* too big to cache */ }
	return ContentService.createTextOutput(text).setMimeType(ContentService.MimeType.JSON);
}

function writeTable(book, name, headers, rows) {
	let sheet = book.getSheetByName(name);
	if (!sheet) sheet = book.insertSheet(name);
	const width = headers.length;
	const values = [headers].concat(rows.map((r) => headers.map((h, i) => cell(h, r[i]))));
	const textCols = headers.map((h, i) => (TEXT.test(h) ? i + 1 : 0)).filter(Boolean);
	for (const c of textCols) sheet.getRange(1, c, Math.max(values.length, 2), 1).setNumberFormat('@');
	sheet.getRange(1, 1, values.length, width).setValues(values);
	// Clear what the previous sync wrote below and to the right.
	const lastRow = sheet.getLastRow(), lastCol = sheet.getLastColumn();
	if (lastRow > values.length) sheet.getRange(values.length + 1, 1, lastRow - values.length, Math.max(lastCol, width)).clearContent();
	if (lastCol > width) sheet.getRange(1, width + 1, Math.max(lastRow, 1), lastCol - width).clearContent();
	const head = sheet.getRange(1, 1, 1, width);
	head.setFontWeight('bold').setBackground(HEADER_BG).setFontColor(HEADER_FG);
	if (sheet.getFrozenRows() !== 1) sheet.setFrozenRows(1);
}

function writeMeta(book, generatedUtc, counts) {
	let meta = book.getSheetByName('Meta');
	if (!meta) meta = book.insertSheet('Meta');
	const rows = [['Last sync (UTC)', String(generatedUtc || new Date().toISOString())]]
		.concat(Object.keys(counts).map((k) => [k + ' rows', counts[k]]));
	meta.getRange(1, 1, Math.max(meta.getLastRow(), 1), 2).clearContent();
	meta.getRange(1, 1, rows.length, 2).setValues(rows);
}

function cell(header, v) {
	if (v === null || v === undefined) return '';
	if (TEXT.test(header)) return String(v);
	return v;
}

function typed(header, v) {
	if (v === '') return null;
	if (TEXT.test(header)) return v;
	if (v === 'TRUE' || v === 'FALSE') return v === 'TRUE';
	const n = Number(v);
	return v.trim() !== '' && !isNaN(n) && /^-?[\d.]+$/.test(v) ? n : v;
}

function json(o) {
	return ContentService.createTextOutput(JSON.stringify(o)).setMimeType(ContentService.MimeType.JSON);
}

// The cache has no "clear all": keep the keys GET has used so a sync can drop them.
function rememberKey(key) {
	const props = PropertiesService.getScriptProperties();
	const keys = JSON.parse(props.getProperty('CACHE_KEYS') || '[]');
	if (!keys.includes(key)) { keys.push(key); props.setProperty('CACHE_KEYS', JSON.stringify(keys.slice(-200))); }
}
function cacheKeys() {
	return JSON.parse(PropertiesService.getScriptProperties().getProperty('CACHE_KEYS') || '[]');
}
