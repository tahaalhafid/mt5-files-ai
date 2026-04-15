using System.Text.Json.Serialization;

namespace AtasObservationExporter.Models;

public sealed class AtasDirectWriteCorePacket
{
    [JsonPropertyName("artifact_role")]
    public string ArtifactRole { get; set; } = "ATAS_DIRECT_WRITE_CORE_PACKET";

    [JsonPropertyName("artifact_authority_class")]
    public string ArtifactAuthorityClass { get; set; } = "EXTERNAL_NON_AUTHORITATIVE_MICROSTRUCTURE_ADVISORY";

    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_DIRECT_WRITE_CORE_V1";

    [JsonPropertyName("envelope")]
    public AtasDirectWriteEnvelope Envelope { get; set; } = new();

    [JsonPropertyName("quality")]
    public AtasDirectWriteQuality Quality { get; set; } = new();

    [JsonPropertyName("signal_payload")]
    public AtasDirectWriteSignalPayload SignalPayload { get; set; } = new();

    [JsonPropertyName("non_authoritative_note")]
    public string NonAuthoritativeNote { get; set; } = "Bounded ATAS microstructure advisory only. MT5 remains final runtime/decision/risk/execution authority.";
}

public sealed class AtasDirectWriteEnvelope
{
    [JsonPropertyName("packet_id")]
    public string PacketId { get; set; } = string.Empty;

    [JsonPropertyName("written_at")]
    public string WrittenAt { get; set; } = string.Empty;

    [JsonPropertyName("fresh_until")]
    public string FreshUntil { get; set; } = string.Empty;

    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = string.Empty;

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = string.Empty;

    [JsonPropertyName("source_mode")]
    public string SourceMode { get; set; } = "LIVE";

    [JsonPropertyName("packet_validity")]
    public string PacketValidity { get; set; } = "VALID";
}

public sealed class AtasDirectWriteQuality
{
    [JsonPropertyName("quality_state")]
    public string QualityState { get; set; } = "MEDIUM";

    [JsonPropertyName("confidence_ceiling")]
    public double ConfidenceCeiling { get; set; } = 0.60;

    [JsonPropertyName("suppression_active")]
    public bool SuppressionActive { get; set; }

    [JsonPropertyName("suppression_flags")]
    public string SuppressionFlags { get; set; } = "NONE";

    [JsonPropertyName("suppression_reason_codes")]
    public string SuppressionReasonCodes { get; set; } = "NONE";
}

public sealed class AtasDirectWriteSignalPayload
{
    [JsonPropertyName("liquidity_sweep_state")]
    public string LiquiditySweepState { get; set; } = "NONE";

    [JsonPropertyName("absorption_state")]
    public string AbsorptionState { get; set; } = "NEUTRAL";

    [JsonPropertyName("delta_bias_state")]
    public string DeltaBiasState { get; set; } = "NEUTRAL";

    [JsonPropertyName("imbalance_state")]
    public string ImbalanceState { get; set; } = "BALANCED";

    [JsonPropertyName("liquidity_stability_state")]
    public string LiquidityStabilityState { get; set; } = "STABLE";

    [JsonPropertyName("continuation_exhaustion_hint")]
    public string ContinuationExhaustionHint { get; set; } = "UNKNOWN";
}
