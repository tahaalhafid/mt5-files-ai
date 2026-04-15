using System.Text.Json;
using AtasSemanticAdapter.IO;
using AtasSemanticAdapter.Mapping;
using AtasSemanticAdapter.Models;
using AtasSemanticAdapter.Validation;

namespace AtasSemanticAdapter;

internal static class Program
{
    private const string DefaultConfigPath = "..\\config\\adapter_config.example.json";
    private const string DefaultSymbolMapPath = "..\\config\\symbol_map.example.json";
    private const string DefaultStatusPath = "..\\runtime\\adapter_status.json";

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

        var nowUtc = DateTimeOffset.UtcNow;
        var cwd = Directory.GetCurrentDirectory();
        var configPath = PathResolver.Resolve(parsed.ConfigPath ?? DefaultConfigPath, cwd);
        var symbolMapPath = PathResolver.Resolve(parsed.SymbolMapPath ?? DefaultSymbolMapPath, cwd);

        var status = new AdapterStatus
        {
            LastRunTimestamp = nowUtc.ToString("O"),
            LastInputPath = string.Empty,
            LastOutputPath = string.Empty,
            LastAcceptanceState = AdapterAcceptanceStates.Rejected,
            LastRejectionReason = AdapterRejectionReasons.NotEvaluated,
            AdapterMode = "ONE_SHOT_SHADOW_ONLY",
            TraceId = $"ATAS_ADAPTER_{nowUtc.ToUnixTimeSeconds()}_BOOTSTRAP",
            ShadowPacketWritten = false
        };

        var fallbackStatusPath = PathResolver.Resolve(DefaultStatusPath, cwd);
        var resolvedStatusPath = fallbackStatusPath;

