# ATAS Direct Hookup Architecture v1

## Purpose

This document defines the target direct-hookup architecture without claiming current live SDK runtime integration.

## Current Implemented Path (EVIDENCED)

`ATAS-origin file drop -> acquisition source abstraction -> exporter producer evidence -> semantic adapter -> MT5 shadow packet`

## Future Direct Hookup Path (Target)

`ATAS runtime SDK/plugin source -> direct acquisition boundary -> observation abstraction -> producer evidence serialization -> semantic adapter -> MT5 shadow packet`

## Role Separation

ATAS direct source layer:
- reads ATAS runtime observations
- emits bounded acquisition observations only
- no producer serialization
- no MT5 shadow write

Exporter layer:
- receives direct-source observations through acquisition abstraction
- validates bounded semantics
- maps to producer evidence packet
- writes only `runtime/producer_input/atas_export_payload.json`

Semantic adapter layer:
- mandatory normalization/validation firewall
- enforces symbol/freshness/quality/policy
- writes final shadow packet to `MQL5/Files/AI/atas_runtime_context.json`

MT5 layer:
- shadow consumer only
- no ATAS authority elevation

## Direct Source vs File-Drop Source

File-drop source:
- source payload arrives from staged JSON file
- no in-process runtime SDK dependency

Direct source:
- source payload arrives from ATAS runtime binding through explicit source contract
- requires verified SDK/plugin prerequisites
- must still pass through same observation abstraction and exporter validation

## Observation Abstraction Boundary

Direct source output must map to bounded observation categories only:
- metadata/freshness/session context
- bounded microstructure states
- bounded level behavior evidence candidates

Forbidden:
- execution intent
- entry/exit triggers
- risk/governor/AI authority fields
- canonical support/resistance authority

## Shadow-Only Preservation

Direct hookup must preserve:
- producer evidence only at exporter output
- semantic adapter mandatory = true
- no direct MT5 shadow write from direct source
- downstream consumption mode remains `SHADOW_ONLY`
