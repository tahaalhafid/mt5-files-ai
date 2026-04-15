# ATAS Real Observation Acquisition Path v1

## Purpose

This document defines the recommended first implementation path for real ATAS-side observation acquisition feeding the existing exporter.

It does not introduce runtime hooks in this phase. It formalizes the path and staged implementation sequence.

## Recommended First Acquisition Path

1. Acquire bounded ATAS-side observations (conceptual source categories).
2. Shape into exporter observation-input abstraction.
3. Validate bounded observation input in exporter.
4. Map to producer evidence contract fields.
5. Serialize producer evidence JSON to:
   - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/atas_export_payload.json`
6. Let semantic adapter normalize and enforce shadow policy.
7. MT5 consumes resulting shadow-only context file.

## Conceptual ATAS Source Categories

First practical categories:

- microstructure-state observations (bounded state labels)
- level-behavior observations around tested/reclaimed/swept areas
- session/freshness/market-context metadata

Not included in first path:

- full raw depth/tick dumps
- direct strategy scoring
- decision/action directives

## First Bounded Observation Set Worth Binding

Primary IN scope for first real binding:

- metadata:
  - observation_set_id
  - source platform/mode
  - source/execution symbol
  - event/created/fresh-until timestamps
  - session context
  - quality/confidence/stability window
- microstructure observation states:
  - sweep/absorption/delta/imbalance/liquidity-stability/exhaustion hints
- level behavior candidates:
  - capped at 3
  - bounded behavior descriptors only
  - no canonical level authority

## Exporter Entry Model

Exporter should keep two bounded modes:

- `PROFILE_GENERATION` (transitional fallback)
- `OBSERVATION_INPUT_FILE` (real acquisition-fed path)

Phase 3 intent:

- preserve fallback mode for controlled comparison/testing
- prefer observation-fed mode for future acquisition integration

## Staged Testing Plan

Stage 1:

- acquisition placeholder templates -> exporter observation mode -> producer file validation

Stage 2:

- observation-fed accepted/rejected matrix through semantic adapter

Stage 3:

- controlled real acquisition integration (future phase), still one-shot and bounded

## Shadow-Only Preservation

End-to-end constraints remain mandatory:

- acquisition is evidence-only
- exporter outputs producer evidence only
- semantic adapter remains mandatory normalization firewall
- MT5 remains shadow consumer only
- no live influence and no authority leakage
