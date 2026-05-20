# Architecture Overview

The project architecture is gameplay-first: Unity scene objects and prefabs hold references, scripts coordinate behavior, Animator controllers drive character presentation, and Netcode replicates player state.

## High-Level Diagram

```mermaid
flowchart LR
    Scene[FightScene] --> Manager[Manager]
    Scene --> Net[NetworkManager + UnityTransport]
    Net --> PlayerPrefab[RPG-Character Variant]
    PlayerPrefab --> Player[Player]
    PlayerPrefab --> Movement[PlayerMovement]
    PlayerPrefab --> Setup[PlayerSetup]
    PlayerPrefab --> Action[ActionControl]
    PlayerPrefab --> Animator[Animator + OwnerNetworkAnimator]
    Manager --> UI[HUD and Buttons]
    UI --> Movement
    UI --> Animator
    Action --> RPCs[RPCs]
    RPCs --> RemotePlayers[Remote Player Copies]
```

## Core Architectural Ideas

| Idea | Meaning |
| --- | --- |
| Scene owns match UI | `FightScene` contains menus, HUD, buttons, and the network bootstrap objects. |
| Prefab owns player behavior | The player prefab contains movement, combat, networking, animation, health, audio, and setup scripts. |
| Owner controls local character | The local player reads input and drives its own Animator. |
| Server relays important gameplay | Damage, blocking, reset, magic spawn requests, and ratio updates flow through RPCs. |
| Animator is the presentation hub | Many gameplay actions are visible because Animator parameters trigger clips and events. |

## Where To Start When Debugging

1. Is the object in the scene or spawned from a prefab?
2. Is the script enabled for the local player?
3. Is the object named `local player` or `oponent` as expected?
4. Is the Animator parameter changing?
5. Is the RPC or `NetworkAnimator` path correct?

