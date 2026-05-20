# Attacks and Combos

## 1. Why It Exists

Attacks are the core verbs of a fighting game. Combos let multiple attacks connect in sequence and create player expression.

## 2. How It Works

The current project uses a simple attack counter in `Manager.currentAttackCount` and randomized `AttackNO` values. The Animator controller decides which attack state to play.

## 3. Runtime Flow

```mermaid
sequenceDiagram
    participant Player
    participant Manager
    participant Animator
    participant AttackCollider

    Player->>Manager: Press attack
    Manager->>Manager: currentAttackCount++
    Manager->>Animator: SetInteger AttackNO
    Manager->>Animator: NetworkAnimator.SetTrigger Attacking
    Animator->>AttackCollider: Enable damage through animation event
    AttackCollider->>Manager: Buttons disabled then re-enabled after delay
```

## 4. Unity Setup

- `AttackNO` must exist in the Animator controller.
- `Attacking` trigger must exist in the Animator controller.
- Attack clips need animation events for damage windows.
- UI attack button must call `Manager.Attack()`.

## 5. Important Scripts

- `Manager.Attack()`
- `Attack.CanDamage()`
- `Attack.CantDamage()`
- Animation event helper scripts under `Assets/_Project/Scripts/Animation`

## 6. Inspector Setup

Check:

- Attack button `OnClick` points to `Manager.Attack`.
- Attack hitboxes are disabled/passive outside active frames.
- Animator transitions are listening for `Attacking` and `AttackNO`.

## 7. Future Scalability

For real combos, replace random attack selection with a combo table:

```csharp
public enum AttackInput
{
    Light,
    Heavy,
    Special
}
```

Then store transitions like `Light -> Light -> Heavy`.

## 8. Common Bugs

- Random attack selection makes tuning hard.
- Button cooldown and animation recovery can drift apart.
- Missing animation events make attacks look correct but never hit.

## 9. Beginner Notes

An animation can look like a punch, but the game only treats it as a punch if scripts and colliders say it is active.
