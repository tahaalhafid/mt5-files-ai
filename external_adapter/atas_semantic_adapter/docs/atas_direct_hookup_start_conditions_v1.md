# ATAS Direct Hookup Start Conditions v1

## Purpose

This contract defines the minimum conditions required before starting a direct ATAS runtime hookup implementation phase.

## Start Conditions (All Required)

1. Verified direct references present
- Official ATAS SDK/plugin references are present and reviewable in-project.

2. Version compatibility known
- Supported runtime/version matrix is documented and accepted.

3. Source-side entry point known
- Concrete ATAS-side acquisition entry points/interfaces are known and documented.

4. First observation set fixed
- Initial direct-binding categories are fixed to bounded evidence fields only.

5. Fallback preserved
- `ACQUISITION_SOURCE_FILE` file-drop path remains available during transition.

6. Semantic adapter boundary preserved
- Direct source still routes to producer evidence output only.
- Semantic adapter remains mandatory before shadow packet output.

7. MT5 write boundary preserved
- No direct write to `MQL5/Files/AI/atas_runtime_context.json` from direct source/exporter.

8. Authority leakage guard preserved
- No BUY/SELL, entry/exit, risk/governor/AI authority semantics introduced.

9. Deployment model admitted
- Direct mode execution model (host context/invocation/runtime policy) is approved.

10. Admission review approved
- Direct-hookup admission template is completed and approved without unresolved blockers.

## Start Condition Result

- If all conditions are true: direct-hookup implementation phase may start.
- If any condition is false: direct-hookup phase is blocked; keep file-drop source as active truthful path.
