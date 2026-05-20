# Gameplay Loop

## Why It Exists

The gameplay loop defines what happens from the moment players enter a match until one wins, dies, or rematches.

## Current Runtime Flow

```mermaid
sequenceDiagram
    participant User
    participant Manager
    participant NetworkManager
    participant PlayerPrefab
    participant Animator
    participant ActionControl

    User->>Manager: Host or Join
    Manager->>NetworkManager: StartHost or StartClient
    NetworkManager->>PlayerPrefab: Spawn player object
    PlayerPrefab->>PlayerSetup: OnNetworkSpawn
    PlayerSetup->>Manager: Register local/opponent player
    User->>Manager: Press button or move joystick
    Manager->>Animator: Set action parameter
    Animator->>PlayerPrefab: Animation/root motion/events
    PlayerPrefab->>ActionControl: Damage, block, reset, magic
    ActionControl->>NetworkManager: RPCs to server/clients
```

## Match Loop

1. Player starts host or client.
2. Netcode spawns a player prefab for each connected player.
3. `PlayerSetup` names the local owned object `local player`.
4. Remote players are named `oponent`.
5. `Manager` finds the local player and enables controls.
6. Inputs modify movement, Animator parameters, and combat state.
7. Attacks use hitboxes and RPCs to apply effects to both peers.
8. Health reaches zero, triggering win/death state.
9. Rematch resets all players through `ActionControl`.

## Common Bugs

| Symptom | Likely Cause |
| --- | --- |
| Controls do not show | `Manager.localPlayer` not found or `disableControl` true |
| One side sees actions but the other does not | Ownership or network animator authority issue |
| Health updates only locally | Damage RPC not called or wrong network object id |
| Opponent rotation wrong | `PlayerMovement.oponent` not assigned |

