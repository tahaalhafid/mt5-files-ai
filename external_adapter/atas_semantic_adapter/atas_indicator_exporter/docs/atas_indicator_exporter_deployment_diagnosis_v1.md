# ATAS Indicator Exporter Deployment Diagnosis v1

## Authoritative ATAS Indicator Folder

- Authoritative folder (evidenced by ATAS live log reload events):
  - `C:\Users\INFINTY GROUP\AppData\Roaming\ATAS\Indicators`
- Evidence in `app_20260408.log`:
  - `Indicators : Created library 'C:\Users\INFINTY GROUP\AppData\Roaming\ATAS\Indicators\AtasObservationExporter.dll'`
  - `Indicators : Changed library 'C:\Users\INFINTY GROUP\AppData\Roaming\ATAS\Indicators\AtasObservationExporter.dll'`

## Deployment Issue Found

- Build output contains:
  - `AtasObservationExporter.dll`
  - `AtasObservationExporter.deps.json`
  - `AtasObservationExporter.pdb`
  - `AtasObservationExporter.xml`
- The active ATAS indicators folder originally contained only:
  - `AtasObservationExporter.dll`

This created a deployment-surface mismatch between build artifacts and deployed artifacts.

## Minimal Correction Applied

- Mirrored the full current build-output set into:
  - `C:\Users\INFINTY GROUP\AppData\Roaming\ATAS\Indicators`
- Files now present there:
  - `AtasObservationExporter.dll`
  - `AtasObservationExporter.deps.json`
  - `AtasObservationExporter.pdb`
  - `AtasObservationExporter.xml`

## Indicator Discoverability Checks

- Indicator class remains:
  - `public sealed class AtasObservationExporterIndicator : Indicator`
- Constructor remains public/parameterless.
- Project remains class library indicator DLL (not strategy).

## Current Expectation

- With the authoritative folder corrected to include the full built artifact set, the indicator should now be expected to appear in ATAS after refresh/reload.

## Remaining Manual Step

1. In ATAS, trigger indicator type reload (or restart ATAS once).
2. Open indicators list and search for:
   - `AtasObservationExporterIndicator` (class-name-based listing)
3. If still not visible, capture the newest `app_YYYYMMDD.log` lines around indicator reload for the next bounded diagnostic pass.

