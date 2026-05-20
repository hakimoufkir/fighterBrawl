# Changelog

## 2026-05-17

### Script Structure Cleanup

- Reorganized top-level assets into `_Project`, `_ThirdParty`, and `_Dependencies`.
- Kept `Assets/Plugins/Android`, `Assets/Resources`, and `Assets/DefaultNetworkPrefabs.asset` at root as Unity/package-generated exceptions.
- Reorganized `Assets/_Project/Scripts` into feature folders: `Animation`, `Combat`, `Feedback`, `Networking`, `Player`, `Presentation`, `UI`, and `Utilities`.
- Moved scripts together with their `.meta` files to preserve Unity references.
- Added `Assets/README.md` and `Assets/_Project/Scripts/README.md` with folder ownership rules and future refactor notes.
- Removed stray IDE metadata from inside `Assets` so Unity does not import Rider project files.
- Updated project structure and onboarding documentation to match the new layout.

### Camera Focus Reset

- Added a runtime `FOCUS` button for combat controls.
- Reworked `CameraMovement` so the local camera follows the player while looking toward the opponent instead of continuously rotating.
- Added `Manager.ResetCameraFocus`, also available from the `C` key in editor/desktop testing.
- Documented the camera focus control in UI, mobile controls, and architecture data flow pages.

### Jump Network Sync

- Added `OwnerNetworkTransform` for owner-authoritative player transform replication.
- Added `OwnerNetworkTransform` to the networked player prefab so Rigidbody jump movement syncs from client to host and host to client.
- Documented why jump needs transform sync in addition to Animator sync.

### Mobile Focus Button and Cooldown Fix

- Rebuilt the runtime `FOCUS` button as an independent canvas utility button instead of cloning an ability button.
- Added `cameraFocusButtonOffset` and `cameraFocusButtonSize` tuning fields to `Manager`.
- Re-enabled cooldown behavior for the magic/shoot button by including `shootButton.interactable` in the disable/re-enable flow.

### Documentation Website Created

- Added VitePress internal documentation website.
- Added homepage, onboarding, architecture, combat, Unity setup, character pipeline, controls, AI, VFX, UI/UX, troubleshooting, glossary, and maintenance pages.
- Added Mermaid diagrams for gameplay loop, data flow, combat, state, networking, and future AI.

### Networked Animation Notes

- Documented owner-authoritative animator flow for client-to-host visibility.
- Documented the rule to use `NetworkAnimator.SetTrigger` for replicated triggers.

### Joystick Pack Notes

- Documented Joystick Pack integration through `Manager` and `PlayerMovement`.
- Documented desktop joystick testing with `showJoystickOnDesktop`.
