# dxFeed Compatibility Spike v1

## Purpose

This spike evaluates whether a future Direct dxFeed Acquisition Branch is technically and operationally viable without claiming production integration.

## What This Spike Evaluates

- structural compatibility of current adapter/exporter architecture with a dxFeed sidecar branch
- dependency readiness for dxFeed runtime/API artifacts
- compatibility risk categories and blocking gaps
- smallest truthful next implementation step if prerequisites become available

## Why Evaluate Direct dxFeed Path

- provide an external market-data acquisition branch that can feed bounded packets into existing exporter/adapter boundaries
- keep MT5 runtime authority unchanged while enabling future source optionality

## What Remains Unchanged

- MT5 execution/risk/governor/council/AI logic remains unchanged
- semantic adapter remains mandatory normalization firewall
- final runtime surface remains `MQL5/Files/AI/atas_runtime_context.json`
- shadow-only semantics remain mandatory

## Why This Is Not Production Integration

- no verified dxFeed SDK/runtime artifacts are currently bound in-project
- no direct dxFeed executable integration path is implemented in this phase
- no new live influence or authority pathways are introduced

## Current Maximum Truthful Implementation

- `ACQUISITION_SOURCE_FILE` file-drop source boundary remains the active implemented source path
- dxFeed direct branch is compatibility-evaluation only in DX-0
