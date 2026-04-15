using System.Text.Json.Serialization;

namespace AtasRealExporter.Models;

public static class AtasSemanticSourceModes
{
    public const string FileOrPlaceholder = "FILE_OR_PLACEHOLDER";
    public const string ExternalExportPlaceholder = "EXTERNAL_EXPORT_PLACEHOLDER";
}

public sealed class AtasSemanticSourceEnvelope
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_SEMANTIC_SOURCE_ENVELOPE_V1";

    [JsonPropertyName("source_packet_id")]
    public string SourcePacketId { get; set; } = string.Empty;

    [JsonPropertyName("source_mode")]
    public string SourceMode { get; set; } = AtasSemanticSourceModes.FileOrPlaceholder;

    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = string.Empty;

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = string.Empty;

    [JsonPropertyName("event_time")]
    public string EventTime { get; set; } = string.Empty;

    [JsonPropertyName("created_time")]
    public string CreatedTime { get; set; } = string.Empty;

    [JsonPropertyName("fresh_until")]
    public string FreshUntil { get; set; } = string.Empty;

    [JsonPropertyName("source_health")]
    public string SourceHealth { get; set; } = "UNKNOWN";

    [JsonPropertyName("data_quality_state")]
    public string DataQualityState { get; set; } = "MEDIUM";

    [JsonPropertyName("packet_confidence")]
    public double PacketConfidence { get; set; }

    [JsonPropertyName("trace_id")]
    public string TraceId { get; set; } = string.Empty;

    [JsonPropertyName("auto_promote_to_primary")]
    public bool AutoPromoteToPrimary { get; set; }

    [JsonPropertyName("semantic_behavior_tags")]
    public List<string> SemanticBehaviorTags { get; set; } = new();

    [JsonPropertyName("microstructure_interpretation")]
    public AtasSemanticMicrostructureInterpretation MicrostructureInterpretation { get; set; } = new();

    [JsonPropertyName("level_behavior_evidence")]
    public List<AtasSemanticLevelBehaviorEvidence> LevelBehaviorEvidence { get; set; } = new();
}

public sealed class AtasSemanticMicrostructureInterpretation
{
    [JsonPropertyName("liquidity_sweep_state")]
    public string LiquiditySweepState { get; set; } = "NONE";

    [JsonPropertyName("absorption_state")]
    public string AbsorptionState { get; set; } = "NONE";

    [JsonPropertyName("delta_bias_state")]
    public string DeltaBiasState { get; set; } = "NEUTRAL";

    [JsonPropertyName("imbalance_state")]
    public string ImbalanceState { get; set; } = "BALANCED";

    [JsonPropertyName("continuation_exhaustion_hint")]
    public string ContinuationExhaustionHint { get; set; } = "NEUTRAL";
}

public sealed class AtasSemanticLevelBehaviorEvidence
{
    [JsonPropertyName("level_price")]
    public double LevelPrice { get; set; }

    [JsonPropertyName("level_side_candidate")]
    public string LevelSideCandidate { get; set; } = "NEUTRAL";

    [JsonPropertyName("level_class")]
    public string LevelClass { get; set; } = "REFERENCE";

    [JsonPropertyName("level_origin")]
    public string LevelOrigin { get; set; } = "ATAS_SEMANTIC_BRANCH";

    [JsonPropertyName("session_context")]
    public string SessionContext { get; set; } = "LONDON";

    [JsonPropertyName("absorption_strength")]
    public double AbsorptionStrength { get; set; }

    [JsonPropertyName("sweep_detected")]
    public bool SweepDetected { get; set; }

    [JsonPropertyName("reclaim_confirmed")]
    public bool ReclaimConfirmed { get; set; }

    [JsonPropertyName("imbalance_ratio")]
    public double ImbalanceRatio { get; set; }

    [JsonPropertyName("delta_divergence_state")]
    public string DeltaDivergenceState { get; set; } = "NONE";

    [JsonPropertyName("exhaustion_hint")]
    public string ExhaustionHint { get; set; } = "NONE";

    [JsonPropertyName("touch_count_local")]
    public int TouchCountLocal { get; set; }

    [JsonPropertyName("reaction_strength")]
    public double ReactionStrength { get; set; }

    [JsonPropertyName("stability_score")]
    public double StabilityScore { get; set; }

    [JsonPropertyName("fresh_until")]
    public string FreshUntil { get; set; } = string.Empty;

    [JsonPropertyName("invalidation_distance_ticks")]
    public double InvalidationDistanceTicks { get; set; }

    [JsonPropertyName("candidate_role")]
    public string CandidateRole { get; set; } = "REFERENCE";

    [JsonPropertyName("market_behavior_tag")]
    public string MarketBehaviorTag { get; set; } = "NEUTRAL";
}

public sealed class AtasSemanticSourceRuntimeStatus
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_SEMANTIC_SOURCE_STATUS_V1";

    [JsonPropertyName("branch_state")]
    public string BranchState { get; set; } = "NOT_STARTED";

    [JsonPropertyName("source_runtime_mode")]
    public string SourceRuntimeMode { get; set; } = AtasSemanticSourceModes.FileOrPlaceholder;

    [JsonPropertyName("secondary_branch")]
    public bool SecondaryBranch { get; set; } = true;

    [JsonPropertyName("runtime_prerequisites_present")]
    public bool RuntimePrerequisitesPresent { get; set; }

    [JsonPropertyName("deployment_path_known")]
    public bool DeploymentPathKnown { get; set; }

    [JsonPropertyName("auto_promote_to_primary")]
    public bool AutoPromoteToPrimary { get; set; }

    [JsonPropertyName("source_health")]
    public string SourceHealth { get; set; } = "UNKNOWN";

    [JsonPropertyName("last_source_packet_id")]
    public string LastSourcePacketId { get; set; } = string.Empty;

    [JsonPropertyName("last_acceptance_state")]
    public string LastAcceptanceState { get; set; } = "NOT_RUN";

    [JsonPropertyName("last_rejection_reason")]
    public string LastRejectionReason { get; set; } = "NONE";

    [JsonPropertyName("last_run_timestamp")]
    public string LastRunTimestamp { get; set; } = string.Empty;

    [JsonPropertyName("trace_id")]
    public string TraceId { get; set; } = string.Empty;

    [JsonPropertyName("shadow_only")]
    public bool ShadowOnly { get; set; } = true;

    [JsonPropertyName("semantic_adapter_mandatory")]
    public bool SemanticAdapterMandatory { get; set; } = true;

    [JsonPropertyName("direct_mt5_write_allowed")]
    public bool DirectMt5WriteAllowed { get; set; }

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;
}

