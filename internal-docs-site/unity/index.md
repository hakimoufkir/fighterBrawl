# Unity Setup

This section documents how the Unity project is configured.

## Core Scene

The main playable scene is:

- `Assets/_Project/Scenes/FightScene.unity`

This scene contains:

- Match menu.
- HUD.
- Control buttons.
- Joystick Pack object.
- Manager objects.
- NetworkManager setup.
- Camera and environment.

## Setup Checklist

| Area | Check |
| --- | --- |
| Scene | `FightScene` opens without missing script errors |
| Manager | UI and button references assigned |
| NetworkManager | Player prefab assigned |
| Player prefab | Has `NetworkObject`, `OwnerNetworkAnimator`, `Player`, `PlayerMovement`, `PlayerSetup`, `ActionControl` |
| Tags | Player and Shield tags used correctly |
| Physics | Trigger colliders fire for attack hitboxes |
| Animator | Parameters match script names exactly |

## Screenshot Placeholder

<div class="screenshot-placeholder">
Add screenshot: FightScene hierarchy with Manager, NetworkManager, Canvas, and player prefab reference visible.
</div>
