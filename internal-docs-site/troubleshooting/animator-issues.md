# Animator Issues

## Animation Does Not Play

Check:

- Parameter exists.
- Parameter name matches script exactly.
- Transition condition is correct.
- Animator Controller is assigned.
- Object has active Animator component.
- Trigger should be sent through `NetworkAnimator` if remote players need to see it.

## Client Animation Not Visible To Host

Likely cause: server-authoritative animator or direct local trigger.

Fix:

```csharp
networkAnimator.SetTrigger("Attacking");
```

For this project, the player prefab uses `OwnerNetworkAnimator` so the owning player can replicate animation state.

## Animation Event Not Firing

Check:

- Event exists on the active clip.
- Method name is spelled correctly.
- Method is public or otherwise callable by Unity.
- The script is on the same animated object Unity expects.

