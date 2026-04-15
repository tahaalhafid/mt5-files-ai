using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AtasProducerPrototype;

internal static class Program
{
    private const string DefaultConfigPath = "..\\config\\producer_prototype_config.example.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static int Main(string[] args)
    {
        var parsed = ParseArgs(args);
        if (!parsed.Success)
        {
            if (!string.IsNullOrWhiteSpace(parsed.ErrorMessage))
                Console.Error.WriteLine(parsed.ErrorMessage);
            PrintUsage();
            return 64;
        }

        try
        {
            var cwd = Directory.GetCurrentDirectory();
            var configPath = ResolvePath(parsed.ConfigPath ?? DefaultConfigPath, cwd);
            var config = ReadJsonFile<ProducerPrototypeConfig>(configPath);
            var configDir = Path.GetDirectoryName(configPath) ?? cwd;

            var profile = NormalizeLower(parsed.Profile ?? config.DefaultProfile);
            if (profile != "minimal" && profile != "rich")
            {
                Console.Error.WriteLine("Invalid profile. Use: minimal or rich.");
                return 2;
            }

            var freshnessSeconds = parsed.FreshnessSeconds ?? config.DefaultFreshnessSeconds;
            if (freshnessSeconds < 30)
                freshnessSeconds = 30;

            var outputDirectory = ResolvePath(parsed.OutputDir ?? config.OutputProducerInputPath, configDir);
            var outputFile = string.IsNullOrWhiteSpace(parsed.OutputFile)
                ? config.DefaultOutputFilename
                : parsed.OutputFile.Trim();
            var outputPath = ResolvePath(Path.Combine(outputDirectory, outputFile), outputDirectory);

            var symbol = NormalizeUpper(parsed.Symbol ?? config.DefaultSymbol);
            var executionSymbol = NormalizeUpper(parsed.ExecutionSymbol ?? config.DefaultExecutionSymbol);
            if (string.IsNullOrWhiteSpace(executionSymbol))
                executionSymbol = symbol;

            var now = DateTimeOffset.UtcNow;
            var packet = BuildPacket(
                profile,
                symbol,
                executionSymbol,
                freshnessSeconds,
                now,
                config);

            WriteAtomicJson(outputPath, packet);

            Console.WriteLine("PRODUCER_EXPORT_WRITTEN");
            Console.WriteLine($"profile={profile}");
            Console.WriteLine($"output={outputPath}");
            Console.WriteLine($"packet_id={packet.PacketId}");
            Console.WriteLine($"fresh_until={packet.FreshUntil}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Producer prototype failed: {ex.Message}");
            return 1;
        }
    }

