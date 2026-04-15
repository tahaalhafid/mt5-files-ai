# ATAS Prerequisite Gap Register v1

## Purpose

This register defines the exact dependency gaps that currently block truthful direct ATAS runtime hookup.

Current state (EVIDENCED):

- architecture is prepared for direct-hookup planning
- dependency/runtime prerequisites for direct hookup are still missing
- maximum truthful implemented source path remains `ACQUISITION_SOURCE_FILE` (file-drop)

## Gap Register

| Gap ID | Category | Mandatory | Why It Matters | If Absent, What Is Blocked | Evidence That Closes Gap |
|---|---|---|---|---|---|
| G1 | ATAS SDK/plugin references | Yes | Direct runtime acquisition requires real SDK/plugin integration points | No truthful direct source implementation can be added | Verified project references or package references to official ATAS runtime/plugin artifacts |
| G2 | Runtime contracts/interfaces from ATAS side | Yes | Exporter needs concrete source-side contract, not inferred behavior | Source binding cannot be implemented safely | Official ATAS contract docs/interfaces and callable entry points available in project scope |
| G3 | Version + capability probe artifacts | Yes | Compatibility and startup capability must be proven before hookup | Direct mode cannot be admitted safely | Version matrix + capability probe checklist/results documented and reproducible |
| G4 | Executable source-side binding surface | Yes | Direct path needs real acquisition source module bound to runtime contracts | Only file-drop staging remains possible | Concrete direct-source implementation module with bounded validation path |
| G5 | Allowed deployment/runtime model | Yes | Hookup must know where/how it executes and with what permissions | Runtime admission and operational verification remain undefined | Documented deployment model: host context, invocation model, file/assembly resolution policy |
| G6 | Licensing/runtime restrictions clarity | Yes | Legal/runtime constraints can invalidate practical hookup path | Hookup may be blocked post-implementation | Confirmed usage constraints and allowed deployment profile from ATAS-side licensing/runtime policy |
| G7 | Optional diagnostics/observability enrichments | No | Improves troubleshooting and admission confidence | Not a hard blocker for first bounded hookup | Optional status schema extensions and diagnostics notes approved |

## Mandatory Summary

Direct hookup implementation remains blocked until G1-G6 are closed with verifiable artifacts.

## Operational Honesty Rule

No direct ATAS runtime hookup must be claimed as implemented unless mandatory gaps are closed with explicit evidence.
