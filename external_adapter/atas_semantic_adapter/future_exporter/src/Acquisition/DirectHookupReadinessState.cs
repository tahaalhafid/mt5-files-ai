namespace AtasRealExporter.Acquisition;

// Phase 4B placeholder model only.
// This is intentionally non-runtime and does not bind any SDK.
internal sealed class DirectHookupReadinessState
{
    public bool AtasSdkReferencePresent { get; init; }
    public bool PluginContractAvailable { get; init; }
    public bool DirectSourceImplementationPresent { get; init; }
    public bool CapabilityProbeDefined { get; init; }

    public bool IsReady =>
        AtasSdkReferencePresent &&
        PluginContractAvailable &&
        DirectSourceImplementationPresent &&
        CapabilityProbeDefined;
}
