using System.Text.Json;
using AtasRealExporter.Acquisition;
using AtasRealExporter.Fusion;
using AtasRealExporter.Generation;
using AtasRealExporter.IO;
using AtasRealExporter.Mapping;
using AtasRealExporter.Models;
using AtasRealExporter.Validation;

namespace AtasRealExporter;

internal static class Program
{
    private const string DefaultConfigPath = "..\\config\\atas_exporter_runtime_config.example.json";
    private const string DefaultFusionConfigPath = "..\\config\\fusion_runtime.example.json";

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
        var fallbackStatusPath = PathResolver.Resolve("..\\runtime\\exporter_status.json", cwd);
        var statusPath = fallbackStatusPath;
        var status = new ExporterStatus
        {
            LastRunTimestamp = nowUtc.ToString("O"),
            ExporterMode = "ONE_SHOT_FILE_EXPORT",
            InputMode = ExporterInputModes.ProfileGeneration,
            SourceInputPath = string.Empty,
            SourceType = string.Empty,
            AcquisitionHandoffPath = string.Empty,
            ProfileUsed = "minimal",
            WriteStatus = "NOT_RUN",
            RejectionReason = "NONE",
            TraceId = $"ATAS_EXPORTER_{nowUtc.ToUnixTimeSeconds()}_BOOTSTRAP"
        };

        try
        {
            var config = JsonFileReader.ReadFromFile<ExporterConfig>(configPath, JsonOptions);
            var configDir = Path.GetDirectoryName(configPath) ?? cwd;
            statusPath = PathResolver.Resolve(config.StatusOutputPath, configDir);

            var inputMode = NormalizeUpper(parsed.InputMode ?? config.InputMode);
            status.InputMode = inputMode;
            var inputModeValidation = ExporterValidator.ValidateInputMode(inputMode);
            if (!inputModeValidation.Accepted)
            {
                status.WriteStatus = "REJECTED";
                status.RejectionReason = inputModeValidation.RejectionReason;
                status.ProfileUsed = string.Empty;
                AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                Console.Error.WriteLine($"Exporter rejected: {inputModeValidation.RejectionReason}");
                return 2;
            }

            if (inputMode == ExporterInputModes.FusionRuntimeBranch)
            {
                var fusionConfigPath = PathResolver.Resolve(
                    parsed.FusionConfigPath ?? DefaultFusionConfigPath,
                    cwd);

                var fusionResult = FusionBranchMerger.Execute(
                    fusionConfigPath,
                    config,
                    JsonOptions);

                status.LastRunTimestamp = DateTimeOffset.UtcNow.ToString("O");
                status.InputMode = inputMode;
                status.SourceInputPath = fusionResult.DatabentoInputPath;
                status.SourceType = "HYBRID_FUSION_BRANCH";
                status.AcquisitionHandoffPath = fusionResult.AcquisitionOutputPath;
                status.ProfileUsed = "fusion_runtime";
                status.PacketId = fusionResult.FusionPacketId;
                status.SourceSymbol = fusionResult.SourceSymbol;
                status.ExecutionSymbol = fusionResult.ExecutionSymbol;
                status.LevelCandidateCount = fusionResult.LevelCandidateCount;
                status.ProducerOutputPath = fusionResult.AcquisitionOutputPath;
                status.TraceId = fusionResult.TraceId;
                status.WriteStatus = fusionResult.Accepted ? "FUSION_WRITTEN" : "REJECTED";
                status.RejectionReason = fusionResult.RejectionReason;

                AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");

                if (!fusionResult.Accepted)
                {
                    Console.Error.WriteLine($"Fusion rejected: {fusionResult.RejectionReason}");
                    return 2;
                }

                Console.WriteLine("FUSION_WRITE_SUCCESS");
                Console.WriteLine($"acquisition_output={fusionResult.AcquisitionOutputPath}");
                Console.WriteLine($"fusion_packet_id={fusionResult.FusionPacketId}");
                return 0;
            }

            var sourceSymbol = NormalizeUpper(parsed.Symbol ?? config.SymbolDefaults.SourceSymbol);
            var executionSymbol = NormalizeUpper(parsed.ExecutionSymbol ?? config.SymbolDefaults.ExecutionSymbol);
            if (string.IsNullOrWhiteSpace(executionSymbol))
                executionSymbol = sourceSymbol;

            var configuredFreshness = parsed.FreshnessSeconds ?? config.FreshnessWindowSecondsDefault;
            var freshnessSeconds = configuredFreshness < 30 ? 30 : configuredFreshness;

            var producerDirectory = PathResolver.Resolve(config.ProducerInputTargetPath, configDir);
            var outputFile = string.IsNullOrWhiteSpace(parsed.OutputFile)
                ? config.DefaultProducerFilename
                : parsed.OutputFile.Trim();
            var outputPath = PathResolver.Resolve(Path.Combine(producerDirectory, outputFile), configDir);

            ProducerEvidencePacket packet;
            string profileUsed;
            string sourceInputPath;
            string sourceType;
            string acquisitionHandoffPath;
            string basisCaptureState = "NOT_EVALUATED";

            if (inputMode == ExporterInputModes.ObservationInputFile)
            {
                var observationPath = ResolveObservationInputPath(parsed.ObservationInputPath, config.ObservationInputPath, cwd, configDir);
                if (string.IsNullOrWhiteSpace(observationPath))
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = "OBSERVATION_INPUT_PATH_MISSING";
                    status.ProfileUsed = "observation_input";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine("Exporter rejected: OBSERVATION_INPUT_PATH_MISSING");
                    return 2;
                }

                sourceInputPath = observationPath;
                sourceType = "OBSERVATION_INPUT_FILE";
                acquisitionHandoffPath = string.Empty;
                status.SourceInputPath = sourceInputPath;
                status.SourceType = sourceType;
                status.AcquisitionHandoffPath = acquisitionHandoffPath;
                using var observationRawDoc = JsonFileReader.ReadDocument(observationPath);
                var observation = JsonSerializer.Deserialize<ObservationInputPayload>(
                    observationRawDoc.RootElement.GetRawText(),
                    JsonOptions);

                if (observation is null)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = "OBSERVATION_INPUT_PARSE_FAILED";
                    status.ProfileUsed = "observation_input";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine("Exporter rejected: OBSERVATION_INPUT_PARSE_FAILED");
                    return 2;
                }

