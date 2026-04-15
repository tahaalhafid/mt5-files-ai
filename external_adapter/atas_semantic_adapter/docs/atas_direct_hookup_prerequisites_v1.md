# ATAS Direct Hookup Prerequisites v1

## Purpose

This document formalizes the exact prerequisites required before truthful direct ATAS SDK/plugin runtime hookup can be implemented.

Current baseline (EVIDENCED):

- current implemented source path is bounded file-drop acquisition (`ACQUISITION_SOURCE_FILE`)
- no in-project ATAS SDK/plugin references are currently bound in exporter or adapter projects

## Mandatory Prerequisites

1. ATAS SDK/plugin runtime package availability
- Verified local SDK/plugin assemblies or official package source.
- Version pinning policy for repeatable builds.
- Legal/runtime compatibility with local .NET target and ATAS runtime.

2. Project-level dependency wiring
- Verified and reviewable project reference entries in exporter project files.
- Deterministic local path or package-source contract for required assemblies.
- No speculative/fake references.

3. Direct acquisition contract implementation assets
- Concrete ATAS runtime source interface implementation (not placeholder).
- Bounded mapping from ATAS runtime observations into acquisition abstraction.
- Explicit rejection behavior for unavailable runtime hooks.

4. Runtime execution boundary controls
- Direct source remains evidence-only.
- No direct write to `MQL5/Files/AI/atas_runtime_context.json`.
- Producer evidence serialization remains in exporter boundary only.
- Semantic adapter remains mandatory normalization firewall.

5. Validation and safety gates
- Source mode remains `LIVE`.
- Candidate cap remains `<= 3`.
- Overlay cap remains `<= 0.25`.
- Forbidden semantics remain blocked.
- Shadow-only downstream guarantee remains intact.

## Required Project Artifacts Before Direct Hookup Coding

- Verified ATAS SDK/plugin integration reference package(s) or assemblies.
- Exporter acquisition implementation module that wraps SDK calls.
- Build/run instruction updates for direct mode.
- Readiness status surface update for direct source capability.
- Acceptance/rejection matrix extension covering direct source runtime failures.

## Optional But Recommended Prerequisites

- Local SDK capability probe tool or startup validation command.
- Deterministic version manifest for SDK dependencies.
- Adapter/exporter compatibility checklist for release gating.

## Explicit Non-Prerequisites For This Phase

- No webhook/server stack.
- No dxFeed parser implementation.
- No MT5 runtime logic change.
- No AI, governor, or execution authority changes.

## Readiness Gate

Direct hookup code may be added only when all mandatory prerequisites above are present and verifiable in-project.

Until then, bounded file-drop acquisition remains the truthful source path.
