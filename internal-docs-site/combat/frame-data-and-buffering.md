# Frame Data and Input Buffering

## 1. Why It Exists

Frame data makes combat fair and tunable. Input buffering makes controls feel responsive even when the player presses a button slightly early.

## 2. Current Status

The project currently uses delays and animation events rather than a formal frame data system.

Existing timing variables include:

- `jumpButtonDelay`
- `sheathUnsheathDelay`
- `guardUnguardDelay`
- `shootButtonDelay`
- `unarmedAttackButtonDelay`
- `armedAttackExtraDelay`
- `attackOtherButtonDelay`

## 3. Runtime Flow Today

```mermaid
flowchart TD
    Button[Button Press] --> Disable[Disable buttons]
    Disable --> Animation[Play animation]
    Animation --> Coroutine[EnableButtons coroutine]
    Coroutine --> Reenable[Buttons become interactable]
```

## 4. Unity Setup

Timing is mostly configured on the `Manager` object in the scene inspector.

## 5. Important Scripts

- `Manager.EnableButtons`
- `Manager.Attack`
- `Manager.Jump`
- `Manager.Guard`
- `Manager.ShootFireBall`
- `PlayerMovement.Jump`

## 6. Inspector Setup

Tune the delay fields on `Manager` while watching the matching animation clips. If button cooldown ends before the animation recovers, players can interrupt actions too early.

## 7. Future Scalability

Use frame data per move:

| Phase | Meaning |
| --- | --- |
| Startup | Frames before hitbox becomes active |
| Active | Frames where hitbox can damage |
| Recovery | Frames before player can act again |
| Hitstun | Defender lockout after being hit |
| Blockstun | Defender lockout after blocking |

Input buffering design:

```csharp
public class InputBuffer
{
    public string bufferedAction;
    public float expiresAt;
}
```

## 8. Common Bugs

- Cooldown feels unrelated to animation.
- Player mashes and actions disappear.
- Attack windows activate too early or too late.
- Network delay makes client action timing feel different.
- Jump animation syncs but vertical motion does not if transform networking is missing.

## 9. Beginner Notes

Fighting games are timing games. Even if a move looks right visually, it also needs clear gameplay timing.
