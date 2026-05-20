# Animator Setup

## Why It Exists

The Animator is the visual and timing center of the character. It plays movement, attack, block, jump, hit, win, death, and magic animations.

## Important Parameters

| Parameter | Type | Used For |
| --- | --- | --- |
| `HInput` | Float | Horizontal movement blend |
| `VInput` | Float | Vertical movement blend |
| `Armed` | Bool | Sword/sheath state |
| `IsBlocking` | Bool | Guard state |
| `IsJumping` | Bool | Jump state |
| `IsGrounded` | Bool | Landing state |
| `AttackNO` | Int | Attack variant |
| `HitNO` | Int | Hit reaction variant |
| `Attacking` | Trigger | Attack start |
| `Magic` | Trigger | Magic cast |
| `GotHit` | Trigger | Hit reaction |
| `Dead` | Bool | Death state |
| `Win` | Bool | Victory state |

## Runtime Flow

```mermaid
flowchart TD
    Script[Script sets Animator parameter] --> Controller[Animator Controller]
    Controller --> Clip[Animation Clip]
    Clip --> Events[Animation Events]
    Events --> Scripts[Gameplay Scripts]
```

## Network Animator Rule

Triggers that must be seen by the other peer should use:

```csharp
networkAnimator.SetTrigger("Attacking");
```

Direct `animator.SetTrigger` only changes the local Animator and may not replicate.

## Common Animator Bugs

- Parameter name typo.
- Trigger set on local Animator instead of `NetworkAnimator`.
- Transition condition missing.
- Animation event calls method that no longer exists.
- Root motion moves player locally but is not visible remotely.

## Beginner Note

An Animator Controller is a state machine. Scripts set parameters, then the state machine decides which animation should play.

