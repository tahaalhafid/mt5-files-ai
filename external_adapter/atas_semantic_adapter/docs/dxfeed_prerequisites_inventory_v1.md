# dxFeed Prerequisites Inventory v1

## Purpose

This inventory defines prerequisites for a truthful Direct dxFeed Acquisition Branch and separates what is evidenced in-project from what is externally required.

## In-Project Evidence Status

EVIDENCED IN PROJECT:

- exporter/adapter architecture can accept bounded producer packets through existing path
- controlled file-drop source boundary exists (`ACQUISITION_SOURCE_FILE`)
- semantic adapter normalization boundary already enforced

NOT EVIDENCED IN PROJECT:

- dxFeed SDK/API runtime artifacts
- dxFeed authentication/entitlement integration assets
- dxFeed-specific source binding implementation
- dxFeed symbol-map contract artifacts

## Prerequisite Categories

| Category | Mandatory | In-Project Status | External Requirement |
|---|---|---|---|
| Official dxFeed API/runtime artifacts | Yes | Missing | Obtain supported SDK/runtime artifacts and distribution terms |
| Authentication/entitlement model | Yes | Missing | Obtain account/entitlement details and technical auth flow |
| Supported language/runtime model | Yes | Missing | Confirm supported runtime and compatibility with planned sidecar stack |
| Sidecar deployment expectations | Yes | Missing | Define where sidecar runs and how it is invoked/managed |
| Symbol mapping contract | Yes | Missing | Define mapping from dxFeed symbols to execution symbols used downstream |
| Event/category coverage for first bind | Yes | Missing | Define minimal event categories needed for bounded packet output |
| Compatibility constraints with current stack | Yes | Missing | Confirm compatibility with existing .NET/runtime + filesystem handoff |
| Optional diagnostics/telemetry extensions | No | Missing | Add only if needed for operations/testing |

## Mandatory vs Optional Summary

Mandatory prerequisites must all be available before direct dxFeed branch implementation starts.

Optional prerequisites may improve operations but must not be used to bypass missing mandatory prerequisites.

## Truth Boundary

Until mandatory prerequisites are present and verified, dxFeed branch remains in compatibility-spike/readiness state only.
