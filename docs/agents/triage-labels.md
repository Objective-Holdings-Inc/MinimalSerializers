# Triage labels

Default Matt Pocock triage vocabulary. Label string equals the role name.

| Label in mattpocock/skills | Label in our tracker | Meaning |
| --- | --- | --- |
| `needs-triage` | `needs-triage` | New work not yet classified |
| `needs-info` | `needs-info` | Blocked on human input |
| `ready-for-agent` | `ready-for-agent` | Agent can implement |
| `ready-for-human` | `ready-for-human` | Needs a human decision or merge |
| `wontfix` | `wontfix` | Explicitly declined |

Create missing labels with `gh label create <name>` before the first `/triage` run that needs them.
