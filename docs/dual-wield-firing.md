Hold **Mouse4** and click your attack binding while holding a NewFirearms gun in each hand to fire both. The modifier is rebindable under Settings → Input as **Fire both guns (hold)**. Without the modifier or a second gun, the active hand fires normally. Gun-minigame pointer handling and other game menus retain their usual input rules.

Each gun uses its own safety, ammunition, charge, cooldown, jams and firing mode. Holding attack continues both automatic weapons while the modifier remains held. Releasing the modifier stops the offhand automatic weapon; the selected gun continues normally while attack is held. Releasing attack stops both. An already-started three-round burst still completes unless that gun is dropped or interrupted.

The normal attack path simply calls `Shoot` on the selected gun and, with the modifier held, the other hand's gun. In multiplayer both calls use the ordinary shoot action. The host verifies that each requested gun is held by the requesting body. Ordered gun input messages ensure release cannot overtake the firing request. Shot effects and ammunition/charge changes use the existing synchronization paths. No optional multiplayer assembly is required for singleplayer.

## Keybind recovery with Together

Install the matching GunMinigame and NewFirearms DLLs together. NewFirearms registers the dual-fire modifier with GunMinigame during startup. Standalone GunMinigame registers only the window toggle and the two Marksman controls.

Together 5.5.11 can load game settings before all controls are registered. If any registered binding is missing at startup, GunMinigame asks the game to reload settings once. It also refreshes stale keybind cache entries from the loaded settings, including bindings explicitly set to None. Changing the modifier in Settings → Input takes effect for both the initial shot and sustained fire.
