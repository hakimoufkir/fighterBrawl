# Character Pipeline

## 1. Why It Exists

The character pipeline explains how to add or update fighters without breaking animation, hitboxes, or networking.

## 2. How It Works

Characters are imported, rigged as humanoid when possible, connected to an avatar, assigned an Animator Controller, and placed into the player prefab structure.

## 3. Runtime Flow

```mermaid
flowchart TD
    Model[Character Model] --> Rig[Rig Import Settings]
    Rig --> Avatar[Avatar]
    Avatar --> Animator[Animator Controller]
    Animator --> Prefab[Player Prefab]
    Prefab --> Network[Networked Spawn]
```

## 4. Unity Setup

For Mixamo-style humanoid characters:

1. Import model into Unity.
2. Select model asset.
3. Set Rig type to `Humanoid`.
4. Configure avatar if needed.
5. Import animations.
6. Make sure clips use the same avatar/rig type.
7. Assign Animator Controller.
8. Test idle, movement, attack, hit, death, and magic states.

## 5. Important Assets

- Player model prefab.
- Player Animator Controller.
- Animation clips.
- Avatar.
- Player prefab variant.

## 6. Inspector Setup

Check:

- Animator component has the correct controller.
- Avatar is valid.
- Apply Root Motion matches the movement design.
- Hitboxes follow the correct bones/weapon objects.

## 7. Future Scalability

Create one base character prefab and multiple visual child variants. Keep networking and gameplay scripts on the base root.

## 8. Common Bugs

- T-pose at runtime means avatar/controller mismatch.
- Animation plays with wrong scale due to import settings.
- Root motion moves differently after replacing clips.
- Weapon hitbox no longer follows the hand.

## 9. Beginner Notes

An avatar is Unity's map from a model's bones to a humanoid skeleton. Retargeting works only when Unity understands that map.

