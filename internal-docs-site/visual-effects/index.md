# Visual Effects

## 1. Why It Exists

VFX makes combat readable. Players need to feel hits, blocks, magic, victory, and defeat.

## 2. How It Works

The project uses particles, camera shake, audio cues, and Animator-driven effects.

## 3. Runtime Flow

```mermaid
flowchart TD
    CombatEvent[Combat Event] --> PlayerScript[Player]
    PlayerScript --> Particles[Instantiate particles]
    PlayerScript --> Audio[AudioManager.PlaySFX]
    PlayerScript --> Shake[Shake.ShakeCam]
    Magic[Magic Fireball] --> Explosion[Explosion prefab]
```

## 4. Unity Setup

Visual effect references are usually assigned on `Player` or projectile prefabs:

- `fistHitParticle`
- `swordHitParticle`
- `hitHolder`
- `fireBall`
- Explosion prefab on `FireBall`
- Camera with `Shake`

## 5. Important Scripts

- `Player.TakeDamage`
- `Player.Shooting`
- `FireBall`
- `Shake`
- `AudioManager`
- Animation event scripts for swing, jump, land, death, power-up sounds

## 6. Inspector Setup

Check:

- Particle prefabs are assigned.
- Particle holders exist on the character.
- Camera has the shake script.
- Audio data contains matching SFX names.

## 7. Future Scalability

Create a central feedback system:

```csharp
public enum FeedbackType
{
    FistHit,
    SwordHit,
    Block,
    MagicImpact,
    Death
}
```

Then one system can play particles, audio, camera shake, and hitstop together.

## 8. Common Bugs

- Effect spawns at wrong position because holder is missing.
- Camera shake null reference because remote player has no active camera.
- Particles appear only locally because event was not networked.
- Audio key typo means no sound plays.

## 9. Beginner Notes

Feedback should follow gameplay. First make the hit correct, then make the hit feel good.

