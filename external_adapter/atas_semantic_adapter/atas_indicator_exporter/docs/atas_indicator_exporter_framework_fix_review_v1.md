# ATAS Indicator Exporter Framework Fix Review (ATAS-EXPORT-1A)

## What Was Wrong
- `src/AtasObservationExporter.csproj` targeted `net10.0`, which did not match the requested ATAS indicator development target framework for this micro-patch (`net8.0`).

## Exact Correction Applied
- Updated:
  - `<TargetFramework>net10.0</TargetFramework>`
  - to `<TargetFramework>net8.0</TargetFramework>`

## Truthful Local Build Result
- Build command executed from `atas_indicator_exporter/src/`:
  - `dotnet build AtasObservationExporter.csproj`
- Result: **FAILED**

## Remaining Blockers
- Compiler error:
  - `CS1705: Assembly 'ATAS.Indicators' ... uses 'System.Runtime, Version=10.0.0.0' which has a higher version than referenced assembly 'System.Runtime, Version=8.0.0.0'`
- Meaning:
  - Installed ATAS assemblies (at `C:\Program Files (x86)\ATAS Platform\`) are currently built against .NET 10 runtime-level dependencies, while this micro-patch now targets `net8.0`.

