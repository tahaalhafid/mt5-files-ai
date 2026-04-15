namespace AtasRealExporter.Acquisition;

// DX-0 placeholder contract only.
// No dxFeed bindings/imports are provided by this interface.
internal interface IDxFeedSource
{
    string SourceType { get; }
    bool CanActivate(DxFeedReadinessState readinessState);
}
