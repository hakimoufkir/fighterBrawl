# Documentation Maintenance Rules

This wiki should evolve with the game.

## Auto-Maintenance Rule

Whenever a feature is implemented or modified:

1. Update the system page.
2. Update architecture pages if ownership, flow, or dependencies changed.
3. Update diagrams if runtime flow changed.
4. Add troubleshooting notes for new common bugs.
5. Add a changelog entry.

## Definition Of Done For Gameplay Changes

A gameplay change is not done until:

- Host and client behavior were considered.
- Unity setup is documented.
- Important scripts are listed.
- Inspector references are documented.
- Beginner notes explain the concept.
- Common bugs are captured.

## Page Template

Use this structure for new gameplay systems:

```md
# System Name

## 1. Why It Exists
## 2. How It Works
## 3. Runtime Flow
## 4. Unity Setup
## 5. Important Scripts
## 6. Inspector Setup
## 7. Future Scalability
## 8. Common Bugs
## 9. Beginner Notes
```