                var observationValidation = ObservationInputValidator.Validate(observation, observationRawDoc, config);
                if (!observationValidation.Accepted)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = observationValidation.RejectionReason;
                    status.ProfileUsed = "observation_input";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine($"Exporter rejected: {observationValidation.RejectionReason}");
                    return 2;
                }

                packet = ObservationInputMapper.ToProducerEvidence(observation, nowUtc);
                profileUsed = "observation_input";
                basisCaptureState = string.IsNullOrWhiteSpace(observation.BasisCaptureState)
                    ? "OBSERVATION_INPUT_PASSTHROUGH"
                    : observation.BasisCaptureState.Trim().ToUpperInvariant();
                freshnessSeconds = DeriveFreshnessSeconds(packet.CreatedTime, packet.FreshUntil, freshnessSeconds);
            }
            else if (inputMode == ExporterInputModes.AcquisitionSourceFile)
            {
                var acquisitionSourceType = NormalizeUpper(parsed.AcquisitionSourceType ?? config.AcquisitionSourceType);
                var acquisitionSourceInputPath = ResolveAcquisitionSourceInputPath(
                    parsed.AcquisitionSourceInputPath,
                    config.AcquisitionSourceInputPath,
                    cwd,
                    configDir);
                var handoffPath = ResolveAcquisitionInputPath(
                    parsed.AcquisitionInputPath,
                    config.AcquisitionHandoffPath,
                    cwd,
                    configDir);

                if (string.IsNullOrWhiteSpace(acquisitionSourceInputPath))
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = "ACQUISITION_SOURCE_PATH_MISSING";
                    status.ProfileUsed = "acquisition_source_file";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine("Exporter rejected: ACQUISITION_SOURCE_PATH_MISSING");
                    return 2;
                }

                if (string.IsNullOrWhiteSpace(handoffPath))
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = "ACQUISITION_HANDOFF_PATH_MISSING";
                    status.ProfileUsed = "acquisition_source_file";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine("Exporter rejected: ACQUISITION_HANDOFF_PATH_MISSING");
                    return 2;
                }

                sourceInputPath = acquisitionSourceInputPath;
                sourceType = acquisitionSourceType;
                acquisitionHandoffPath = handoffPath;
                status.SourceInputPath = sourceInputPath;
                status.SourceType = sourceType;
                status.AcquisitionHandoffPath = acquisitionHandoffPath;

                var source = AcquisitionSourceFactory.Create(acquisitionSourceType);
                if (source is null)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = "ACQUISITION_SOURCE_TYPE_INVALID";
                    status.ProfileUsed = "acquisition_source_file";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine("Exporter rejected: ACQUISITION_SOURCE_TYPE_INVALID");
                    return 2;
                }

                var sourceContext = new AcquisitionSourceContext
                {
                    SourceType = acquisitionSourceType,
                    SourceInputPath = acquisitionSourceInputPath,
                    HandoffPath = handoffPath
                };

                var acquired = source.TryAcquire(sourceContext, JsonOptions);
                if (!acquired.Success || acquired.Payload is null || acquired.RawDocument is null)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = acquired.RejectionReason;
                    status.ProfileUsed = "acquisition_source_file";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine($"Exporter rejected: {acquired.RejectionReason}");
                    return 2;
                }

                using (acquired.RawDocument)
                {
                    var acquisitionValidation = AcquisitionInputValidator.Validate(acquired.Payload, acquired.RawDocument, config);
                    if (!acquisitionValidation.Accepted)
                    {
                        status.WriteStatus = "REJECTED";
                        status.RejectionReason = acquisitionValidation.RejectionReason;
                        status.ProfileUsed = "acquisition_source_file";
                        AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                        Console.Error.WriteLine($"Exporter rejected: {acquisitionValidation.RejectionReason}");
                        return 2;
                    }
                }

                basisCaptureState = CrossInstrumentBasisCapture.Apply(acquired.Payload, config, configDir, nowUtc);
                NormalizeAcquisitionLineage(acquired.Payload, "ACQUISITION_SOURCE_FILE_DROP");

                try
                {
                    AcquisitionHandoffService.WriteHandoff(acquired.Payload, handoffPath, JsonOptions, config.WritePolicy.TempSuffix);
                }
                catch
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = "ACQUISITION_HANDOFF_WRITE_FAILED";
                    status.ProfileUsed = "acquisition_source_file";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine("Exporter rejected: ACQUISITION_HANDOFF_WRITE_FAILED");
                    return 2;
                }

                var observation = AcquisitionInputMapper.ToObservationInput(acquired.Payload, nowUtc);
                var mappedObservationValidation = ObservationInputValidator.ValidateMapped(observation, config);
                if (!mappedObservationValidation.Accepted)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = $"ACQUISITION_SOURCE_MAPPED_{mappedObservationValidation.RejectionReason}";
                    status.ProfileUsed = "acquisition_source_file";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine($"Exporter rejected: {status.RejectionReason}");
                    return 2;
                }

                packet = ObservationInputMapper.ToProducerEvidence(observation, nowUtc);
                profileUsed = "acquisition_source_file";
                freshnessSeconds = DeriveFreshnessSeconds(packet.CreatedTime, packet.FreshUntil, freshnessSeconds);
            }
            else if (inputMode == ExporterInputModes.AcquisitionInputFile)
            {
                var acquisitionPath = ResolveAcquisitionInputPath(
                    parsed.AcquisitionInputPath,
                    config.AcquisitionInputPath,
                    cwd,
                    configDir);

                if (string.IsNullOrWhiteSpace(acquisitionPath))
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = "ACQUISITION_INPUT_PATH_MISSING";
                    status.ProfileUsed = "acquisition_input";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine("Exporter rejected: ACQUISITION_INPUT_PATH_MISSING");
                    return 2;
                }

                sourceInputPath = acquisitionPath;
                sourceType = "ACQUISITION_INPUT_FILE";
                acquisitionHandoffPath = acquisitionPath;
                status.SourceInputPath = sourceInputPath;
                status.SourceType = sourceType;
                status.AcquisitionHandoffPath = acquisitionHandoffPath;
                using var acquisitionRawDoc = JsonFileReader.ReadDocument(acquisitionPath);
                var acquisition = JsonSerializer.Deserialize<AcquisitionInputPayload>(
                    acquisitionRawDoc.RootElement.GetRawText(),
                    JsonOptions);

                if (acquisition is null)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = "ACQUISITION_INPUT_PARSE_FAILED";
                    status.ProfileUsed = "acquisition_input";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine("Exporter rejected: ACQUISITION_INPUT_PARSE_FAILED");
                    return 2;
                }

                var acquisitionValidation = AcquisitionInputValidator.Validate(acquisition, acquisitionRawDoc, config);
                if (!acquisitionValidation.Accepted)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = acquisitionValidation.RejectionReason;
                    status.ProfileUsed = "acquisition_input";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine($"Exporter rejected: {acquisitionValidation.RejectionReason}");
                    return 2;
                }

                basisCaptureState = CrossInstrumentBasisCapture.Apply(acquisition, config, configDir, nowUtc);
                NormalizeAcquisitionLineage(acquisition, "ACQUISITION_INPUT_FILE");

                var observation = AcquisitionInputMapper.ToObservationInput(acquisition, nowUtc);
                var mappedObservationValidation = ObservationInputValidator.ValidateMapped(observation, config);
                if (!mappedObservationValidation.Accepted)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = $"ACQUISITION_MAPPED_{mappedObservationValidation.RejectionReason}";
                    status.ProfileUsed = "acquisition_input";
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine($"Exporter rejected: {status.RejectionReason}");
                    return 2;
                }

                packet = ObservationInputMapper.ToProducerEvidence(observation, nowUtc);
                profileUsed = "acquisition_input";
                freshnessSeconds = DeriveFreshnessSeconds(packet.CreatedTime, packet.FreshUntil, freshnessSeconds);
            }
            else
            {
                sourceInputPath = "PROFILE_GENERATION_INTERNAL";
                sourceType = "PROFILE_GENERATION_INTERNAL";
                acquisitionHandoffPath = string.Empty;
                status.SourceInputPath = sourceInputPath;
                status.SourceType = sourceType;
                status.AcquisitionHandoffPath = acquisitionHandoffPath;
                var profile = NormalizeLower(parsed.Profile ?? config.ProfileModeDefault);
                var profileValidation = ExporterValidator.ValidateProfileName(profile);
                if (!profileValidation.Accepted)
                {
                    status.WriteStatus = "REJECTED";
                    status.RejectionReason = profileValidation.RejectionReason;
                    status.ProfileUsed = profile;
                    AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                    Console.Error.WriteLine($"Exporter rejected: {profileValidation.RejectionReason}");
                    return 2;
                }

                packet = ProducerEvidenceFactory.BuildPacket(
                    profile,
                    sourceSymbol,
                    executionSymbol,
                    freshnessSeconds,
                    nowUtc,
                    config);
                profileUsed = profile;
                basisCaptureState = "PROFILE_GENERATION_NO_BASIS_CAPTURE";
            }

            var validation = ExporterValidator.ValidateProducerPacket(packet, freshnessSeconds, config, JsonOptions);
            status = BuildStatus(
                config,
                inputMode,
                sourceInputPath,
                sourceType,
                acquisitionHandoffPath,
                profileUsed,
                packet,
                freshnessSeconds,
                outputPath,
                validation,
                basisCaptureState,
                nowUtc);

            if (!validation.Accepted)
            {
                AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
                Console.Error.WriteLine($"Exporter rejected: {validation.RejectionReason}");
                return 2;
            }

            AtomicJsonWriter.WriteAtomic(outputPath, packet, JsonOptions, config.WritePolicy.TempSuffix);
            status.WriteStatus = "WRITTEN";
            status.RejectionReason = "NONE";
            AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");

            Console.WriteLine("EXPORTER_WRITE_SUCCESS");
            Console.WriteLine($"input_mode={inputMode}");
            Console.WriteLine($"profile={profileUsed}");
            Console.WriteLine($"producer_output={outputPath}");
            Console.WriteLine($"packet_id={packet.PacketId}");
            return 0;
        }
        catch (Exception ex)
        {
            status.WriteStatus = "ERROR";
            status.RejectionReason = "EXPORTER_RUNTIME_ERROR";
            status.TraceId = $"ATAS_EXPORTER_{nowUtc.ToUnixTimeSeconds()}_ERROR";
            try
            {
                AtomicJsonWriter.WriteAtomic(statusPath, status, JsonOptions, ".tmp");
            }
            catch
            {
                // Preserve root error.
            }

            Console.Error.WriteLine($"Exporter failed: {ex.Message}");
            return 1;
        }
    }

    private static ExporterStatus BuildStatus(
        ExporterConfig config,
        string inputMode,
        string sourceInputPath,
        string sourceType,
        string acquisitionHandoffPath,
        string profile,
        ProducerEvidencePacket packet,
        int freshnessSeconds,
        string outputPath,
        ExporterValidationResult validation,
        string basisCaptureState,
        DateTimeOffset nowUtc)
    {
        return new ExporterStatus
        {
            LastRunTimestamp = nowUtc.ToString("O"),
            ExporterMode = string.IsNullOrWhiteSpace(config.ExporterMode)
                ? "ONE_SHOT_FILE_EXPORT"
                : config.ExporterMode.Trim(),
            InputMode = inputMode,
            SourceInputPath = sourceInputPath,
            SourceType = sourceType,
            AcquisitionHandoffPath = acquisitionHandoffPath,
            ProfileUsed = profile,
            PacketId = packet.PacketId,
            SourceSymbol = packet.SourceSymbol,
            ExecutionSymbol = packet.ExecutionSymbol,
            FreshnessSeconds = freshnessSeconds,
            LevelCandidateCount = packet.LevelCandidates.Count,
            SourceReferencePrice = packet.SourceReferencePrice,
            ExecutionReferencePrice = packet.ExecutionReferencePrice,
            CrossInstrumentBasisValue = packet.CrossInstrumentBasisValue,
            CrossInstrumentTranslationApplied = packet.CrossInstrumentTranslationApplied,
            PriceAnchorFieldsSuppressed = packet.PriceAnchorFieldsSuppressed,
            BasisCaptureState = string.IsNullOrWhiteSpace(basisCaptureState)
                ? "NOT_EVALUATED"
                : basisCaptureState,
            ProducerOutputPath = outputPath,
            WriteStatus = validation.Accepted ? "VALIDATED_PENDING_WRITE" : "REJECTED",
            RejectionReason = validation.Accepted ? "NONE" : validation.RejectionReason,
            TraceId = $"ATAS_EXPORTER_{nowUtc.ToUnixTimeSeconds()}_{Guid.NewGuid():N}"[..48]
        };
    }

    private static void NormalizeAcquisitionLineage(AcquisitionInputPayload payload, string sourceStage)
    {
        if (payload is null)
            return;

        payload.PacketId = FirstNonEmpty(
            payload.PacketId,
            payload.AcquisitionEventId,
            payload.SourcePacketId);
        payload.AcquisitionEventId = FirstNonEmpty(
            payload.AcquisitionEventId,
            payload.PacketId,
            payload.SourcePacketId);
        payload.SourcePacketId = FirstNonEmpty(
            payload.SourcePacketId,
            payload.PacketId,
            payload.AcquisitionEventId);
        payload.SourceTraceId = FirstNonEmpty(payload.SourceTraceId, payload.TraceId);
        payload.SourceStage = FirstNonEmpty(payload.SourceStage, sourceStage);
        payload.LineageContinuityState = FirstNonEmpty(
            payload.LineageContinuityState,
            "SOURCE_PROMOTED_TO_ACQUISITION");
    }

    private static string FirstNonEmpty(params string[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();
        }

        return string.Empty;
    }

    private static ParsedArgs ParseArgs(string[] args)
    {
        string? profile = null;
        string? symbol = null;
        string? executionSymbol = null;
        int? freshnessSeconds = null;
        string? configPath = null;
        string? outputFile = null;
        string? inputMode = null;
        string? observationInputPath = null;
        string? acquisitionInputPath = null;
        string? acquisitionSourceInputPath = null;
        string? acquisitionSourceType = null;
        string? fusionConfigPath = null;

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
                case "--config":
                case "-c":
                    configPath = NextValue(args, ref i, arg);
                    if (configPath is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--output-file":
                    outputFile = NextValue(args, ref i, arg);
                    if (outputFile is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--input-mode":
                    inputMode = NextValue(args, ref i, arg);
                    if (inputMode is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--observation-input":
                    observationInputPath = NextValue(args, ref i, arg);
                    if (observationInputPath is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--acquisition-input":
                    acquisitionInputPath = NextValue(args, ref i, arg);
                    if (acquisitionInputPath is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--acquisition-source-input":
                    acquisitionSourceInputPath = NextValue(args, ref i, arg);
                    if (acquisitionSourceInputPath is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--acquisition-source-type":
                    acquisitionSourceType = NextValue(args, ref i, arg);
                    if (acquisitionSourceType is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--fusion-config":
                    fusionConfigPath = NextValue(args, ref i, arg);
                    if (fusionConfigPath is null) return ParsedArgs.Fail($"Missing value for {arg}");
                    break;
                case "--help":
                case "-h":
                    return ParsedArgs.Fail(string.Empty);
                default:
                    return ParsedArgs.Fail($"Unknown argument: {arg}");
            }
        }

        return ParsedArgs.Ok(
            profile,
            symbol,
            executionSymbol,
            freshnessSeconds,
            configPath,
            outputFile,
            inputMode,
            observationInputPath,
            acquisitionInputPath,
            acquisitionSourceInputPath,
            acquisitionSourceType,
            fusionConfigPath);
    }

    private static string? NextValue(string[] args, ref int idx, string argName)
    {
        if (idx + 1 >= args.Length)
            return null;
        var value = args[idx + 1];
        if (value.StartsWith("-", StringComparison.Ordinal))
            return null;
        idx += 1;
        return value;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("ATAS Real Exporter (bounded one-shot)");
        Console.WriteLine("Usage:");
        Console.WriteLine("  Profile mode:");
        Console.WriteLine("    dotnet run --project AtasRealExporter.csproj -- --input-mode PROFILE_GENERATION --profile <minimal|rich> [--symbol XAUUSD] [--execution-symbol XAUUSD] [--freshness-seconds 180] [--output-file atas_export_payload.json] [--config ..\\config\\atas_exporter_runtime_config.example.json]");
        Console.WriteLine("  Observation mode:");
        Console.WriteLine("    dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\\examples\\observation_input_minimal_valid.json [--output-file atas_export_payload.json] [--config ..\\config\\atas_exporter_runtime_config.example.json]");
        Console.WriteLine("  Acquisition mode:");
        Console.WriteLine("    dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\\runtime\\acquisition_input\\acquisition_input_payload.json [--output-file atas_export_payload.json] [--config ..\\config\\atas_exporter_runtime_config.example.json]");
        Console.WriteLine("  Acquisition source mode:");
        Console.WriteLine("    dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_SOURCE_FILE [--acquisition-source-type ATAS_EXPORT_FILE_DROP] [--acquisition-source-input ..\\runtime\\acquisition_source\\atas_observation_export.json] [--acquisition-input ..\\runtime\\acquisition_input\\acquisition_input_payload.json] [--output-file atas_export_payload.json] [--config ..\\config\\atas_exporter_runtime_config.example.json]");
        Console.WriteLine("  Fusion branch mode:");
        Console.WriteLine("    dotnet run --project AtasRealExporter.csproj -- --input-mode FUSION_RUNTIME_BRANCH [--fusion-config ..\\config\\fusion_runtime.example.json] [--config ..\\config\\atas_exporter_runtime_config.example.json]");
        Console.WriteLine("Notes:");
        Console.WriteLine("  - Writes producer evidence only.");
        Console.WriteLine("  - Non-fusion modes write to runtime/producer_input only.");
        Console.WriteLine("  - Fusion mode writes bounded acquisition payload to runtime/acquisition_input only.");
        Console.WriteLine("  - Does not write MT5 shadow packet output directly.");
    }

    private static int DeriveFreshnessSeconds(string createdTime, string freshUntil, int fallback)
    {
        if (!DateTimeOffset.TryParse(createdTime, out var created))
            return fallback;
        if (!DateTimeOffset.TryParse(freshUntil, out var fresh))
            return fallback;
        var delta = (int)Math.Max(30, Math.Round((fresh - created).TotalSeconds));
        return delta > 1800 ? 1800 : delta;
    }

    private static string ResolveObservationInputPath(
        string? cliPath,
        string? configPath,
        string cwd,
        string configDirectory)
    {
        if (!string.IsNullOrWhiteSpace(cliPath))
            return PathResolver.Resolve(cliPath, cwd);
        if (!string.IsNullOrWhiteSpace(configPath))
            return PathResolver.Resolve(configPath, configDirectory);
        return string.Empty;
    }

    private static string ResolveAcquisitionInputPath(
        string? cliPath,
        string? configPath,
        string cwd,
        string configDirectory)
    {
        if (!string.IsNullOrWhiteSpace(cliPath))
            return PathResolver.Resolve(cliPath, cwd);
        if (!string.IsNullOrWhiteSpace(configPath))
            return PathResolver.Resolve(configPath, configDirectory);
        return string.Empty;
    }

    private static string ResolveAcquisitionSourceInputPath(
        string? cliPath,
        string? configPath,
        string cwd,
        string configDirectory)
    {
        if (!string.IsNullOrWhiteSpace(cliPath))
            return PathResolver.Resolve(cliPath, cwd);
        if (!string.IsNullOrWhiteSpace(configPath))
            return PathResolver.Resolve(configPath, configDirectory);
        return string.Empty;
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
        public string? ConfigPath { get; init; }
        public string? OutputFile { get; init; }
        public string? InputMode { get; init; }
        public string? ObservationInputPath { get; init; }
        public string? AcquisitionInputPath { get; init; }
        public string? AcquisitionSourceInputPath { get; init; }
        public string? AcquisitionSourceType { get; init; }
        public string? FusionConfigPath { get; init; }

        public static ParsedArgs Ok(
            string? profile,
            string? symbol,
            string? executionSymbol,
            int? freshnessSeconds,
            string? configPath,
            string? outputFile,
            string? inputMode,
            string? observationInputPath,
            string? acquisitionInputPath,
            string? acquisitionSourceInputPath,
            string? acquisitionSourceType,
            string? fusionConfigPath) =>
            new()
            {
                Success = true,
                Profile = profile,
                Symbol = symbol,
                ExecutionSymbol = executionSymbol,
                FreshnessSeconds = freshnessSeconds,
                ConfigPath = configPath,
                OutputFile = outputFile,
                InputMode = inputMode,
                ObservationInputPath = observationInputPath,
                AcquisitionInputPath = acquisitionInputPath,
                AcquisitionSourceInputPath = acquisitionSourceInputPath,
                AcquisitionSourceType = acquisitionSourceType,
                FusionConfigPath = fusionConfigPath
            };

        public static ParsedArgs Fail(string message) =>
            new()
            {
                Success = false,
                ErrorMessage = message
            };
    }
}
