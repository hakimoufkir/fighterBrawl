# Getting Started

## Open The Project

1. Open Unity Hub.
2. Add/open the project folder.
3. Use the Unity version listed in `ProjectSettings/ProjectVersion.txt`.
4. Wait for package resolution to finish.
5. Open `Assets/_Project/Scenes/FightScene.unity`.

## IDE Setup

The project manifest includes Unity's Rider integration package. If Rider does not show Unity features:

1. In Unity, open `Edit > Preferences > External Tools`.
2. Set `External Script Editor` to Rider.
3. Click `Regenerate project files`.
4. Open the generated solution, not only the folder.

## Local Multiplayer Testing

Use ParrelSync to run one host and one client locally.

Recommended flow:

1. Open the original project in Unity.
2. Open the ParrelSync clone.
3. Press Play in the original project and start Host.
4. Press Play in the clone and Join.
5. Test both directions: host actions visible to client, client actions visible to host.

## What To Check After Opening

| Area | Expected |
| --- | --- |
| Packages | Netcode, Transport, TextMeshPro, Joystick Pack assets available |
| Scene | `FightScene` opens without missing scripts |
| Manager | UI references assigned |
| NetworkManager | Player prefab assigned |
| Player prefab | Has `NetworkObject`, owner-authoritative animator, player scripts |
| Console | No compile errors |

## Beginner Note

Unity projects often look broken while packages import. Wait for the editor to finish compiling before debugging. If the Console has red compile errors, runtime systems will not behave reliably.
