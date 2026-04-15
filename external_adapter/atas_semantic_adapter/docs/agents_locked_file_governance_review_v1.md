# AGENTS Governance Lock Review v1

## Authoritative AGENTS.md
- Modified authoritative file:
  - `MQL5/Experts/AI/AGENTS.md`
- Why authoritative:
  - It is the only `AGENTS.md` found under the active live terminal workspace and it is in the active workspace root used for current tasks.

## Rules Added
- Added section: `Permanent Governance Locks`
- Added two permanent rules:
  - mandatory pre-read and enforcement of `AGENTS.md` before any task activity
  - live-locked exclusion handling for `MQL5/Files/AI/ai_performance_journal.jsonl`

## Why Locked-File Rule Was Needed
- The runtime journal file can be locked while MT5 is running.
- This can break or stall backup/archive operations if treated like a normal file.
- New rule enforces explicit exclusion during live operation, no retry loops, and no task blocking.

## Scope and Runtime Safety
- No MT5 runtime logic changed.
- No trading/execution/risk/governor/AI/live-decision behavior changed.
- Patch scope was limited to governance documentation only.
