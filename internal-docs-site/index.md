---
layout: home

hero:
  name: Fighting Game Internal Wiki
  text: Developer handbook for the Unity multiplayer fighting game
  tagline: Learn how the project works, why systems exist, and how to extend them without guessing.
  actions:
    - theme: brand
      text: Start Onboarding
      link: /onboarding/
    - theme: alt
      text: Architecture
      link: /architecture/
    - theme: alt
      text: Troubleshooting
      link: /troubleshooting/

features:
  - title: Architecture Handbook
    details: Understand project structure, gameplay flow, networking, animation, state, and runtime ownership.
  - title: Gameplay Systems
    details: Combat, controls, health, visual feedback, UI, and future AI are explained as maintainable systems.
  - title: Beginner Friendly
    details: Pages include beginner notes, Unity setup steps, inspector references, common bugs, and diagrams.
---

## Current Project Status

This project is a Unity 6 fighting game using Netcode for GameObjects, Animator-driven character actions, mobile UI controls, and Joystick Pack movement input.

The current focus is turning the original local/mobile fighting prototype into a maintainable multiplayer project. Recent work includes:

- Netcode package migration and runtime `NetworkManager` setup.
- ParrelSync-based host/client testing.
- Owner-authoritative `NetworkAnimator` for client-to-host animation sync.
- Joystick Pack integration for local player movement.
- Rider integration package added to improve Unity IDE support.

## Main Systems

| System | Purpose | Start Here |
| --- | --- | --- |
| Networked Player | Spawns and identifies local/opponent characters | [Networking](/architecture/networking.md) |
| Combat | Handles attacks, hit detection, blocking, and damage | [Combat Overview](/combat/) |
| Animation | Drives movement, attacks, hit reactions, magic, win/death | [Animator Setup](/unity/animator.md) |
| Mobile Controls | Buttons plus Joystick Pack movement | [Mobile Controls](/mobile-controls/) |
| UI/HUD | Health bars, win/lose counters, rematch, buttons | [UI/UX](/ui-ux/) |
| VFX/Feedback | Hit particles, camera shake, magic effects, audio cues | [Visual Effects](/visual-effects/) |

## Quick Links

- [Getting Started](/onboarding/getting-started.md)
- [Project Structure](/architecture/project-structure.md)
- [Gameplay Loop](/architecture/gameplay-loop.md)
- [Combat System](/combat/)
- [Unity Setup Checklist](/unity/)
- [Common Bugs](/troubleshooting/common-mistakes.md)
- [Glossary](/glossary/)
- [Changelog](/maintenance/changelog.md)

## Development Roadmap

| Phase | Goal | Notes |
| --- | --- | --- |
| Now | Stabilize multiplayer sync | Confirm host and client see the same movement, attacks, magic, blocking, damage, death, and rematch flow. |
| Next | Formalize combat rules | Define frame data, hitstun, blockstun, combo rules, and input buffering. |
| Soon | Improve character pipeline | Document Mixamo import, avatar setup, animation retargeting, and controller expansion. |
| Later | Add AI opponents | Build enemy states, distance checks, action selection, and difficulty tuning. |
| Later | Expand UX | Character select, timers, match rounds, pause/settings, and better feedback. |

## How To Use This Wiki

Read the onboarding pages first if you are opening the project after a break. Use the system pages when you change a feature. Each gameplay page follows the same pattern:

1. Why the system exists.
2. How it works.
3. Runtime flow.
4. Unity setup.
5. Important scripts.
6. Inspector setup.
7. Future scalability.
8. Common bugs.
9. Beginner notes.

