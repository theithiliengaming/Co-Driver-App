// Page code for a members-only "Connect to Uplink" page (like atmo.gg's profile ▸ Connect to PathFinder).
//
// Elements on the page (add them in the Wix editor and give them these IDs):
//   #rsiHandleInput   Text input   - the racer's RSI handle (only needed the first time)
//   #getPairingButton Button       - "Get my pairing string"
//   #pairingText      Text         - shows the pairing string (hidden until there is one)
//   #copyButton       Button       - copies it
//   #statusText       Text         - messages
import { getMyRacer, getPairingString } from 'backend/uplink.web';
import wixWindowFrontend from 'wix-window-frontend';

$w.onReady(async () => {
	$w('#pairingText').hide();
	$w('#copyButton').hide();
	const racer = await getMyRacer().catch(() => null);
	if (racer) {
		$w('#rsiHandleInput').value = racer.rsiHandle;
		$w('#rsiHandleInput').disable();
		$w('#statusText').text = `Signed up as ${racer.rsiHandle}. Lost your pairing string? Get a new one - the old one stops working.`;
	} else {
		$w('#statusText').text = 'Enter your RSI handle exactly as it is in Star Citizen.';
	}

	$w('#getPairingButton').onClick(async () => {
		$w('#getPairingButton').disable();
		$w('#statusText').text = 'Asking the Core…';
		try {
			const result = await getPairingString(($w('#rsiHandleInput').value || '').trim());
			$w('#pairingText').text = result.pairing;
			$w('#pairingText').show();
			$w('#copyButton').show();
			$w('#statusText').text = 'Shown once. In Uplink: SETUP ▸ paste it ▸ Connect. Treat it like a password.';
		} catch (e) {
			$w('#statusText').text = e.message;
		} finally {
			$w('#getPairingButton').enable();
		}
	});

	$w('#copyButton').onClick(() => wixWindowFrontend.copyToClipboard($w('#pairingText').text));
});
