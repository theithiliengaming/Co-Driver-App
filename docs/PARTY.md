# Co-Driver parties

> **v2.0:** the app is now **Interstellar Uplink**, for Windows and Linux. Where this page says Co-Driver for the app, read Uplink; Co-Driver is now Uplink's ground plugin (it makes routes). See `RELEASE-NOTES.md` ▸ v2.0.

See your friends on your overlay and Nav Map, and they see you, wherever you are on a moon or planet. Open it with
**Party**: in the menu on the left, *Race ▸ Party*.

## Hosting

1. **YOU ▸ Name**: the name your party sees you by. **My color**: the color they see you in by default.
2. **HOST A PARTY**: a party name (optional) and **Up to** N people (2-32, you included) ▸ **Host party**.
3. You get a key like `CD-7KQ4-M2XF`. **Copy** it and send it to your friends.
   * **New key** makes a new one; the old one stops working (people already in stay in).
   * **Up to … ▸ Set** changes the size (not below how many are in it).
4. In the member list you set each person's **role** — Driver, Co-Driver, Support, Security, Media or Spectator —
   which everyone sees under that person's name, and can **Remove** someone.
5. **Leave party** hands it to the next person (a member with an account first), or ends it if you are alone.

Hosting needs Co-Driver connected to your server with your own key (SETUP).

## Joining

Put your name in (YOU ▸ Name ▸ Save name), paste the key under **JOIN A PARTY** ▸ **Join**.

* With your own key (connected): you join straight away.
* With no key: Co-Driver joins as a **guest** — the server makes a login for you that only works for that party,
  and Co-Driver connects with it. Guests can't host parties or join races; leaving the party ends the guest login.
* Keys can be typed loosely (`cd 7kq4 m2xf` works). They never use 0, 1, O, I or L. The server allows 10 tries per
  address every 10 minutes, so keys can't be guessed.

## On the game

* Party members are drawn in their color with their **name, distance and role** under it.
* Someone out of view gets an **arrow at the edge of the screen** pointing their way, with their name and distance —
  also when they are behind you (the arrow sits low on the side they are).
* They show on the **Nav Map** too, as dots in their color, always named.
* **Colors**: each player picks their own (everyone sees it); in the member list you can pick a different color for
  anyone, on your screen only (*Their color* goes back).
* **Party markers on** (YOU): on, your position goes to the party and theirs show here — in every mode, Nav included.
  Off: neither.

## Live events

The event's creator decides (website event settings ▸ *Party markers*, `partyMarkers`; off by default). When off,
while a racer is racing that live event the server stops sending their position to their party and the party's to
them, and the Party window says so. It is enforced by the server, not the app. Their markers come back when the event
ends.

## How it travels

* The app sends its position to the server about once a second (topic `racer/<uuid>/pos`, as for races).
* Every half second the server sends each online member the fresh positions of the rest of their party on that
  member's own topic `racer/<uuid>/party/pos`. Party state (names, roles, colors, online, the key for the host) is
  on `racer/<uuid>/party` (retained); requests go on `racer/<uuid>/party/req`, answers on `racer/<uuid>/party/ack`.
* Guests join with `POST /api/party/join {key, name}` and get a pairing string back.
* A party is a lobby on the server marked as a party; it never appears among racing lobbies and has no race.
* Choices kept on your computer: `party-local.json` beside the app (markers on/off, your colors for others, your
  name and color).
