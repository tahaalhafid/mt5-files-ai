namespace AtasSemanticAdapter.Validation;

public sealed class ValidationResult
{
    public bool Accepted { get; set; }
    public string AcceptanceState { get; set; } = AdapterAcceptanceStates.Rejected;
    public string RejectionReason { get; set; } = AdapterRejectionReasons.None;
    public string QualityState { get; set; } = "UNKNOWN";
    public string FreshnessState { get; set; } = "UNKNOWN";
    public string TraceId { get; set; } = string.Empty;
    public long PacketAgeMs { get; set; } = -1;
    public string NormalizedSourceSymbol { get; set; } = string.Empty;
    public string NormalizedExecutionSymbol { get; set; } = string.Empty;
    public int BoundedLevelCandidateCount { get; set; }
    public bool OverlayEnabled { get; set; } = true;
}
