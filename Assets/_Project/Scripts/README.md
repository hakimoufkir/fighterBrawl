# Scripts Folder Guide

This folder is organized by runtime responsibility. Keep new code in the folder that owns the feature instead of placing scripts directly under `Assets/_Project/Scripts`.

## Folder Map

| Folder | Owns | Examples |
| --- | --- | --- |
| `Animation` | Animator state machine behaviours and animation event helpers | `StartMoving`, `StopMoving`, `ResetTrigger` |
| `Combat` | Hitboxes, attacks, damage sources, projectiles | `Attack`, `FistAttack`, `SwordAttack`, `FireBall` |
| `Feedback` | Audio, camera shake, player feedback helpers | `AudioManager`, `AudioData`, `Shake` |
| `Networking` | Netcode setup, RPC bridges, owner-authoritative sync components | `MyNetManager`, `ActionControl`, `OwnerNetworkAnimator`, `OwnerNetworkTransform` |
| `Player` | Player identity, movement, grounding, health owner scripts | `Player`, `PlayerMovement`, `PlayerSetup`, `GroundCheck` |
| `Presentation` | Camera and presentation-level helpers | `CameraMovement`, `PlayerAnimationEvents` |
| `UI` | Match UI, control buttons, local UI state | `Manager`, `LocalPlayerManager` |
| `Utilities` | Small generic behaviours | `DestroySelf` |

## Rules For New Code

- Put gameplay logic beside the system it belongs to.
- Keep network transport/RPC logic in `Networking`.
- Keep UI button orchestration in `UI`; do not put combat rules directly in UI scripts when a combat script should own them.
- Keep visual feedback reusable in `Feedback`.
- Preserve `.meta` files when moving scripts so Unity references do not break.
- Avoid adding more responsibilities to `Manager` unless the feature is truly UI orchestration.

## Refactor Notes

This cleanup intentionally preserves class names and `.meta` GUIDs. Unity scene and prefab references should survive because the script asset GUIDs moved with the files.

The next production-readiness step is to split large coordinator scripts, especially `Manager`, into smaller components:

- `CombatControlsUI`
- `MobileControlsUI`
- `CameraControlsUI`
- `MatchHud`
- `MatchStateController`
