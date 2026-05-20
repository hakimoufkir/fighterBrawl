# Mobile Controls

## 1. Why It Exists

The game needs touch-friendly controls for movement and combat. Joystick Pack handles directional movement, while UI buttons handle actions like attack, jump, guard, sheath, and magic.

The control set also includes a `FOCUS` button that resets the camera toward the opponent during combat. This button is anchored independently from the ability cluster so it behaves better across phone resolutions.

## 2. How It Works

`Manager` controls whether the joystick is visible. `PlayerMovement` reads Joystick Pack values when the joystick object is active. Keyboard input can still work on desktop.

## 3. Runtime Flow

```mermaid
flowchart TD
    Joystick[Joystick Pack UI] --> PlayerMovement
    Keyboard[Keyboard Axes] --> PlayerMovement
    PlayerMovement --> AnimatorFloats[HInput and VInput]
    Buttons[UI Buttons] --> Manager
    Manager --> AnimatorActions[Attack, Guard, Jump, Magic]
    Manager --> CameraFocus[Reset camera focus]
```

## 4. Unity Setup

The scene `Manager` has:

- `useJoystickPack`
- `showJoystickOnDesktop`
- `joystick`

The joystick object comes from Joystick Pack and should contain a `Joystick`-derived component such as `FixedJoystick`.

## 5. Important Scripts

- `Manager`
- `PlayerMovement`
- `CameraMovement`
- Joystick Pack scripts:
  - `Joystick`
  - `FixedJoystick`
  - `FloatingJoystick`
  - `DynamicJoystick`
  - `VariableJoystick`

## 6. Inspector Setup

On `Manager`:

- Assign the joystick object.
- Enable `useJoystickPack`.
- Enable `showJoystickOnDesktop` if you want to test with mouse in editor.

On UI buttons:

- Attack button calls `Manager.Attack`.
- Jump button calls `Manager.Jump`.
- Guard button calls `Manager.Guard`.
- Unguard button calls `Manager.Unguard`.
- Sheath buttons call sheath methods.
- Shoot button calls `Manager.ShootFireBall`.
- Focus button calls `Manager.ResetCameraFocus`; this button is created automatically at runtime when not assigned manually.
- Focus button layout is controlled by `Manager.cameraFocusButtonOffset` and `Manager.cameraFocusButtonSize`.
- Magic/shoot uses `shootButtonDelay` and is now included in `DisableButtons` / `EnableButtons`, so it cannot be spammed while on cooldown.

## 7. Future Scalability

Create an input abstraction:

```csharp
public interface IPlayerInput
{
    float Horizontal { get; }
    float Vertical { get; }
    bool AttackPressed { get; }
}
```

Then support keyboard, mobile, controller, and AI through the same interface.

## 8. Common Bugs

| Bug | Cause |
| --- | --- |
| Joystick visible but no movement | `PlayerMovement.joystick` is not assigned |
| Joystick hidden in editor | `showJoystickOnDesktop` false |
| Keyboard overrides joystick | Joystick inactive or below deadzone |
| Buttons disabled forever | `EnableButtons` coroutine interrupted or control disabled |
| Focus button does nothing | Opponent has not spawned yet or active camera is missing `CameraMovement` |
| Magic can be spammed | `shootButton.interactable` is not being disabled during cooldown |

## 9. Beginner Notes

The joystick is UI. It does not move the player by itself. A movement script must read its `Horizontal` and `Vertical` values.
