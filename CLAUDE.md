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

## Balancing weapons

- All numbers are in `Assets/_Data/Weapons/Stats` (`WeaponStats` and its subclasses), also those of the enemy guns. Weapon Definitions show them in their inspector. Prefabs only hold references.
- Weapons of one `WeaponGroup` share a stats asset, because one `WeaponSystem` fires them.
- Changes work immediately in Play mode, and are kept. Code must read stats when it needs them, not copy them, and never write to them. To switch auto aim on or off in game, set `Guns.UseAutoAim`.

## Adding a weapon

1. Make the prefab: guns need a `GunBarrel`, missiles a `Missile` or `SwarmMissile`, flares a `Flare`.
2. Create > Santa > Weapon Definition in `Assets/_Data/Weapons`, give it stats (Create > Santa > Stats, or those of its group), and add it to `WeaponCatalog`. The menu, loadout and rearming pick it up.
3. Only a new `WeaponGroup` needs more: a `WeaponSystem` in `Weapons.prefab` and a `HUDWeapon` in `Aircraft.prefab`.

## Changing the HUD

- Symbols are drawn, not textures: `HUDShape` assets in `Assets/_Data/HUD` (lines and arcs, 0,0 is the middle, 100 the edge of the RectTransform). `HUDGraphic` shows one and works like an `Image`. Its own `Style` is optional and replaces the one of the shape, like on the bracket while it is on a target.
- `Style Green` is the main style: colour, line width and glow. `Style White`, `Style Warning` and `Style Danger` have their own colour, but are based on it, so its line width and glow affect the whole HUD.
- Texts and bars get their style from a `HUDStyled` component. Texts also need the `HUD Text` material. Scripts may change their alpha, never their colour.
- Place things that belong to a direction with `HUD.TryProjectDirection` and `HUD.Place`. That is steady while the camera shakes.
- Edits to these assets show immediately, also in Play mode, where they are kept.
- New symbol: Create > Santa > HUD Shape, then put a `HUDGraphic` on the HUD object. Position and size are its RectTransform.
- Menus and tooltips still use PNGs from `Assets/Textures`.

## Checking

Run the edit mode tests in `Assets/Editor/Tests` (Window > General > Test Runner). They find missing scripts, incomplete weapons and wrong sound names.
Script files are referenced by the GUID in their `.meta`: always move both together.
