namespace AtasRealExporter.Acquisition;

// DX-0 placeholder model only.
// This is non-runtime scaffolding and does not implement dxFeed integration.
internal sealed class DxFeedReadinessState
{
    public bool DxFeedRuntimePresent { get; init; }
    public bool AuthReady { get; init; }
    public bool SymbolMapReady { get; init; }
    public bool EventSubscriptionReady { get; init; }
    public bool DirectBranchAllowed { get; init; }

    public bool IsReady =>
        DxFeedRuntimePresent &&
        AuthReady &&
        SymbolMapReady &&
        EventSubscriptionReady &&
        DirectBranchAllowed;
}
