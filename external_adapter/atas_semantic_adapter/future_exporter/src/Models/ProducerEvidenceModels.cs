using System.Text.Json.Serialization;

namespace AtasRealExporter.Models;

public sealed class ProducerEvidencePacket
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_PRODUCER_EVIDENCE_V1";

    [JsonPropertyName("packet_id")]
    public string PacketId { get; set; } = string.Empty;

    [JsonPropertyName("source_packet_id")]
    public string SourcePacketId { get; set; } = string.Empty;

    [JsonPropertyName("acquisition_event_id")]
    public string AcquisitionEventId { get; set; } = string.Empty;

    [JsonPropertyName("source_trace_id")]
    public string SourceTraceId { get; set; } = string.Empty;

    [JsonPropertyName("source_stage")]
    public string SourceStage { get; set; } = string.Empty;

    [JsonPropertyName("lineage_continuity_state")]
    public string LineageContinuityState { get; set; } = string.Empty;

    [JsonPropertyName("source_platform")]
    public string SourcePlatform { get; set; } = "ATAS";

    [JsonPropertyName("source_mode")]
    public string SourceMode { get; set; } = "LIVE";

    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = string.Empty;

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = string.Empty;

    [JsonPropertyName("source_symbol_original")]
    public string SourceSymbolOriginal { get; set; } = string.Empty;

    [JsonPropertyName("event_time")]
    public string EventTime { get; set; } = string.Empty;

    [JsonPropertyName("created_time")]
    public string CreatedTime { get; set; } = string.Empty;

    [JsonPropertyName("fresh_until")]
    public string FreshUntil { get; set; } = string.Empty;

    [JsonPropertyName("session_context")]
    public string SessionContext { get; set; } = "LONDON";

    [JsonPropertyName("data_quality_state")]
    public string DataQualityState { get; set; } = "MEDIUM";

    [JsonPropertyName("packet_confidence")]
    public double PacketConfidence { get; set; }

    [JsonPropertyName("signal_stability_window_sec")]
    public int SignalStabilityWindowSec { get; set; }

    [JsonPropertyName("replay_flag")]
    public bool ReplayFlag { get; set; }

    [JsonPropertyName("market_state_class")]
    public string MarketStateClass { get; set; } = "BALANCED";

    [JsonPropertyName("ingestion_status")]
    public string IngestionStatus { get; set; } = "READY";

    [JsonPropertyName("overlay_enabled")]
    public bool OverlayEnabled { get; set; } = true;

    [JsonPropertyName("overlay_weight_hint")]
    public double OverlayWeightHint { get; set; }

    [JsonPropertyName("source_reference_price")]
    public double? SourceReferencePrice { get; set; }

    [JsonPropertyName("execution_reference_price")]
    public double? ExecutionReferencePrice { get; set; }

    [JsonPropertyName("cross_instrument_basis_value")]
    public double? CrossInstrumentBasisValue { get; set; }

    [JsonPropertyName("price_space_relation")]
    public string PriceSpaceRelation { get; set; } = string.Empty;

    [JsonPropertyName("cross_instrument_translation_applied")]
    public bool? CrossInstrumentTranslationApplied { get; set; }

    [JsonPropertyName("price_anchor_fields_suppressed")]
    public bool? PriceAnchorFieldsSuppressed { get; set; }

    [JsonPropertyName("basis_capture_state")]
    public string BasisCaptureState { get; set; } = "NOT_EVALUATED";

    [JsonPropertyName("microstructure")]
    public ProducerMicrostructureEvidence Microstructure { get; set; } = new();

    [JsonPropertyName("level_candidates")]
    public List<ProducerLevelEvidenceCandidate> LevelCandidates { get; set; } = new();
}

public sealed class ProducerMicrostructureEvidence
{
    [JsonPropertyName("liquidity_sweep_state")]
    public string LiquiditySweepState { get; set; } = "NO_RECENT_SWEEP";

    [JsonPropertyName("absorption_state")]
    public string AbsorptionState { get; set; } = "NEUTRAL_ABSORPTION";

    [JsonPropertyName("delta_bias_state")]
    public string DeltaBiasState { get; set; } = "NEUTRAL";

    [JsonPropertyName("imbalance_state")]
    public string ImbalanceState { get; set; } = "BALANCED_IMBALANCE";

    [JsonPropertyName("liquidity_stability_state")]
    public string LiquidityStabilityState { get; set; } = "STABLE";

    [JsonPropertyName("continuation_exhaustion_hint")]
    public string ContinuationExhaustionHint { get; set; } = "NONE";
}

public sealed class ProducerLevelEvidenceCandidate
{
    [JsonPropertyName("level_price")]
    public double LevelPrice { get; set; }

    [JsonPropertyName("source_level_price_raw")]
    public double? SourceLevelPriceRaw { get; set; }

    [JsonPropertyName("execution_level_price_translated")]
    public double? ExecutionLevelPriceTranslated { get; set; }

    [JsonPropertyName("level_side_candidate")]
    public string LevelSideCandidate { get; set; } = string.Empty;

    [JsonPropertyName("level_class")]
    public string LevelClass { get; set; } = string.Empty;

    [JsonPropertyName("level_origin")]
    public string LevelOrigin { get; set; } = string.Empty;

    [JsonPropertyName("session_context")]
    public string SessionContext { get; set; } = string.Empty;

    [JsonPropertyName("absorption_strength")]
    public double AbsorptionStrength { get; set; }

    [JsonPropertyName("sweep_detected")]
    public bool SweepDetected { get; set; }

    [JsonPropertyName("reclaim_confirmed")]
    public bool ReclaimConfirmed { get; set; }

    [JsonPropertyName("imbalance_ratio")]
    public double ImbalanceRatio { get; set; }

    [JsonPropertyName("delta_divergence_state")]
    public string DeltaDivergenceState { get; set; } = string.Empty;

    [JsonPropertyName("exhaustion_hint")]
    public string ExhaustionHint { get; set; } = string.Empty;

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
    public string CandidateRole { get; set; } = "BEHAVIOR_EVIDENCE";

    [JsonPropertyName("market_behavior_tag")]
    public string MarketBehaviorTag { get; set; } = string.Empty;
}
