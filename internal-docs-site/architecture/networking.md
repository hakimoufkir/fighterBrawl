# Networking

## Why It Exists

Networking lets the host and client see the same match. Without it, each build would only see its own local player actions.

## Current Networking Stack

| Piece | Role |
| --- | --- |
| Netcode for GameObjects | Spawning, ownership, RPCs, network identities |
| Unity Transport | Low-level connection transport |
| `NetworkManager` | Starts host/client and spawns players |
| `MyNetManager` | UI/startup helper and LAN discovery |
| `PlayerSetup` | Registers local and opponent player objects |
| `ActionControl` | Sends gameplay RPCs |
| `OwnerNetworkAnimator` | Lets the owning client replicate Animator state |
| `OwnerNetworkTransform` | Lets the owning client replicate character position/rotation, including Rigidbody jump movement |

## Ownership Model

Each player owns their own spawned character. That owner is allowed to drive local input and Animator changes.

```mermaid
flowchart LR
    ClientInput[Client Input] --> LocalAnimator[Client Animator]
    ClientInput --> LocalTransform[Client Transform / Rigidbody]
    LocalAnimator --> OwnerNetAnim[OwnerNetworkAnimator]
    LocalTransform --> OwnerNetTransform[OwnerNetworkTransform]
    OwnerNetAnim --> Server[Server/Host]
    OwnerNetTransform --> Server
    Server --> OtherClient[Other Player View]
```

## Important Scripts

### `MyNetManager`

Starts host/client, configures `UnityTransport`, assigns the player prefab, hides or resets menu UI, and performs simple LAN discovery.

### `PlayerSetup`

Runs on network spawn. It:

- Registers the player with `Manager`.
- Names owned player `local player`.
- Names non-owned player `oponent`.
- Disables local-only components on remote player copies.
- Assigns opponent references for rotation/facing.

### `ActionControl`

Wraps gameplay operations in RPCs:

- Damage.
- Blocking.
- Ratio text.
- Shooting.
- Reset/rematch.

### `OwnerNetworkAnimator`

Overrides Netcode's animator authority so the owning player controls animation replication. This is important because the game lets clients drive their own character actions.

### `OwnerNetworkTransform`

Overrides Netcode's transform authority so the owning player controls transform replication. This is required for jumps because `PlayerMovement.Jump()` applies a local Rigidbody impulse. Without owner transform sync, one peer may see the jump animation but not the actual upward movement.

## Common Bugs

| Symptom | Cause | Fix |
| --- | --- | --- |
| Host sees itself but client cannot act remotely | Animator is server-authoritative | Use owner-authoritative animator |
| Client actions do not damage host | Client changed local state only | Send an RPC through `ActionControl` |
| Jump animation plays but remote player stays on ground | Rigidbody movement is local only | Ensure player prefab has `OwnerNetworkTransform` |
| Remote object still accepts input | Owner checks missing | Disable local-only components for non-owner |
| Player not found | Name or registration timing issue | Check `PlayerSetup.OnNetworkSpawn()` |

## Future Scalability

Long term, separate pure gameplay state from visual Animator state. For competitive fighting games, server-authoritative hit validation is more secure, while owner-authoritative animation feels responsive during prototyping.
