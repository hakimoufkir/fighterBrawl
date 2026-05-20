# Prefab Issues

## Missing Component On Spawned Player

Check the player prefab, not just a scene instance. Netcode spawns from the prefab.

## Overrides

Prefab variants can override or remove components from their source prefab. Inspect overrides when a value looks different from expected.

## Network Prefabs

Networked objects need `NetworkObject`. Spawned network prefabs must be known to Netcode.

## Safe Prefab Editing

1. Open prefab mode.
2. Make the change.
3. Save.
4. Enter Play Mode.
5. Confirm spawned instances include the change.

