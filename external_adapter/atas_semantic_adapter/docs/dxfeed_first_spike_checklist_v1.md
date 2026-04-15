# dxFeed First Spike Checklist v1

## Purpose

Define the smallest truthful spike to validate dxFeed branch feasibility once external prerequisites are available.

## First Spike Checks

1. Library/runtime availability
- Verify dxFeed runtime artifacts are present and loadable in planned sidecar environment.

2. Authentication feasibility
- Verify auth/entitlement flow can be completed in test scope.

3. Symbol mapping feasibility
- Verify mapping from dxFeed symbols to execution symbols for first target instrument set.

4. Event subscription feasibility
- Verify first bounded event categories can be subscribed and received.

5. Packet rate sanity
- Verify event rate can be bounded to supported packet cadence for downstream path.

6. Bounded packet export feasibility
- Verify sidecar can emit bounded normalized packet aligned to current producer/evidence constraints.

7. Handoff to existing overlay path
- Verify handoff into existing exporter/adapter path without bypass.

8. Shadow-only and no-authority preservation
- Verify no execution/risk/governor/AI authority fields are emitted.
- Verify semantic adapter remains mandatory and final output remains shadow-only.

## Spike Exit Criteria

- All mandatory checks above pass with explicit evidence.
- If any mandatory check fails, direct branch remains blocked and file-drop path remains active.
