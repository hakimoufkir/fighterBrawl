# Prefabs

## Why Prefabs Matter

Prefabs let the game spawn consistent player objects and effects. Multiplayer depends heavily on prefab identity.

## Important Prefabs

| Prefab | Purpose |
| --- | --- |
| `RPG-Character Variant` | Networked player character |
| `Magic fire 1` | Magic projectile |
| Hit particles | Visual feedback when attacks connect |
| Joystick Pack prefabs | Source controls from the joystick package |

## Player Prefab Requirements

The player prefab should contain:

- `NetworkObject`
- `OwnerNetworkAnimator`
- `OwnerNetworkTransform`
- `Animator`
- `Rigidbody`
- `Player`
- `PlayerMovement`
- `PlayerSetup`
- `ActionControl`
- Combat hitbox scripts
- Audio and feedback scripts

## Common Prefab Bugs

- Missing script after renaming or deleting a file.
- Prefab override hides a value changed on the source prefab.
- Player prefab missing from `NetworkManager` config.
- Network prefab not registered for spawned objects.
- Rigidbody movement such as jump does not sync because `OwnerNetworkTransform` is missing.

## Beginner Note

When Netcode spawns a player, it instantiates a prefab. That means the prefab setup must be correct before runtime.
