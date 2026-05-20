# Combat System

## 1. Why It Exists

The combat system turns player actions into fighting game outcomes: attacks, blocks, hit reactions, damage, death, wins, and rematches.

## 2. How It Works

The current combat system is Animator-led. UI input triggers Animator states. Animation events open damage windows. Attack colliders detect the opponent. Damage is sent through `ActionControl` RPCs so both peers update consistently.

```mermaid
flowchart TD
    Input[Attack Button or Key] --> ManagerAttack[Manager.Attack]
    ManagerAttack --> AttackNumber[Set AttackNO]
    ManagerAttack --> Trigger[NetworkAnimator Attacking]
    Trigger --> Animation[Attack Animation]
    Animation --> DamageWindow[Animation Event: CanDamage]
    DamageWindow --> Collider[Hitbox Collider]
    Collider --> AttackScript[Attack Script]
    AttackScript --> RPC[ActionControl Damage/Block RPC]
    RPC --> Player[Player.TakeDamage or BlockAttack]
```

## 3. Runtime Flow

1. Player presses attack.
2. `Manager.Attack()` chooses `AttackNO`.
3. `NetworkAnimator.SetTrigger("Attacking")` starts an attack animation.
4. Animation event enables `Attack.canDamage`.
5. Hitbox collider overlaps opponent player or shield.
6. `FistAttack` or `SwordAttack` calls `ActionControl`.
7. All peers receive the damage/block result.
8. Health bar and hit reaction update.

## 4. Unity Setup

Combat depends on:

- Player prefab with attack hitbox colliders.
- Opponent objects tagged `Player`.
- Shield objects tagged `Shield`.
- Animator controller with attack states and events.
- `ActionControl` on the player root.
- Network object id available from the target root.

## 5. Important Scripts

| Script | Role |
| --- | --- |
| `Manager` | Reads button/key actions and triggers attacks |
| `Attack` | Base trigger logic and damage window |
| `FistAttack` | Fist damage and deflect behavior |
| `SwordAttack` | Sword damage and deflect behavior |
| `Player` | Health, damage, block, win/death |
| `ActionControl` | Network RPC bridge |

## 6. Inspector Setup

For each player:

- Attack colliders should be on child objects that move with the animated body/weapon.
- Attack scripts should reference `ActionControl`, `Animator`, and `NetworkAnimator`, or rely on fallback lookup.
- Shields should have a collider and `Shield` tag.
- The root object should have `NetworkObject`.

## 7. Future Scalability

Move toward data-driven attacks:

```csharp
[System.Serializable]
public class AttackData
{
    public string name;
    public int damage;
    public int startupFrames;
    public int activeFrames;
    public int recoveryFrames;
    public float pushback;
}
```

This would let you tune attacks without hardcoding values inside `FistAttack` and `SwordAttack`.

## 8. Common Bugs

| Bug | Why It Happens |
| --- | --- |
| Attack animation plays but no damage | Animation event did not enable `Attack.canDamage` |
| Damage applies multiple times | Damage window not closed or collider re-enters |
| Client attack invisible to host | Trigger was set on local Animator instead of `NetworkAnimator` |
| Shield never blocks | Shield tag or collider missing |

## 9. Beginner Notes

A hitbox is the attacking collider. A hurtbox is the area that can be hit. In this project, the player body and shield tags act as the target checks.