    private static ProducerEvidencePacket BuildPacket(
        string profile,
        string symbol,
        string executionSymbol,
        int freshnessSeconds,
        DateTimeOffset nowUtc,
        ProducerPrototypeConfig config)
    {
        var profileDefault = profile == "rich"
            ? config.ProfileDefaults.Rich
            : config.ProfileDefaults.Minimal;

        var eventTime = nowUtc.AddSeconds(-20);
        var createdTime = nowUtc.AddSeconds(-5);
        var freshUntil = nowUtc.AddSeconds(freshnessSeconds);
        var packetId = $"atas_producer_{profile}_{nowUtc.ToUnixTimeSeconds()}_{Guid.NewGuid():N}"[..40];

        var packet = new ProducerEvidencePacket
        {
            SchemaVersion = "ATAS_PRODUCER_EVIDENCE_V1",
            PacketId = packetId,
            SourcePlatform = "ATAS_PROTOTYPE",
            SourceMode = "LIVE",
            SourceSymbol = symbol,
            ExecutionSymbol = executionSymbol,
            EventTime = ToIsoUtc(eventTime),
            CreatedTime = ToIsoUtc(createdTime),
            FreshUntil = ToIsoUtc(freshUntil),
            SessionContext = string.IsNullOrWhiteSpace(config.DefaultSessionContext)
                ? "LONDON_NY_OVERLAP"
                : config.DefaultSessionContext,
            DataQualityState = profileDefault.DataQualityState,
            PacketConfidence = profileDefault.PacketConfidence,
            SignalStabilityWindowSec = Math.Max(60, Math.Min(180, freshnessSeconds)),
            ReplayFlag = false,
            MarketStateClass = profileDefault.MarketStateClass,
            IngestionStatus = "READY",
            OverlayEnabled = true,
            OverlayWeightHint = Math.Min(0.25, profileDefault.OverlayWeightHint)
        };

        if (profile == "rich")
        {
            packet.Microstructure = new ProducerMicrostructureEvidence
            {
                LiquiditySweepState = "RECENT_BUY_SIDE_SWEEP",
                AbsorptionState = "BID_ABSORPTION_BUILDING",
                DeltaBiasState = "SLIGHT_POSITIVE",
                ImbalanceState = "BUY_IMBALANCE_PRESENT",
                LiquidityStabilityState = "STABLE",
                ContinuationExhaustionHint = "LOW_EXHAUSTION"
            };
            packet.LevelCandidates = BuildRichCandidates(packet.SessionContext, packet.FreshUntil);
        }
        else
        {
            packet.Microstructure = new ProducerMicrostructureEvidence
            {
                LiquiditySweepState = "NONE",
                AbsorptionState = "NEUTRAL",
                DeltaBiasState = "NEUTRAL",
                ImbalanceState = "NEUTRAL",
                LiquidityStabilityState = "STABLE",
                ContinuationExhaustionHint = "NONE"
            };
            packet.LevelCandidates = BuildMinimalCandidates(packet.SessionContext, packet.FreshUntil);
        }

        return packet;
    }

    private static List<ProducerLevelEvidenceCandidate> BuildMinimalCandidates(string sessionContext, string freshUntil)
    {
        return new List<ProducerLevelEvidenceCandidate>
        {
            new()
            {
                LevelPrice = 3232.00,
                LevelSideCandidate = "SUPPORT_CANDIDATE",
                LevelClass = "SESSION_NODE",
                LevelOrigin = "ATAS_PROTOTYPE_PROFILE",
                SessionContext = sessionContext,
                AbsorptionStrength = 0.45,
                SweepDetected = false,
                ReclaimConfirmed = false,
                ImbalanceRatio = 1.00,
                DeltaDivergenceState = "NONE",
                ExhaustionHint = "NONE",
                TouchCountLocal = 1,
                ReactionStrength = 0.38,
                StabilityScore = 0.49,
                FreshUntil = freshUntil,
                InvalidationDistanceTicks = 10.0,
                CandidateRole = "BEHAVIOR_EVIDENCE",
                MarketBehaviorTag = "NEUTRAL_TEST"
            }
        };
    }