        try
        {
            var config = JsonFileReader.ReadFromFile<AdapterConfig>(configPath, JsonOptions);
            var symbolMap = JsonFileReader.ReadFromFile<SymbolMapConfig>(symbolMapPath, JsonOptions);
            status.AdapterMode = string.IsNullOrWhiteSpace(config.AdapterMode)
                ? "ONE_SHOT_SHADOW_ONLY"
                : config.AdapterMode.Trim();

            var configError = ValidateConfig(config);
            if (!string.IsNullOrWhiteSpace(configError))
            {
                status.LastAcceptanceState = AdapterAcceptanceStates.Rejected;
                status.LastRejectionReason = configError;
                status.TraceId = $"ATAS_ADAPTER_{nowUtc.ToUnixTimeSeconds()}_CONFIG";
                AtomicJsonWriter.WriteAtomic(resolvedStatusPath, status, JsonOptions);
                Console.Error.WriteLine($"Rejected: {configError}");
                return 2;
            }

            var configDirectory = Path.GetDirectoryName(configPath) ?? cwd;
            var outputPath = PathResolver.Resolve(config.Mt5OutputPath, configDirectory);
            resolvedStatusPath = PathResolver.Resolve(config.StatusOutputPath, configDirectory);
            status.LastOutputPath = outputPath;
            var inputPath = ResolveInputPath(parsed, config, cwd, configDirectory);
            if (string.IsNullOrWhiteSpace(inputPath))
            {
                status.LastAcceptanceState = AdapterAcceptanceStates.Rejected;
                status.LastRejectionReason = AdapterRejectionReasons.MissingInputSource;
                status.TraceId = $"ATAS_ADAPTER_{nowUtc.ToUnixTimeSeconds()}_NO_INPUT";
                AtomicJsonWriter.WriteAtomic(resolvedStatusPath, status, JsonOptions);
                Console.Error.WriteLine($"Rejected: {AdapterRejectionReasons.MissingInputSource}");
                return 2;
            }

            status.LastInputPath = inputPath;

            using var inputDocument = JsonFileReader.ReadDocument(inputPath);
            var packet = JsonSerializer.Deserialize<ProducerEvidencePacket>(
                inputDocument.RootElement.GetRawText(),
                JsonOptions);

            if (packet is null)
            {
                status.LastAcceptanceState = AdapterAcceptanceStates.Rejected;
                status.LastRejectionReason = AdapterRejectionReasons.MalformedPayload;
                status.TraceId = $"ATAS_ADAPTER_{nowUtc.ToUnixTimeSeconds()}_MALFORMED";
                AtomicJsonWriter.WriteAtomic(resolvedStatusPath, status, JsonOptions);
                Console.Error.WriteLine($"Rejected: {AdapterRejectionReasons.MalformedPayload}");
                return 2;
            }

            var validation = EvidenceValidator.Validate(packet, inputDocument, config, symbolMap, nowUtc);
            PopulateStatusFromValidation(status, packet, validation);

            if (validation.Accepted)
            {
                var mt5Packet = PacketMapper.ToMt5ShadowPacket(packet, validation, config);
                AtomicJsonWriter.WriteAtomic(outputPath, mt5Packet, JsonOptions);
                status.ShadowPacketWritten = true;
                status.LevelCandidateCount = mt5Packet.LevelCandidates.Count;
                status.CrossInstrumentTranslationApplied = mt5Packet.CrossInstrumentTranslationApplied;
                status.PriceAnchorFieldsSuppressed = mt5Packet.PriceAnchorFieldsSuppressed;
                status.CrossInstrumentBasisValue = mt5Packet.CrossInstrumentBasisValue;
            }
            else
            {
                status.ShadowPacketWritten = false;
            }

            AtomicJsonWriter.WriteAtomic(resolvedStatusPath, status, JsonOptions);
            Console.WriteLine(validation.Accepted
                ? "ACCEPTED_SHADOW_ONLY"
                : $"REJECTED: {validation.RejectionReason}");

            return validation.Accepted ? 0 : 2;
        }
        catch (Exception ex)
        {
            status.LastAcceptanceState = AdapterAcceptanceStates.Error;
            status.LastRejectionReason = status.LastRejectionReason == AdapterRejectionReasons.NotEvaluated
                ? AdapterRejectionReasons.MalformedPayload
                : status.LastRejectionReason;
            status.ShadowPacketWritten = false;
            status.TraceId = $"ATAS_ADAPTER_{nowUtc.ToUnixTimeSeconds()}_ERROR";

            try
            {
                AtomicJsonWriter.WriteAtomic(resolvedStatusPath, status, JsonOptions);
            }
            catch
            {
                // Intentionally swallowed to avoid masking root failure.
            }

            Console.Error.WriteLine($"Adapter execution failed: {ex.Message}");
            return 1;
        }
    }

    private static void PopulateStatusFromValidation(
        AdapterStatus status,
        ProducerEvidencePacket packet,
        ValidationResult validation)
    {
        status.LastPacketId = packet.PacketId.Trim();
        status.LastAcceptanceState = validation.AcceptanceState;
        status.LastRejectionReason = validation.RejectionReason;
        status.SourceSymbol = string.IsNullOrWhiteSpace(validation.NormalizedSourceSymbol)
            ? packet.SourceSymbol.Trim().ToUpperInvariant()
            : validation.NormalizedSourceSymbol;
        status.ExecutionSymbol = string.IsNullOrWhiteSpace(validation.NormalizedExecutionSymbol)
            ? packet.ExecutionSymbol.Trim().ToUpperInvariant()
            : validation.NormalizedExecutionSymbol;
        status.SourceSymbolOriginal = string.IsNullOrWhiteSpace(packet.SourceSymbolOriginal)
            ? status.SourceSymbol
            : packet.SourceSymbolOriginal.Trim().ToUpperInvariant();
        status.CrossInstrumentTranslationApplied = packet.CrossInstrumentTranslationApplied ?? false;
        status.PriceAnchorFieldsSuppressed = packet.PriceAnchorFieldsSuppressed ?? false;
        status.CrossInstrumentBasisValue = packet.CrossInstrumentBasisValue;
        status.QualityState = validation.QualityState;
        status.FreshnessState = validation.FreshnessState;
        status.LevelCandidateCount = validation.BoundedLevelCandidateCount;
        status.PacketAgeMs = validation.PacketAgeMs;
        status.TraceId = validation.TraceId;
    }

    private static string ValidateConfig(AdapterConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.Mt5OutputPath))
            return AdapterRejectionReasons.ConfigInvalidMt5OutputPath;
        if (string.IsNullOrWhiteSpace(config.StatusOutputPath))
            return AdapterRejectionReasons.ConfigInvalidStatusOutputPath;
        var inputMode = NormalizeUpper(config.InputMode);
        if (inputMode != AdapterInputModes.DirectFile && inputMode != AdapterInputModes.ProducerInputFile)
            return AdapterRejectionReasons.ConfigInvalidInputMode;
        if (string.IsNullOrWhiteSpace(config.ProducerInputPath))
            return AdapterRejectionReasons.ConfigInvalidProducerInputPath;
        if (string.IsNullOrWhiteSpace(config.DefaultProducerInputFile))
            return AdapterRejectionReasons.ConfigInvalidDefaultProducerInputFile;
        if (config.MaxLevelCandidates < 1 || config.MaxLevelCandidates > 3)
            return AdapterRejectionReasons.ConfigInvalidMaxLevelCandidates;
        if (config.OverlayWeightCap <= 0.0 || config.OverlayWeightCap > 0.25)
            return AdapterRejectionReasons.ConfigInvalidOverlayCap;
        if (!config.EnforceShadowOnly)
            return AdapterRejectionReasons.ConfigInvalidConsumptionMode;
        if (config.AllowedSourceModes is null || config.AllowedSourceModes.Count == 0)
            return AdapterRejectionReasons.ConfigInvalidSourceModes;
        if (config.AllowedQualityStates is null || config.AllowedQualityStates.Count == 0)
            return AdapterRejectionReasons.ConfigInvalidQualityStates;
        if (config.MaxPacketAgeMs <= 0)
            return AdapterRejectionReasons.ConfigInvalidMaxPacketAge;
        if (config.MinPacketConfidence < 0.0 || config.MinPacketConfidence > 1.0)
            return AdapterRejectionReasons.ConfigInvalidMinConfidence;
        return string.Empty;
    }

    private static ParsedArgs ParseArgs(string[] args)
    {
        if (args.Length == 0)
            return ParsedArgs.Fail("Missing required arguments.");

        string? inputPath = null;
        string? configPath = null;
        string? symbolMapPath = null;
        string? inputMode = null;
        string? producerFile = null;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--input":
                case "-i":
                    inputPath = NextValue(args, ref i, arg);
                    if (inputPath is null)
                        return ParsedArgs.Fail($"Missing value for {arg}.");
                    break;
                case "--config":
                case "-c":
                    configPath = NextValue(args, ref i, arg);
                    if (configPath is null)
                        return ParsedArgs.Fail($"Missing value for {arg}.");
                    break;
                case "--symbol-map":
                case "-m":
                    symbolMapPath = NextValue(args, ref i, arg);
                    if (symbolMapPath is null)
                        return ParsedArgs.Fail($"Missing value for {arg}.");
                    break;
                case "--input-mode":
                    inputMode = NextValue(args, ref i, arg);
                    if (inputMode is null)
                        return ParsedArgs.Fail($"Missing value for {arg}.");
                    break;
                case "--producer-file":
                    producerFile = NextValue(args, ref i, arg);
                    if (producerFile is null)
                        return ParsedArgs.Fail($"Missing value for {arg}.");
                    break;
                case "--help":
                case "-h":
                    return ParsedArgs.Fail(string.Empty);
                default:
                    return ParsedArgs.Fail($"Unknown argument: {arg}");
            }
        }

        return ParsedArgs.Ok(inputPath, configPath, symbolMapPath, inputMode, producerFile);
    }

    private static string? NextValue(string[] args, ref int currentIndex, string switchName)
    {
        if (currentIndex + 1 >= args.Length)
            return null;

        var candidate = args[currentIndex + 1];
        if (candidate.StartsWith("-", StringComparison.Ordinal))
            return null;

        currentIndex += 1;
        return candidate;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("AtasSemanticAdapter one-shot mode");
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run --project AtasSemanticAdapter.csproj -- --input <producer_json> [--config <adapter_config_json>] [--symbol-map <symbol_map_json>]");
        Console.WriteLine("  dotnet run --project AtasSemanticAdapter.csproj -- --input-mode PRODUCER_INPUT_FILE --producer-file <producer_json_name> [--config <adapter_config_json>] [--symbol-map <symbol_map_json>]");
        Console.WriteLine("Notes:");
        Console.WriteLine("  - Consumption mode is enforced as SHADOW_ONLY.");
        Console.WriteLine("  - No live decision, risk, execution, or governance semantics are emitted.");
    }

    private static string? ResolveInputPath(ParsedArgs parsed, AdapterConfig config, string cwd, string configDirectory)
    {
        if (!string.IsNullOrWhiteSpace(parsed.InputPath))
            return PathResolver.Resolve(parsed.InputPath, cwd);

        var configuredMode = NormalizeUpper(config.InputMode);
        var requestedMode = NormalizeUpper(parsed.InputMode);
        var mode = string.IsNullOrWhiteSpace(requestedMode) ? configuredMode : requestedMode;

        if (mode == AdapterInputModes.ProducerInputFile || !string.IsNullOrWhiteSpace(parsed.ProducerFile))
        {
            var producerDirectory = PathResolver.Resolve(config.ProducerInputPath, configDirectory);
            var producerFile = string.IsNullOrWhiteSpace(parsed.ProducerFile)
                ? config.DefaultProducerInputFile
                : parsed.ProducerFile;

            return PathResolver.Resolve(Path.Combine(producerDirectory, producerFile), configDirectory);
        }

        return null;
    }

    private static string NormalizeUpper(string? value)
    {
        return (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    private sealed class ParsedArgs
    {
        public bool Success { get; init; }
        public string ErrorMessage { get; init; } = string.Empty;
        public string? InputPath { get; init; }
        public string? ConfigPath { get; init; }
        public string? SymbolMapPath { get; init; }
        public string? InputMode { get; init; }
        public string? ProducerFile { get; init; }

        public static ParsedArgs Ok(
            string? inputPath,
            string? configPath,
            string? symbolMapPath,
            string? inputMode,
            string? producerFile) =>
            new()
            {
                Success = true,
                InputPath = inputPath,
                ConfigPath = configPath,
                SymbolMapPath = symbolMapPath,
                InputMode = inputMode,
                ProducerFile = producerFile
            };

        public static ParsedArgs Fail(string message) =>
            new()
            {
                Success = false,
                ErrorMessage = message
            };
    }
}
