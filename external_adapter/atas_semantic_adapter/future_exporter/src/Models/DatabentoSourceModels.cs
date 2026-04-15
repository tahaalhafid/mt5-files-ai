using System.Text.Json.Serialization;

namespace AtasRealExporter.Models;

public static class DatabentoSourceModes
{
    public const string FileOrPlaceholder = "FILE_OR_PLACEHOLDER";
    public const string SidecarPlaceholder = "SIDECAR_PLACEHOLDER";
}

public sealed class DatabentoSourceEnvelope
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "DATABENTO_SOURCE_ENVELOPE_V1";

    [JsonPropertyName("source_packet_id")]
    public string SourcePacketId { get; set; } = string.Empty;

    [JsonPropertyName("source_mode")]
    public string SourceMode { get; set; } = DatabentoSourceModes.FileOrPlaceholder;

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

    [JsonPropertyName("market_state")]
    public DatabentoMarketState MarketState { get; set; } = new();

    [JsonPropertyName("book_trade_state")]
    public DatabentoBookTradeState BookTradeState { get; set; } = new();
}

public sealed class DatabentoMarketState
{
    [JsonPropertyName("session_context")]
    public string SessionContext { get; set; } = "LONDON";

    [JsonPropertyName("mid_price")]
    public double MidPrice { get; set; }

    [JsonPropertyName("spread_ticks")]
    public double SpreadTicks { get; set; }

    [JsonPropertyName("trade_intensity_state")]
    public string TradeIntensityState { get; set; } = "NEUTRAL";

    [JsonPropertyName("book_pressure_state")]
    public string BookPressureState { get; set; } = "BALANCED";

    [JsonPropertyName("volatility_state")]
    public string VolatilityState { get; set; } = "NORMAL";

    [JsonPropertyName("liquidity_state")]
    public string LiquidityState { get; set; } = "STABLE";
}

public sealed class DatabentoBookTradeState
{
    [JsonPropertyName("best_bid_price")]
    public double BestBidPrice { get; set; }

    [JsonPropertyName("best_ask_price")]
    public double BestAskPrice { get; set; }

    [JsonPropertyName("last_trade_price")]
    public double LastTradePrice { get; set; }

    [JsonPropertyName("last_trade_size")]
    public double LastTradeSize { get; set; }

    [JsonPropertyName("rolling_volume_hint")]
    public double RollingVolumeHint { get; set; }
}

public sealed class DatabentoSourceRuntimeStatus
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "DATABENTO_SOURCE_STATUS_V1";

    [JsonPropertyName("branch_state")]
    public string BranchState { get; set; } = "NOT_STARTED";

    [JsonPropertyName("source_runtime_mode")]
    public string SourceRuntimeMode { get; set; } = DatabentoSourceModes.FileOrPlaceholder;

    [JsonPropertyName("primary_branch")]
    public bool PrimaryBranch { get; set; } = true;

    [JsonPropertyName("auth_present")]
    public bool AuthPresent { get; set; }

    [JsonPropertyName("symbol_map_ready")]
    public bool SymbolMapReady { get; set; }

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
