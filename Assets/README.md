# Assets Folder Guide

The project assets are grouped by ownership so new developers can quickly tell what is game code, what is imported, and what is build/tooling support.

## Top-Level Folders

| Folder | Purpose |
| --- | --- |
| `_Project` | Game-owned assets: scenes, scripts, prefabs, models, sprites, audio, materials, resources, and editor tools |
| `_ThirdParty` | Imported packages and asset-store style content that should not be edited casually |
| `_Dependencies` | Resolver/plugin dependency content and generated dependency resources |
| `Plugins` | Unity Android plugin/build-template exception; keep Android Gradle templates here |
| `Resources` | Package-generated runtime resources; currently contains billing configuration |
| `DefaultNetworkPrefabs.asset` | Netcode default prefab list; kept at root because Netcode/editor tooling recreates it there |

## Rules

- Put new game content under `_Project`.
- Put imported packages under `_ThirdParty`.
- Avoid editing `_ThirdParty` unless fixing a blocking compatibility issue.
- Keep `Plugins/Android`, `Resources`, and `DefaultNetworkPrefabs.asset` at the root because Unity/package tooling expects or recreates them there.
- Move files with their `.meta` files so Unity references keep their GUIDs.

## Project-Owned Layout

| Folder | Examples |
| --- | --- |
| `_Project/Scenes` | `FightScene.unity` |
| `_Project/Scripts` | Gameplay, networking, UI, combat, and feedback scripts |
| `_Project/Prefabs` | Player, projectile, particles |
| `_Project/Animations` | Animator controllers and animation assets |
| `_Project/Editor` | Project-owned editor utilities |
