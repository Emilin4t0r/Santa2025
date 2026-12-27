# Santa fighter sim

Unity 6000.0.63f1, URP, uGUI + TextMeshPro, DOTween, legacy Input Manager. Single player now, online multiplayer is planned.
Scene order: Intro → MainMenu → LoadingScreen → Gameplay → Scoreboard. Every scene can also be played directly.

## Structure (`Assets/_Scripts`)

| Folder | What |
| --- | --- |
| Core | `GameServices` (audio, graphics, cursor; created from `Resources/GameServices.prefab` before the first scene), `GameSession` (plain data between scenes), `MatchController` (countdown, clock, end), `Settings` (PlayerPrefs) |
| Combat | `Combatant` + `Health` on everything that fights, player or AI. `DamageInfo` always names the attacker, who gets the score |
| Weapons | `WeaponsRig` = hardpoints + one `WeaponSystem` per `WeaponGroup` |
| Player | `PlayerAircraft` is the root and knows all its parts. `PilotInput` gets a `PilotInputFrame` per frame from an `IPilotInputSource` |
| HUD, EnemyAI, Level, Menu, Audio | |

## Rules that keep multiplayer possible

- Code on an aircraft asks its own `PlayerAircraft` (`GetComponentInParent`). `PlayerAircraft.Local` is only for things outside of it, like fly-by sounds.
- Read flight and weapon keys only in `LocalPilotInput`. Everything else uses `PilotInput.Current`.
- Damage goes through `Health.ApplyDamage` or `AreaDamage.Apply`. Never change health or score directly.
- Between scenes only plain data in `GameSession` survives, never scene objects.
- No `GameObject.Find`, no lookups by object name or label text.
- Sound names come from `Sfx`.

## Adding a weapon

1. Make the prefab: guns need a `GunBarrel`, missiles a `Missile` or `SwarmMissile`, flares a `Flare`.
2. Create > Santa > Weapon Definition in `Assets/_Data/Weapons`, and add it to `WeaponCatalog`. The menu, loadout and rearming pick it up.
3. Only a new `WeaponGroup` needs more: a `WeaponSystem` in `Weapons.prefab` and a `HUDWeapon` in `Aircraft.prefab`.

## Checking

Run the edit mode tests in `Assets/Editor/Tests` (Window > General > Test Runner). They find missing scripts, incomplete weapons and wrong sound names.
Script files are referenced by the GUID in their `.meta`: always move both together.
