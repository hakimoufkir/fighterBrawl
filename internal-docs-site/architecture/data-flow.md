# Data Flow

## Why It Exists

Data flow explains which script owns a value, who reads it, and how it reaches the other player.

## Input To Animation

```mermaid
flowchart TD
    Keyboard[Keyboard Input] --> PlayerMovement
    Joystick[Joystick Pack] --> PlayerMovement
    Buttons[UI Buttons] --> Manager
    PlayerMovement --> AnimFloats[Animator HInput and VInput]
    Manager --> AnimBools[Animator Armed, IsBlocking]
    Manager --> AnimTriggers[NetworkAnimator Attacking, Magic]
    Manager --> Camera[CameraMovement ResetFocus]
    AnimFloats --> Controller[Player Animator Controller]
    AnimBools --> Controller
    AnimTriggers --> Controller
```

## Combat To Health

```mermaid
flowchart TD
    AttackClip[Attack Animation] --> Event[Animation Event enables damage]
    Event --> Hitbox[Attack Collider]
    Hitbox --> AttackScript[Attack / FistAttack / SwordAttack]
    AttackScript --> ActionControl
    ActionControl --> ServerRpc[Server RPC if client]
    ServerRpc --> ClientsRpc[Clients and Host RPC]
    ClientsRpc --> PlayerTakeDamage[Player.TakeDamage]
    PlayerTakeDamage --> HealthBar[HUD health bar]
    PlayerTakeDamage --> HitReaction[NetworkAnimator GotHit]
```

## Networking Data Rules

| Data | Owner | Replication Method |
| --- | --- | --- |
| Movement input floats | Player owner | Owner-authoritative `NetworkAnimator` |
| Attack trigger | Player owner | `NetworkAnimator.SetTrigger` |
| Damage | Attacker action script | `ActionControl` RPCs |
| Health UI | Local representation | Updated by RPC result |
| Rematch reset | Any player action | `ActionControl` RPCs |
| Ratio text | Player owner | `ActionControl` RPCs |
| Camera focus | Local player only | `Manager.ResetCameraFocus` calls local `CameraMovement` |

## Beginner Note

Do not assume that changing a variable on one computer changes it on the other. In multiplayer, every important gameplay result needs an explicit network path.
