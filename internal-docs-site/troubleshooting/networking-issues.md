# Networking Issues

## Host Sees Changes But Client Does Not

Usually means the host changed state locally but did not broadcast it.

## Client Sees Changes But Host Does Not

Usually means the client changed local state only. The fix is an RPC or owner-authoritative network component.

## RPC Debug Checklist

1. Is the script a `NetworkBehaviour`?
2. Is the object spawned with a `NetworkObject`?
3. Is the caller allowed to send the RPC?
4. Is the target object id correct?
5. Does the receiving side have the object registered?

## ParrelSync Tips

- Start host first.
- Then start client.
- Test host action and client action separately.
- Watch both Consoles.
- If behavior differs by direction, think ownership.

