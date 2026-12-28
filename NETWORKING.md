# Online multiplayer: decisions

Decided 2026-12-27. Update this when one of the reasons changes.

| Decision | Why |
| --- | --- |
| Host + up to 3 others (`OnlineSession.MaxPlayers`), free-for-all together with the 3 AI aircraft, which the host can switch off in the lobby (`GameSession.AIEnemies`) |
| The host sets the match length in the lobby, 1 to 30 minutes | `OnlineMatch.Duration` brings it to everybody. The rules in the lobby are session properties, only for showing. | A lobby that 3 can join. |
| One player hosts, no dedicated server | Friends playing together. No server costs, and it doesn't have to be safe against cheating. |
| Unity Relay, join by code (`com.unity.services.multiplayer` 2.6.0) | Works over the internet without opening ports. |
| Netcode for GameObjects 2.14.0 | The game is made of GameObjects and Rigidbodies. Newer major versions need a newer Unity. |
| Every pilot simulates their own aircraft, and decides what they hit | No lag on the own controls, and what you hit on your screen counts. |
| The host confirms all damage and sends it to everybody in one order | Health, kills and scores can't drift apart. |

## Flow

`LobbyMenu` → `OnlineSession` (signs in without an account, creates or joins, starts the network) → the host loads Gameplay for everybody → `OnlineMatch` waits until all have loaded (45 s at most), starts the clock → back to the lobby, which shows who won.

- Shot down: new aircraft after 5 s, the score stays.
- A player leaves: the match goes on. The host leaves: everybody returns to the menu.
- Nobody can join a running match.
- Missiles find and warn their target on every computer (`MissileBase` → `Combatant.IncomingMissiles`), so the MSL INBOUND alarm needs no messages of its own. Only the original does damage.
- The weapon of a `DamageInfo` travels with the damage, for the message about the kill.

## Known limits

- Other players are seen about 0.1 to 0.2 s in the past, so you can be hit just after getting out of the way.
- No host migration, no reconnecting to a running match.
- A modified game could cheat.
- Both sides need the same version of the game.
