# Scenes

## Why Scenes Matter

Scenes are Unity's saved world files. They contain placed objects, UI, lights, cameras, managers, and serialized references.

## Main Scene: `FightScene`

`FightScene` is the gameplay scene. It owns the match UI and network startup flow.

## Runtime Flow

1. Scene loads.
2. `MyNetManager` prepares network configuration.
3. User chooses Host or Join.
4. Netcode spawns player prefabs.
5. `Manager` finds the local player and enables controls.

## Common Scene Bugs

- A reference was assigned in one scene but not another.
- Duplicate `NetworkManager` objects exist.
- The wrong scene was added to build settings.
- Scene camera remains active while player camera is active.

## Beginner Note

A prefab is reusable. A scene is a saved level/screen. If a value is changed on a scene object, it does not automatically update the prefab.

