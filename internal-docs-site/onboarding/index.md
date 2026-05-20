# Onboarding Guide

Welcome to the internal wiki. This section is for getting productive without having to reverse-engineer the project every time.

## What This Game Is

This is a Unity fighting game built around two networked players. Each player controls a character with movement, attacks, guard, jumping, magic, health, win/lose state, and rematch flow.

The project currently uses:

- Unity 6.
- Netcode for GameObjects.
- Unity Transport.
- ParrelSync for local multiplayer testing.
- Joystick Pack for touch-style movement.
- Animator and root-motion style character actions.

## First Mental Model

Think of the game as four layers:

```mermaid
flowchart TD
    Input[Input: keyboard, buttons, joystick] --> Gameplay[Gameplay scripts]
    Gameplay --> Animator[Animator parameters and animation events]
    Animator --> World[Character motion, hitboxes, particles, audio]
    Gameplay --> Network[Netcode RPCs and NetworkAnimator]
    Network --> Remote[Remote player view]
```

When something breaks, ask:

1. Did the local player receive input?
2. Did the correct script update state?
3. Did the Animator receive the right parameter?
4. Did the network path send it to the other peer?
5. Did the prefab/scene references exist at runtime?

## Suggested Reading Order

1. [Getting Started](./getting-started.md)
2. [Project Structure](/architecture/project-structure.md)
3. [Gameplay Loop](/architecture/gameplay-loop.md)
4. [Networking](/architecture/networking.md)
5. [Combat Overview](/combat/)
6. [Animator Setup](/unity/animator.md)
7. [Troubleshooting](/troubleshooting/)

## Screenshot Placeholder

<div class="screenshot-placeholder">
Add screenshot: Unity editor with FightScene open and Manager selected.
</div>

