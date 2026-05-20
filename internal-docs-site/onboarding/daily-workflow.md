# Daily Workflow

## Before You Change Code

1. Open `FightScene`.
2. Enter Play Mode once and confirm the menu appears.
3. Start a host/client test if your change touches gameplay, animation, controls, UI, or networking.
4. Check the Console before and after the change.
5. Place new scripts in the correct feature folder under `Assets/_Project/Scripts`.

## While Implementing

Use this rule:

> If a gameplay feature affects both players, document which side owns the action and how the remote player sees it.

For example, local input updates the local Animator, then `NetworkAnimator` or RPCs replicate the result.

## After Implementing

Update the docs:

- System page for the feature.
- Architecture page if data flow changed.
- Diagram if ownership or runtime flow changed.
- [Changelog](/maintenance/changelog.md).
- `Assets/_Project/Scripts/README.md` if the code ownership boundary changed.

## Testing Checklist

| Test | Why |
| --- | --- |
| Host moves | Confirms server-owned path still works |
| Client moves | Confirms owner/client path works |
| Host attacks client | Confirms damage and animation from host |
| Client attacks host | Confirms RPC path from client to host |
| Rematch | Confirms reset state is networked |
| Join after restart | Confirms scene references are not stale |
