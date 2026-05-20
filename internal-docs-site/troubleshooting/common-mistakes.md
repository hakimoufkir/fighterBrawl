# Common Unity Mistakes

## Null References

A null reference means a script tried to use something that does not exist or was not assigned.

Fix process:

1. Read the Console line number.
2. Open the script.
3. Find the variable on that line.
4. Ask where it should come from: Inspector, `GetComponent`, `Find`, or runtime spawn.
5. Assign it or add a fallback.

## Missing Scripts

Missing scripts happen when Unity has a serialized component reference but cannot find the script file/GUID.

Common causes:

- Deleted script file.
- Renamed script class without matching filename.
- Lost `.meta` file.
- Compile error preventing Unity from loading scripts.

## Object Names

This project currently uses names like `local player`, `oponent`, and specific health UI names. Renaming them can break lookup code.

## Beginner Rule

When Unity says something is null, do not guess. Go to the exact line and identify the exact variable.

