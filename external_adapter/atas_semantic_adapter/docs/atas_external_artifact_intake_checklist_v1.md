# ATAS External Artifact Intake Checklist v1

## Purpose

This checklist defines what must be obtained from the ATAS side before direct runtime hookup work can begin truthfully.

## Intake Checklist

### 1) SDK and Plugin Development Artifacts

- Official ATAS SDK/plugin development references (assemblies/packages/docs).
- Artifact provenance recorded (source URL/vendor channel/version/date).
- Redistribution/use constraints documented.

### 2) Runtime Extension Points

- Documented ATAS extension points for observation acquisition.
- Expected lifecycle hooks/callbacks (or equivalent) identified.
- Host/runtime assumptions documented (in-process/out-of-process constraints).

### 3) Interface Contract Artifacts

- Runtime interfaces/types for reading bounded observations.
- Type signatures and versioned contract notes.
- Error/failure semantics for unavailable runtime context.

### 4) Version and Compatibility Artifacts

- SDK/plugin version metadata.
- Compatible .NET/runtime version constraints.
- Known incompatibilities and required environment settings.

### 5) Deployment and Runtime Model Artifacts

- Allowed deployment model for direct source binding.
- Assembly resolution/dependency loading expectations.
- Startup invocation model and required runtime privileges.

### 6) Licensing and Policy Artifacts

- Licensing terms relevant to direct integration.
- Any environment constraints that restrict runtime execution mode.
- Compliance notes for local development and deployment.

## Intake Verification Record (to fill during admission)

- Artifacts received: `YES/NO`
- Artifacts validated: `YES/NO`
- Version compatibility confirmed: `YES/NO`
- Deployment model confirmed: `YES/NO`
- Licensing/policy constraints accepted: `YES/NO`

## Truth Boundary Reminder

Until this checklist is satisfied with verifiable artifacts, direct runtime hookup remains blocked and file-drop source path remains the only truthful implemented source mode.
