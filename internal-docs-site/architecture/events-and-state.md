# Events and State

## Why It Exists

The project uses a mix of direct method calls, UI events, animation events, and network RPC events. This page keeps those relationships understandable.

## Event Sources

| Source | Example | Result |
| --- | --- | --- |
| UI Button | Attack button | Calls `Manager.Attack()` |
| Keyboard | Right arrow | Invokes attack button click |
| Joystick | Drag stick | Updates `PlayerMovement` input |
| Animation Event | Attack active frames | Calls `Attack.CanDamage()` |
| Trigger Collider | Hitbox enters opponent | Calls `DealDamage()` |
| RPC | Damage broadcast | Calls `Player.TakeDamage()` on peers |

## State Variables

| Script | State | Meaning |
| --- | --- | --- |
| `Manager` | `disableControl` | Prevents local controls during win/death |
| `Manager` | `isGuarding`, `isArmed` | UI-side action state |
| `Player` | `currentHealth` | Current HP for this local representation |
| `Player` | `isDead`, `isWinner` | End-of-match state |
| `Attack` | `canDamage` | Whether hitboxes currently deal damage |
| `PlayerMovement` | `isGrounded`, `isJumping` | Jump and landing state |

## State Machine Concept

The Animator controller is the most important state machine in the current project. Scripts mostly set parameters; the Animator decides which animation state plays.

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Moving: HInput/VInput
    Idle --> Attack: Attacking trigger
    Idle --> Blocking: IsBlocking true
    Idle --> Jump: IsJumping true
    Attack --> Idle
    Blocking --> Idle: IsBlocking false
    Jump --> Idle: IsGrounded true
    Idle --> Dead: Dead true
    Idle --> Win: Win true
```

## Common Bugs

- A UI bool says the player is guarding, but the Animator bool was reset elsewhere.
- An animation event did not fire because the clip changed or the event was removed.
- A static value such as `Attack.canDamage` affects all instances, not only one player.