    private static List<ProducerLevelEvidenceCandidate> BuildRichCandidates(string sessionContext, string freshUntil)
    {
        return new List<ProducerLevelEvidenceCandidate>
        {
            new()
            {
                LevelPrice = 3231.55,
                LevelSideCandidate = "SUPPORT_CANDIDATE",
                LevelClass = "SESSION_NODE",
                LevelOrigin = "ATAS_FOOTPRINT",
                SessionContext = sessionContext,
                AbsorptionStrength = 0.67,
                SweepDetected = true,
                ReclaimConfirmed = true,
                ImbalanceRatio = 1.42,
                DeltaDivergenceState = "BULLISH_DIVERGENCE",
                ExhaustionHint = "NONE",
                TouchCountLocal = 2,
                ReactionStrength = 0.61,
                StabilityScore = 0.72,
                FreshUntil = freshUntil,
                InvalidationDistanceTicks = 11.0,
                CandidateRole = "BEHAVIOR_EVIDENCE",
                MarketBehaviorTag = "ABSORB_RECLAIM"
            },
            new()
            {
                LevelPrice = 3235.10,
                LevelSideCandidate = "RESISTANCE_CANDIDATE",
                LevelClass = "SWEEP_REVERSAL_ZONE",
                LevelOrigin = "ATAS_DOM_PROFILE",
                SessionContext = sessionContext,
                AbsorptionStrength = 0.49,
                SweepDetected = true,
                ReclaimConfirmed = false,
                ImbalanceRatio = 1.17,
                DeltaDivergenceState = "NEUTRAL",
                ExhaustionHint = "EARLY",
                TouchCountLocal = 1,
                ReactionStrength = 0.44,
                StabilityScore = 0.58,
                FreshUntil = freshUntil,
                InvalidationDistanceTicks = 14.0,
                CandidateRole = "BEHAVIOR_EVIDENCE",
                MarketBehaviorTag = "SWEEP_UNCONFIRMED"
            },
            new()
            {
                LevelPrice = 3229.80,
                LevelSideCandidate = "SUPPORT_CANDIDATE",
                LevelClass = "LIQUIDITY_RETEST_ZONE",
                LevelOrigin = "ATAS_CLUSTER",
                SessionContext = sessionContext,
                AbsorptionStrength = 0.58,
                SweepDetected = false,
                ReclaimConfirmed = true,
                ImbalanceRatio = 1.24,
                DeltaDivergenceState = "MILD_BULLISH_DIVERGENCE",
                ExhaustionHint = "LOW",
                TouchCountLocal = 3,
                ReactionStrength = 0.53,
                StabilityScore = 0.66,
                FreshUntil = freshUntil,
                InvalidationDistanceTicks = 9.0,
                CandidateRole = "BEHAVIOR_EVIDENCE",
                MarketBehaviorTag = "RECLAIM_HOLD"
            }
        };
    }

