// Wix Velo backend module: backend/uplink.web.js
//
// The only place the Core's admin key is used. Page code calls these functions; it never sees the key.
// Setup:
//   1. Wix dashboard ▸ Developer Tools ▸ Secrets Manager ▸ add UPLINK_ADMIN_KEY (from the Core's install output)
//   2. Set CORE below to your Core's HTTPS address.
//   3. Turn on Dev Mode, create backend/uplink.web.js and paste this file.

import { Permissions, webMethod } from 'wix-web-module';
import { fetch } from 'wix-fetch';
import { getSecret } from 'wix-secrets-backend';
import { currentMember } from 'wix-members-backend';

const CORE = 'https://core.example.com';

async function admin(path, method = 'GET', body = undefined) {
	const key = await getSecret('UPLINK_ADMIN_KEY');
	const response = await fetch(`${CORE}/api/admin${path}`, {
		method,
		headers: { 'Content-Type': 'application/json', 'X-Api-Key': key },
		body: body === undefined ? undefined : JSON.stringify(body)
	});
	const text = await response.text();
	const data = text ? JSON.parse(text) : null;
	if (!response.ok) throw new Error((data && data.error) || `Core answered ${response.status}`);
	return data;
}

async function me() {
	const member = await currentMember.getMember({ fieldsets: ['FULL'] });
	if (!member) throw new Error('Sign in first.');
	return member;
}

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

/** For staff pages: create or update an event. Protect the page with a members-only role. */
export const saveEvent = webMethod(Permissions.Admin, async (event) => admin('/events', 'POST', event));

/** For staff pages: hide or show a race result on the public pages. */
export const setResultVisibility = webMethod(Permissions.Admin, async (raceId, isPublic) =>
	admin(`/results/${encodeURIComponent(raceId)}/visibility?isPublic=${isPublic ? 'true' : 'false'}`, 'POST'));

/** For staff pages: who is connected right now. */
export const whoIsOnline = webMethod(Permissions.Admin, async () => admin('/online'));
