# Tags, Layers, and Physics

## Tags

Current combat checks rely on tags:

| Tag | Purpose |
| --- | --- |
| `Player` | Target can be damaged |
| `Shield` | Target blocks/deflects |

## Layers

The current project can be improved by adding dedicated layers for combat. Recommended future layers:

- `Player`
- `Hurtbox`
- `Hitbox`
- `Shield`
- `Projectile`

## Physics

Attack hitboxes rely on trigger events:

```csharp
private void OnTriggerEnter(Collider other)
{
    // Hit detection happens here.
}
```

At least one object involved in trigger collision usually needs a Rigidbody for reliable trigger messages.

## Common Physics Bugs

- Collider is not marked `Is Trigger`.
- Rigidbody missing.
- Physics layer matrix blocks the collision.
- Object is disabled during the active frame.
- Collider is on a child but script expects root data.

