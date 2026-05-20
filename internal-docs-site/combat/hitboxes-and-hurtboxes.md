# Hitboxes and Hurtboxes

## 1. Why It Exists

Hitboxes define where attacks can connect. Hurtboxes define what can be hit. Without clear hitbox rules, combat feels unfair.

## 2. How It Works

`Attack.OnTriggerEnter` checks what the attack collider touched. It ignores hits when damage is not active, ignores the local player, and only accepts `Player` or `Shield` tags.

## 3. Runtime Flow

```mermaid
flowchart TD
    AnimationEvent[CanDamage] --> StaticFlag[Attack.canDamage true]
    Hitbox[Attack Trigger Collider] --> OnTriggerEnter
    OnTriggerEnter --> TagCheck{Player or Shield?}
    TagCheck -->|No| Ignore
    TagCheck -->|Yes| NetworkObject[Find target NetworkObject]
    NetworkObject --> DealDamage
```

## 4. Unity Setup

- Attack collider should be marked `Is Trigger`.
- Target player should have tag `Player`.
- Shield collider should have tag `Shield`.
- Rigidbody/collider setup must allow trigger messages.

## 5. Important Scripts

- `Attack`
- `FistAttack`
- `SwordAttack`
- `Player`

## 6. Inspector Setup

For a hitbox child object:

- Collider: enabled or controlled by animation.
- `Is Trigger`: enabled.
- Attack script: attached.
- Damage script fields: assigned or discoverable from parent.

## 7. Future Scalability

Create separate layers:

- `PlayerHurtbox`
- `AttackHitbox`
- `Shield`

Then use Unity's physics collision matrix to prevent unrelated collisions.

## 8. Common Bugs

| Bug | Cause |
| --- | --- |
| `OnTriggerEnter` never fires | Missing Rigidbody, collider disabled, or trigger not enabled |
| Player hits themself | Name/tag ownership check incorrect |
| Block does not trigger | Shield object not tagged `Shield` |
| Wrong player damaged | NetworkObject found on wrong transform root |

## 9. Beginner Notes

Trigger colliders do not physically push objects apart. They only notify scripts that overlap happened.

