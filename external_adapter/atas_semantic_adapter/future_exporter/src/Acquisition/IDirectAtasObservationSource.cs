namespace AtasRealExporter.Acquisition;

// Phase 4B placeholder contract only.
// This interface does not provide SDK binding and is not invoked by runtime flow.
internal interface IDirectAtasObservationSource
{
    string SourceType { get; }
    bool CanActivate(DirectHookupReadinessState readinessState);
}
