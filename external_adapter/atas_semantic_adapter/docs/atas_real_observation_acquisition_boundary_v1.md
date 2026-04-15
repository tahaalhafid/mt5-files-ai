# ATAS Real Observation Acquisition Boundary v1

## Purpose

This document formalizes the first approved real ATAS observation-acquisition boundary for this architecture.

It defines how ATAS-origin observations may enter the exporter path without changing authority ownership and without bypassing the producer contract.

## Approved Boundary

Approved chain:

`ATAS observation acquisition -> exporter observation abstraction -> producer evidence JSON -> semantic adapter -> MQL5/Files/AI/atas_runtime_context.json -> MT5 shadow-only consumption`

Boundary rules:

- Acquisition layer may gather bounded market-behavior observations from ATAS-side logic.
- Acquisition layer hands bounded observation payloads to exporter-side observation mapping.
- Exporter serializes producer evidence only into:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`
- Semantic adapter remains mandatory for normalization and policy enforcement.
- MT5 remains consumer-only of adapter-produced shadow context.

## Why Acquisition Must Stay Evidence-Only

Acquisition output is observational context, not runtime authority.

Therefore acquisition must not emit:

- BUY/SELL intent
- entry/exit trigger fields
- execution/risk/governor semantics
- AI authority/actionability semantics
- canonical support/resistance authority
- any MT5 mutation/control semantics

## What Acquisition Layer May Observe

First approved categories:

- bounded microstructure state cues
- bounded level behavior evidence
- bounded session/freshness/context metadata

Out-of-scope for this boundary:

- unbounded raw order-flow dumps
- direct trade-decision signals
- authority-carrying control directives

## Mandatory Separation

Role ownership remains:

- acquisition layer: gather bounded observations
- exporter: validate/map/serialize producer evidence
- semantic adapter: normalize/sanitize/enforce shadow contract
- MT5: consume shadow-only context

Acquisition must never write directly to:

- `MQL5/Files/AI/atas_runtime_context.json`
- `MQL5/Files/AI/atas_runtime_context_status.json`

## Phase 3 Constraint

This phase is boundary/specification + scaffolding only.

No ATAS SDK/plugin runtime hooks, no webhook/server, no dxFeed parser, and no live influence are introduced here.
