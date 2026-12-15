// Wix Velo backend module: backend/uplink.web.js
//
// The only place the Core's admin key is used. Page code calls these functions; it never sees the key.
// Setup:
//   1. Wix dashboard ▸ Developer Tools ▸ Secrets Manager ▸ add UPLINK_ADMIN_KEY (from the Core's install output)
//   2. Set CORE below to your Core's HTTPS address.
//   3. Turn on Dev Mode, create backend/uplink.web.js and paste this file.
//
// Permissions: SiteMember functions need a signed-in member; Admin functions need a site admin
// (give race officials an admin role, or change Permissions.Admin to a custom check of your own).

import { Permissions, webMethod } from 'wix-web-module';
import { fetch } from 'wix-fetch';
import { getSecret } from 'wix-secrets-backend';
import { currentMember } from 'wix-members-backend';

const CORE = 'https://164-92-114-108.sslip.io';

async function admin(path, method = 'GET', body = undefined) {
	const key = await getSecret('UPLINK_ADMIN_KEY');
	const response = await fetch(`${CORE}/api/admin${path}`, {
		method,
		headers: { 'Content-Type': 'application/json', 'X-Api-Key': key },
		body: body === undefined ? undefined : JSON.stringify(body)
	});
	const text = await response.text();
	const data = text ? JSON.parse(text) : null;
	if (!response.ok) throw new Error((data && (data.error || data.title)) || `Core answered ${response.status}`);
	return data;
}

async function me() {
	const member = await currentMember.getMember({ fieldsets: ['FULL'] });
	if (!member) throw new Error('Sign in first.');
	return member;
}

// ----------------------------------------------------------------- racers

/** The signed-in member's Uplink account, or null if they have none yet. */
export const getMyRacer = webMethod(Permissions.SiteMember, async () => {
	const member = await me();
	try {
		return await admin(`/racers/by-member/${encodeURIComponent(member._id)}`);
	} catch (e) {
		return null;
	}
});

/**
 * Makes the member's Uplink account (first time) or a fresh key (afterwards) and returns the pairing
 * string. It is shown once: the Core keeps only a hash. A new one replaces the old one.
 */
export const getPairingString = webMethod(Permissions.SiteMember, async (rsiHandle) => {
	const member = await me();
	const existing = await getMyRacer();
	if (existing) {
		return await admin(`/racers/${existing.uuid}/rotate-key`, 'POST');
	}
	const displayName = (member.profile && member.profile.nickname) || rsiHandle;
	return await admin('/racers', 'POST', { rsiHandle, displayName, memberId: member._id });
});

// ----------------------------------------------------------------- registration (members)

/**
 * Enters the signed-in member in an event with their RSI and Discord handles. Their Uplink account is
 * made on first registration; then the answer carries a pairing string, shown once.
 */
export const registerForEvent = webMethod(Permissions.SiteMember, async (eventId, rsiHandle, discordHandle) => {
	const member = await me();
	const displayName = (member.profile && member.profile.nickname) || rsiHandle;
	const answer = await admin(`/events/${encodeURIComponent(eventId)}/register`, 'POST', {
		memberId: member._id, rsiHandle, discordHandle, displayName
	});
	return { message: answer.message, pairing: answer.data && answer.data.pairing };
});

/** Withdraws the signed-in member from an event that has not started. */
export const withdrawFromEvent = webMethod(Permissions.SiteMember, async (eventId) => {
	const racer = await getMyRacer();
	if (!racer) throw new Error('You are not entered.');
	return await admin(`/events/${encodeURIComponent(eventId)}/withdraw/${racer.uuid}`, 'POST');
});

// ----------------------------------------------------------------- officials (admins)

/** All events, drafts included, with their entries. */
export const listEventsForStaff = webMethod(Permissions.Admin, async () => admin('/events'));

/**
 * Creates or updates an event. Fields: id (omit to create), name, description, type ("Staggered" or
 * "PointToPoint"), status ("Draft", "Registration" or "Closed"), startsUtc, system, trackId,
 * startGapSeconds (staggered), countdownSeconds, vehicle, maxEntrants, racersSeeEachOther, partyMarkers, seriesId,
 * streamUrl, broadcastDelaySeconds (how far the public stream-overlay feed runs behind; 0 = live).
 */
export const saveEvent = webMethod(Permissions.Admin, async (event) => admin('/events', 'POST', event));

export const deleteEvent = webMethod(Permissions.Admin, async (eventId) => admin(`/events/${encodeURIComponent(eventId)}`, 'DELETE'));

/** Start order: an array of RSI handles (anyone left out goes after, in registration order), or shuffle = true for a draw. */
export const setStartOrder = webMethod(Permissions.Admin, async (eventId, order, shuffle) =>
	admin(`/events/${encodeURIComponent(eventId)}/start-order`, 'POST', { order: order || [], shuffle: !!shuffle }));

/** Links every entrant's app to the event; they can confirm ready (Ctrl+F6). */
export const prepareEvent = webMethod(Permissions.Admin, async (eventId) => admin(`/events/${encodeURIComponent(eventId)}/prepare`, 'POST'));

/** Start Race. Omit firstStartUtc to start the countdown now (the event's countdown, default 30 s). */
export const startEvent = webMethod(Permissions.Admin, async (eventId, firstStartUtc) =>
	admin(`/events/${encodeURIComponent(eventId)}/start`, 'POST', { firstStartUtc: firstStartUtc || null }));

/** Ends the event: anyone still on the stage is DNF, anyone who never started is DNS. Results are stored. */
export const finishEvent = webMethod(Permissions.Admin, async (eventId) => admin(`/events/${encodeURIComponent(eventId)}/finish`, 'POST'));

/** A ruling on one driver: state ("Withdrawn", "Dead", "Stranded", "DidNotStart") and/or a time penalty in seconds. */
export const ruleOnDriver = webMethod(Permissions.Admin, async (eventId, driver, state, penaltySeconds, reason) =>
	admin(`/events/${encodeURIComponent(eventId)}/ruling`, 'POST', {
		driver, state: state || null, penaltySeconds: penaltySeconds === undefined ? null : penaltySeconds, reason: reason || null
	}));

/** The live board: who is online, who has confirmed ready, start times, splits, elapsed. */
export const liveBoard = webMethod(Permissions.Admin, async (eventId) => admin(`/events/${encodeURIComponent(eventId)}/live`));

/** Hide or show a result on the public pages. */
export const setResultVisibility = webMethod(Permissions.Admin, async (raceId, isPublic) =>
	admin(`/results/${encodeURIComponent(raceId)}/visibility?isPublic=${isPublic ? 'true' : 'false'}`, 'POST'));

/** Who is connected right now. */
export const whoIsOnline = webMethod(Permissions.Admin, async () => admin('/online'));

/** Re-reads the track folders on the Core after one is added. */
export const reloadTracks = webMethod(Permissions.Admin, async () => admin('/tracks/reload', 'POST'));

/** Pushes everything to the Google Sheet now (it also happens by itself a few seconds after any change). */
export const syncGoogleSheet = webMethod(Permissions.Admin, async () => admin('/sheets/sync', 'POST'));
