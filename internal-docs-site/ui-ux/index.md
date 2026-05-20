# UI/UX

## 1. Why It Exists

UI lets the player start matches, control the character, read health, see wins/losses, and rematch.

## 2. How It Works

The `Manager` script owns most gameplay UI references. `MyNetManager` owns connection/start menu UI.

The gameplay controls also include a runtime-created `FOCUS` button. This button resets the local camera so it looks from the player toward the opponent again. It exists because the camera view must stay fair in multiplayer: both players should be able to quickly recover a useful combat view.

`FOCUS` is a utility control, not a combat ability. It is created as its own top-right canvas button so it does not inherit cooldown behavior or mobile positioning from attack/magic buttons.

## 3. Runtime Flow

```mermaid
flowchart TD
    Menu[Host/Join UI] --> MyNetManager
    MyNetManager --> NetworkStart[StartHost/StartClient]
    NetworkStart --> HideMenu[Hide menu UI]
    PlayerSpawn[Player Spawn] --> Manager
    Manager --> Controls[Enable controls]
    Controls --> FocusButton[FOCUS camera button]
    PlayerHealth[Player health] --> HUD[Health bars and ratio text]
```

## 4. Unity Setup

UI objects should be connected in the scene Inspector. Important object names are currently used for health lookup:

- `local player health`
- `local player health holder`
- `local player ratio`
- `oponent health`
- `oponent health holder`
- `oponent ratio`

## 5. Important Scripts

- `Manager`
- `MyNetManager`
- `Player.SetupHealthBar`
- `Player.SetHealthBar`
- `Player.RefreshRatio`
- `Manager.ResetCameraFocus`
- `CameraMovement.ResetFocus`

## 6. Inspector Setup

On `Manager`, assign all button and text fields. On `MyNetManager`, assign host/join/cancel/enter/rematch/exit/waiting/win/lose UI objects.

The focus button can be assigned manually through `cameraFocusButton`, but the current implementation creates it automatically if the field is empty. Its position is controlled by `cameraFocusButtonOffset` and its size by `cameraFocusButtonSize` on `Manager`.

## 7. Future Scalability

Split UI into smaller presenters:

- `MainMenuUI`
- `MatchHUD`
- `MobileControlsUI`
- `ResultUI`
- `SettingsUI`
- `CameraControlsUI`

This prevents `Manager` from becoming responsible for everything.

## 8. Common Bugs

- Button is visible but not interactable.
- Button has no `OnClick` handler.
- Health object name changed, breaking `GameObject.Find`.
- UI stays hidden after disconnect.
- Rematch button appears only on one peer.
- Focus button appears but does nothing because no local player, opponent, or active camera exists yet.
- Focus button overlaps combat buttons if `cameraFocusButtonOffset` is tuned too close to the bottom-right controls.

## 9. Beginner Notes

A button has two pieces: the visual GameObject and the `OnClick` event. Seeing a button does not mean it calls anything.
