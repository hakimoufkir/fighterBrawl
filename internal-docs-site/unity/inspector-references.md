# Inspector References

## Why They Matter

Many project scripts use public or serialized fields. Unity saves these references in the scene or prefab. If they are empty, scripts often fail at runtime.

## Manager References

`Manager` should reference:

- Joystick object.
- Control panel.
- Life panel.
- Jump, attack, guard, sheath, rematch, shoot, sound buttons.
- Win/lose status text.
- Attack button icons.
- Shoot animator.

## Player References

`Player` should reference:

- `Manager` or be able to find it.
- Shield collider and shield renderer.
- Health UI at runtime.
- Hit effect holders.
- Particle prefabs.
- Fireball spawn transform.
- Fireball prefab.

## Beginner Debug Method

When you get a null reference:

1. Read the Console line number.
2. Open the script at that line.
3. Identify the variable that is null.
4. Select the object in Unity.
5. Check whether the field is assigned in Inspector.