    private static ParsedArgs ParseArgs(string[] args)
    {
        string? profile = null;
        string? symbol = null;
        string? executionSymbol = null;
        string? outputFile = null;
        string? outputDir = null;
        string? configPath = null;
        int? freshnessSeconds = null;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--profile":
                    profile = NextValue(args, ref i, arg);
                    if (profile is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--symbol":
                    symbol = NextValue(args, ref i, arg);
                    if (symbol is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--execution-symbol":
                    executionSymbol = NextValue(args, ref i, arg);
                    if (executionSymbol is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--freshness-seconds":
                    var freshText = NextValue(args, ref i, arg);
                    if (freshText is null || !int.TryParse(freshText, out var fresh))
                        return ParsedArgs.Fail($"Invalid value for {arg}");
                    freshnessSeconds = fresh;
                    break;
                case "--output-file":
                    outputFile = NextValue(args, ref i, arg);
                    if (outputFile is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--output-dir":
                    outputDir = NextValue(args, ref i, arg);
                    if (outputDir is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--config":
                case "-c":
                    configPath = NextValue(args, ref i, arg);
                    if (configPath is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--help":
                case "-h":
                    return ParsedArgs.Fail(string.Empty);
                default:
                    return ParsedArgs.Fail($"Unknown argument: {arg}");
            }
        }

        return ParsedArgs.Ok(profile, symbol, executionSymbol, freshnessSeconds, outputFile, outputDir, configPath);
    }

    private static string? NextValue(string[] args, ref int idx, string argName)
    {
        if (idx + 1 >= args.Length)
            return null;

        var val = args[idx + 1];
        if (val.StartsWith("-", StringComparison.Ordinal))
            return null;

        idx += 1;
        return val;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("ATAS Producer Prototype (Phase 1C)");
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run --project AtasProducerPrototype.csproj -- --profile <minimal|rich> [--symbol XAUUSD] [--execution-symbol XAUUSD] [--freshness-seconds 180] [--output-file atas_export_payload.json] [--config ..\\config\\producer_prototype_config.example.json]");
        Console.WriteLine("Notes:");
        Console.WriteLine("  - This utility emits producer evidence only.");
        Console.WriteLine("  - It does not write MT5 shadow packet format directly.");
    }

    private static T ReadJsonFile<T>(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Config file not found.", path);

        var json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidDataException($"Empty JSON file: {path}");

        var value = JsonSerializer.Deserialize<T>(json, JsonOptions);
        if (value is null)
            throw new InvalidDataException($"Could not parse JSON file: {path}");

        return value;
    }

    private static void WriteAtomicJson<T>(string outputPath, T payload)
    {
        var dir = Path.GetDirectoryName(outputPath);
        if (string.IsNullOrWhiteSpace(dir))
            throw new InvalidOperationException($"Invalid output path: {outputPath}");

        Directory.CreateDirectory(dir);

        var tempPath = Path.Combine(dir, $"{Path.GetFileName(outputPath)}.{Guid.NewGuid():N}.tmp");
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        File.WriteAllText(tempPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        try
        {
            if (File.Exists(outputPath))
                File.Replace(tempPath, outputPath, null);
            else
                File.Move(tempPath, outputPath);
        }
        catch
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
            throw;
        }
    }

    private static string ResolvePath(string path, string baseDirectory)
    {
        if (Path.IsPathRooted(path))
            return Path.GetFullPath(path);
        return Path.GetFullPath(Path.Combine(baseDirectory, path));
    }

    private static string ToIsoUtc(DateTimeOffset value)
    {
        return value.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
    }

    private static string NormalizeUpper(string? value)
    {
        return (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    private static string NormalizeLower(string? value)
    {
        return (value ?? string.Empty).Trim().ToLowerInvariant();
    }

    private sealed class ParsedArgs
    {
        public bool Success { get; init; }
        public string ErrorMessage { get; init; } = string.Empty;
        public string? Profile { get; init; }
        public string? Symbol { get; init; }
        public string? ExecutionSymbol { get; init; }
        public int? FreshnessSeconds { get; init; }
        public string? OutputFile { get; init; }
        public string? OutputDir { get; init; }
        public string? ConfigPath { get; init; }

        public static ParsedArgs Ok(
            string? profile,
            string? symbol,
            string? executionSymbol,
            int? freshnessSeconds,
            string? outputFile,
            string? outputDir,
            string? configPath) =>
            new()
            {
                Success = true,
                Profile = profile,
                Symbol = symbol,
                ExecutionSymbol = executionSymbol,
                FreshnessSeconds = freshnessSeconds,
                OutputFile = outputFile,
                OutputDir = outputDir,
                ConfigPath = configPath
            };

        public static ParsedArgs Fail(string message) =>
            new()
            {
                Success = false,
                ErrorMessage = message
            };
    }
}

public sealed class ProducerPrototypeConfig
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_PRODUCER_PROTOTYPE_CONFIG_V1";

    [JsonPropertyName("output_producer_input_path")]
    public string OutputProducerInputPath { get; set; } = "..\\..\\runtime\\producer_input";

    [JsonPropertyName("default_output_filename")]
    public string DefaultOutputFilename { get; set; } = "atas_export_payload.json";

    [JsonPropertyName("default_symbol")]
    public string DefaultSymbol { get; set; } = "XAUUSD";

    [JsonPropertyName("default_execution_symbol")]
    public string DefaultExecutionSymbol { get; set; } = "XAUUSD";

    [JsonPropertyName("default_freshness_seconds")]
    public int DefaultFreshnessSeconds { get; set; } = 180;

    [JsonPropertyName("default_profile")]
    public string DefaultProfile { get; set; } = "minimal";

    [JsonPropertyName("default_session_context")]
    public string DefaultSessionContext { get; set; } = "LONDON_NY_OVERLAP";

    [JsonPropertyName("profile_defaults")]
    public ProducerProfileDefaults ProfileDefaults { get; set; } = new();
}

public sealed class ProducerProfileDefaults
{
    [JsonPropertyName("minimal")]
    public ProducerProfileTemplate Minimal { get; set; } = new()
    {
        DataQualityState = "MEDIUM",
        PacketConfidence = 0.56,
        OverlayWeightHint = 0.18,
        MarketStateClass = "BALANCED"
    };

    [JsonPropertyName("rich")]
    public ProducerProfileTemplate Rich { get; set; } = new()
    {
        DataQualityState = "HIGH",
        PacketConfidence = 0.78,
        OverlayWeightHint = 0.23,
        MarketStateClass = "BALANCED_TO_EXPANSION"
    };
}

public sealed class ProducerProfileTemplate
{
    [JsonPropertyName("data_quality_state")]
    public string DataQualityState { get; set; } = "MEDIUM";

    [JsonPropertyName("packet_confidence")]
    public double PacketConfidence { get; set; } = 0.56;

    [JsonPropertyName("overlay_weight_hint")]
    public double OverlayWeightHint { get; set; } = 0.18;

    [JsonPropertyName("market_state_class")]
    public string MarketStateClass { get; set; } = "BALANCED";
}

public sealed class ProducerEvidencePacket
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_PRODUCER_EVIDENCE_V1";

    [JsonPropertyName("packet_id")]
    public string PacketId { get; set; } = string.Empty;

    [JsonPropertyName("source_platform")]
    public string SourcePlatform { get; set; } = "ATAS_PROTOTYPE";

    [JsonPropertyName("source_mode")]
    public string SourceMode { get; set; } = "LIVE";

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

    [JsonPropertyName("session_context")]
    public string SessionContext { get; set; } = "LONDON_NY_OVERLAP";

    [JsonPropertyName("data_quality_state")]
    public string DataQualityState { get; set; } = "MEDIUM";

    [JsonPropertyName("packet_confidence")]
    public double PacketConfidence { get; set; }

    [JsonPropertyName("signal_stability_window_sec")]
    public int SignalStabilityWindowSec { get; set; }

    [JsonPropertyName("replay_flag")]
    public bool ReplayFlag { get; set; } = false;

    [JsonPropertyName("market_state_class")]
    public string MarketStateClass { get; set; } = "BALANCED";

    [JsonPropertyName("ingestion_status")]
    public string IngestionStatus { get; set; } = "READY";

    [JsonPropertyName("overlay_enabled")]
    public bool OverlayEnabled { get; set; } = true;

    [JsonPropertyName("overlay_weight_hint")]
    public double OverlayWeightHint { get; set; }

    [JsonPropertyName("microstructure")]
    public ProducerMicrostructureEvidence Microstructure { get; set; } = new();

    [JsonPropertyName("level_candidates")]
    public List<ProducerLevelEvidenceCandidate> LevelCandidates { get; set; } = new();
}

public sealed class ProducerMicrostructureEvidence
{
    [JsonPropertyName("liquidity_sweep_state")]
    public string LiquiditySweepState { get; set; } = "NONE";

    [JsonPropertyName("absorption_state")]
    public string AbsorptionState { get; set; } = "NEUTRAL";

    [JsonPropertyName("delta_bias_state")]
    public string DeltaBiasState { get; set; } = "NEUTRAL";

    [JsonPropertyName("imbalance_state")]
    public string ImbalanceState { get; set; } = "NEUTRAL";

    [JsonPropertyName("liquidity_stability_state")]
    public string LiquidityStabilityState { get; set; } = "STABLE";

    [JsonPropertyName("continuation_exhaustion_hint")]
    public string ContinuationExhaustionHint { get; set; } = "NONE";
}

public sealed class ProducerLevelEvidenceCandidate
{
    [JsonPropertyName("level_price")]
    public double LevelPrice { get; set; }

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
    public string CandidateRole { get; set; } = string.Empty;

    [JsonPropertyName("market_behavior_tag")]
    public string MarketBehaviorTag { get; set; } = string.Empty;
}
