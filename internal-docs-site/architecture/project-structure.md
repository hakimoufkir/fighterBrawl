# Project Structure

## Important Folders

| Folder | Purpose |
| --- | --- |
| `Assets/_Project` | Game-owned assets |
| `Assets/_Project/Scripts` | Main gameplay code, organized by feature ownership |
| `Assets/_Project/Scripts/Animation` | Animator state machine behaviours and animation event helper scripts |
| `Assets/_Project/Scripts/Combat` | Attacks, hitboxes, projectiles, damage source scripts |
| `Assets/_Project/Scripts/Feedback` | Audio, camera shake, and feedback helpers |
| `Assets/_Project/Scripts/Networking` | Netcode startup, RPC bridges, owner-authoritative sync components |
| `Assets/_Project/Scripts/Player` | Player identity, movement, grounding, health owner scripts |
| `Assets/_Project/Scripts/Presentation` | Camera and presentation-level helpers |
| `Assets/_Project/Scripts/UI` | Match UI, buttons, HUD/control orchestration |
| `Assets/_Project/Scripts/Utilities` | Small generic behaviours |
| `Assets/_Project/Scenes` | Playable scenes, especially `FightScene` |
| `Assets/_Project/Prefabs` | Player prefab, fireball, particles, and reused objects |
| `Assets/_Project/Animations` | Animator controllers and animation assets |
| `Assets/_ThirdParty/Joystick Pack` | Third-party joystick package used for touch movement |
| `Assets/_ThirdParty/ParrelSync` | Local multiplayer testing tool |
| `Assets/_Dependencies` | Dependency resolver and generated dependency assets |
| `Assets/Plugins/Android` | Unity Android build-template exception kept at root |
| `Assets/Resources` | Package-generated runtime resources kept at root |
| `Assets/DefaultNetworkPrefabs.asset` | Netcode default prefab list kept at root |
| `Packages` | Unity package manifest and lock file |
| `ProjectSettings` | Unity editor, physics, input, graphics, and build settings |

## Script Groups

| Group | Scripts |
| --- | --- |
| Player core | `Player/Player`, `Player/PlayerSetup`, `Player/PlayerMovement`, `Player/GroundCheck` |
| Networking | `Networking/MyNetManager`, `Networking/ActionControl`, `Networking/OwnerNetworkAnimator`, `Networking/OwnerNetworkTransform` |
| Combat | `Combat/Attack`, `Combat/FistAttack`, `Combat/SwordAttack`, `Combat/MagicAttack`, `Combat/FireBall`, `Combat/Hit` |
| Match/UI | `UI/Manager`, `UI/LocalPlayerManager` |
| Presentation | `Presentation/CameraMovement`, `Presentation/AnimationEvent` |
| Feedback | `Feedback/Shake`, `Feedback/AudioManager`, `Feedback/AudioData` |
| Utilities | `Utilities/DestroySelf` |
| Animation events | `StartMoving`, `StopMoving`, `JumpAnimation`, `FistAttackAnimation`, etc. |

## Ownership Rules

New scripts should go into the folder that owns the feature:

- Combat rule or hit detection: `Combat`.
- Network authority, RPC, or transport: `Networking`.
- Player movement, health, grounding, identity: `Player`.
- Button and HUD orchestration: `UI`.
- Camera or non-gameplay presentation: `Presentation`.
- Audio, shake, particles, or reusable feedback: `Feedback`.

Avoid putting new scripts directly under `Assets/_Project/Scripts`.

## Production-Readiness Notes

The folder cleanup preserves Unity `.meta` GUIDs, so scene and prefab script references should remain intact. Top-level asset cleanup uses `_Project`, `_ThirdParty`, and `_Dependencies` to separate ownership, with root exceptions for Unity/package-generated folders. The next code-level cleanup should split `UI/Manager` into smaller UI controllers because it currently owns input routing, cooldowns, HUD refresh, mobile controls, camera focus, and match buttons.

## Beginner Note

In Unity, a folder structure is not just organization. Asset paths are serialized into scenes and prefabs. Moving files is safe when done inside Unity because Unity preserves `.meta` GUIDs. Moving files outside Unity can break references if `.meta` files are lost.
