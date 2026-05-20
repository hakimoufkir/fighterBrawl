# Damage and Blocking

## 1. Why It Exists

Damage decides who wins. Blocking gives the defender a way to reduce or avoid damage and creates a second layer of decision-making.

## 2. How It Works

When an attack hits a player target, it calls `ActionControl.Damage`. When it hits a shield target, it triggers deflect feedback and calls `ActionControl.Block`.

## 3. Runtime Flow

```mermaid
flowchart TD
    AttackHit[Attack hits collider] --> IsShield{Shield tag?}
    IsShield -->|No| Damage[ActionControl.Damage]
    IsShield -->|Yes| Block[ActionControl.Block]
    Damage --> PlayerTakeDamage[Player.TakeDamage]
    Block --> PlayerBlock[Player.BlockAttack]
    PlayerTakeDamage --> Health[Update health bar]
    PlayerTakeDamage --> Zero{Health zero?}
    Zero -->|Yes| DieWin[Die for owner / Win for opponent]
```

## 4. Unity Setup

- Health bars must be present in the scene with expected names.
- `Player.maxHealth` sets total health.
- `Player.currentHealth` is reset in `ResetAll`.
- Shield mesh/collider references must be assigned.

## 5. Important Scripts

- `Player.TakeDamage`
- `Player.BlockAttack`
- `Player.Die`
- `Player.Win`
- `ActionControl.Damage`
- `ActionControl.Block`

## 6. Inspector Setup

On player prefab:

- `shieldCollider` assigned.
- `shield` mesh renderer assigned.
- `hitHolder` and `blockHolder` assigned if used for effects.
- Hit particles assigned.
- `maxHealth` tuned.

## 7. Future Scalability

Add a `DamageInfo` object:

```csharp
public struct DamageInfo
{
    public int amount;
    public string source;
    public bool blocked;
    public float hitstunSeconds;
}
```

This makes it easier to add armor, counter hits, chip damage, and different hit reactions.

## 8. Common Bugs

- Health bar object names changed, so `GameObject.Find` fails.
- `currentHealth` updates differently on each peer.
- Hit reaction trigger uses local Animator instead of network animator.
- Death and win state both trigger if ownership checks are wrong.

## 9. Beginner Notes

Health is gameplay state. The health bar is UI. Keep those separate in your mind: one is the value, the other is how the value is displayed.

