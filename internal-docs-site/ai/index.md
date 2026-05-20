# AI Systems

## 1. Why It Exists

AI will let the game support single-player practice, enemy opponents, tutorials, and automated testing.

## 2. Current Status

The current project does not yet have a full enemy AI system. This page documents the planned architecture so future work has a clear direction.

## 3. Proposed Runtime Flow

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Approach: opponent far
    Approach --> Attack: in range
    Attack --> Recover
    Recover --> Defend: opponent attacking
    Defend --> Idle: safe
    Approach --> Retreat: low health
    Retreat --> Idle
```

## 4. Unity Setup

Future AI characters should use the same player prefab systems where possible:

- Same Animator Controller.
- Same combat scripts.
- Same hitboxes.
- Same health and damage flow.
- Different input provider.

## 5. Important Future Scripts

Recommended scripts:

- `AIController`
- `AIDecisionBrain`
- `AIMovePlanner`
- `AICombatPlanner`
- `AIDifficultyProfile`

## 6. Inspector Setup

Future AI settings:

- Aggression.
- Reaction delay.
- Preferred range.
- Block chance.
- Combo chance.
- Magic chance.

## 7. Future Scalability

Do not make AI directly call random Animator triggers everywhere. Make AI produce the same inputs that a player would produce. This keeps systems reusable.

## 8. Common Bugs To Expect

- AI attacks from outside range.
- AI blocks forever.
- AI ignores cooldowns.
- AI calls methods that only work for local owners.
- AI behavior differs in networked matches.

## 9. Beginner Notes

AI is not magic. It is a script choosing actions based on state: distance, health, cooldowns, opponent animation, and difficulty.

