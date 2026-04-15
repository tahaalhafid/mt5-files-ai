using System.Text.Json;
using AtasRealExporter.IO;
using AtasRealExporter.Models;
using AtasRealExporter.Validation;

namespace AtasRealExporter.Fusion;

internal static class FusionBranchMerger
{
    public static FusionExecutionResult Execute(
        string fusionConfigPath,
        ExporterConfig exporterConfig,
        JsonSerializerOptions options)
    {
        var nowUtc = DateTimeOffset.UtcNow;
        var fusionConfig = JsonFileReader.ReadFromFile<FusionRuntimeConfig>(fusionConfigPath, options);
        var configValidation = FusionValidator.ValidateConfig(fusionConfig);
        var configDir = Path.GetDirectoryName(fusionConfigPath) ?? Directory.GetCurrentDirectory();

        var databentoPath = PathResolver.Resolve(fusionConfig.DatabentoSourcePacketPath, configDir);
        var atasPath = PathResolver.Resolve(fusionConfig.AtasSemanticPacketPath, configDir);
        var acquisitionOutputPath = PathResolver.Resolve(fusionConfig.AcquisitionOutputPath, configDir);
        var fusionStatusPath = PathResolver.Resolve(fusionConfig.FusionStatusOutputPath, configDir);
        var tempSuffix = string.IsNullOrWhiteSpace(fusionConfig.WritePolicy.TempSuffix)
            ? ".tmp"
            : fusionConfig.WritePolicy.TempSuffix;

        var result = new FusionExecutionResult
        {
            DatabentoInputPath = databentoPath,
            AtasInputPath = atasPath,
            AcquisitionOutputPath = acquisitionOutputPath
        };

        if (!configValidation.Accepted)
        {
            WriteRejectedStatus(
                fusionConfig,
                fusionStatusPath,
                "FUSION_CONFIG_REJECTED",
                configValidation.RejectionReason,
                result,
                options,
                tempSuffix);
            result.Accepted = false;
            result.RejectionReason = configValidation.RejectionReason;
            return result;
        }

        var databentoState = ReadDatabentoInput(databentoPath, options);
        var atasState = ReadAtasInput(atasPath, options);
        result.DatabentoPresent = databentoState.Present;
        result.AtasPresent = atasState.Present;

        if (databentoState.Present && databentoState.Packet is not null)
        {
            result.SourceSymbol = databentoState.Packet.SourceSymbol;
            result.ExecutionSymbol = databentoState.Packet.ExecutionSymbol;
        }

        if (!databentoState.Present && !atasState.Present)
        {
            WriteRejectedStatus(
                fusionConfig,
                fusionStatusPath,
                "REJECTED",
                "FUSION_NO_SOURCES_PRESENT",
                result,
                options,
                tempSuffix,
                "No Databento or ATAS branch packet is available for fusion.");
            result.Accepted = false;
            result.RejectionReason = "FUSION_NO_SOURCES_PRESENT";
            return result;
        }

        if (!databentoState.Present && atasState.Present)
        {
            WriteRejectedStatus(
                fusionConfig,
                fusionStatusPath,
                "REJECTED",
                "FUSION_DATABENTO_PRIMARY_REQUIRED",
                result,
                options,
                tempSuffix,
                "ATAS secondary branch cannot auto-promote to primary in HY-3.");
            result.Accepted = false;
            result.RejectionReason = "FUSION_DATABENTO_PRIMARY_REQUIRED";
            return result;
        }

        if (databentoState.ValidationState == "REJECTED")
        {
            WriteRejectedStatus(
                fusionConfig,
                fusionStatusPath,
                "REJECTED",
                databentoState.ValidationReason,
                result,
                options,
                tempSuffix,
                "Databento source packet failed validation.");
            result.Accepted = false;
            result.RejectionReason = databentoState.ValidationReason;
            return result;
        }

        if (atasState.Present && atasState.ValidationState == "REJECTED")
        {
            WriteRejectedStatus(
                fusionConfig,
                fusionStatusPath,
                "REJECTED",
                atasState.ValidationReason,
                result,
                options,
                tempSuffix,
                "ATAS semantic packet failed validation.");
            result.Accepted = false;
            result.RejectionReason = atasState.ValidationReason;
            return result;
        }

        var databentoPacket = databentoState.Packet!;
        AtasSemanticSourceEnvelope? atasPacket = atasState.Packet;
        var symbolAlignmentState = "NOT_CHECKED";
        var freshnessAlignmentState = "NOT_CHECKED";

        if (atasPacket is not null && fusionConfig.SymbolAlignmentRequired)
        {
            var symbolAlignment = FusionValidator.ValidateSymbolAlignment(databentoPacket, atasPacket);
            if (!symbolAlignment.Accepted)
            {
                WriteRejectedStatus(
                    fusionConfig,
                    fusionStatusPath,
                    "REJECTED",
                    symbolAlignment.RejectionReason,
                    result,
                    options,
                    tempSuffix,
                    "Databento and ATAS symbols are not aligned.");
                result.Accepted = false;
                result.RejectionReason = symbolAlignment.RejectionReason;
                return result;
            }

            symbolAlignmentState = "ALIGNED";
        }
        else if (atasPacket is null)
        {
            symbolAlignmentState = "NOT_APPLICABLE";
        }

        if (atasPacket is not null && fusionConfig.FreshnessAlignmentRequired)
        {
            var freshnessAlignment = FusionValidator.ValidateFreshnessAlignment(
                databentoPacket,
                atasPacket,
                fusionConfig.MaxBranchTimeSkewSec);
            if (!freshnessAlignment.Accepted)
            {
                WriteRejectedStatus(
                    fusionConfig,
                    fusionStatusPath,
                    "REJECTED",
                    freshnessAlignment.RejectionReason,
                    result,
                    options,
                    tempSuffix,
                    "Databento and ATAS freshness windows are not aligned.");
                result.Accepted = false;
                result.RejectionReason = freshnessAlignment.RejectionReason;
                return result;
            }

            freshnessAlignmentState = "ALIGNED";
        }
        else if (atasPacket is null)
        {
            freshnessAlignmentState = "NOT_APPLICABLE";
        }

        var concordance = BuildConcordance(databentoPacket, atasPacket, symbolAlignmentState, freshnessAlignmentState);
        var fused = BuildFusedEnvelope(databentoPacket, atasPacket, nowUtc, concordance);

        using var fusedRawDocument = JsonDocument.Parse(JsonSerializer.Serialize(fused.AcquisitionPayload, options));
        var acquisitionValidation = AcquisitionInputValidator.Validate(fused.AcquisitionPayload, fusedRawDocument, exporterConfig);
        if (!acquisitionValidation.Accepted)
        {
            WriteRejectedStatus(
                fusionConfig,
                fusionStatusPath,
                "REJECTED",
                $"FUSION_ACQUISITION_{acquisitionValidation.RejectionReason}",
                result,
                options,
                tempSuffix,
                "Fused acquisition packet failed bounded acquisition validation.");
            result.Accepted = false;
            result.RejectionReason = $"FUSION_ACQUISITION_{acquisitionValidation.RejectionReason}";
            return result;
        }

        FusionRuntimeWriter.WriteAcquisitionPayload(
            acquisitionOutputPath,
            fused.AcquisitionPayload,
            options,
            tempSuffix);

        var acceptedStatus = new FusionRuntimeStatus
        {
            FusionState = "READY",
            LastAcceptanceState = "ACCEPTED",
            LastRejectionReason = "NONE",
            FusionPacketId = fused.FusionPacketId,
            TraceId = fused.TraceId,
            PrimarySource = FusionPrimarySources.Databento,
            DatabentoPresent = true,
            AtasPresent = atasPacket is not null,
            AtasEnrichmentPresent = atasPacket is not null,
            ConcordanceState = fused.Concordance.ConcordanceState,
            ConflictState = fused.Concordance.ConflictState,
            SymbolAlignmentState = fused.Concordance.SymbolAlignmentState,
            FreshnessAlignmentState = fused.Concordance.FreshnessAlignmentState,
            SourceSymbol = fused.AcquisitionPayload.SourceSymbol,
            ExecutionSymbol = fused.AcquisitionPayload.ExecutionSymbol,
            AcquisitionOutputPath = acquisitionOutputPath,
            StatusTimestamp = nowUtc.ToString("O"),
            SemanticAdapterMandatory = fusionConfig.SemanticAdapterMandatory,
            DirectMt5WriteAllowed = fusionConfig.DirectMt5WriteAllowed,
            ShadowOnly = true,
            Notes = atasPacket is null
                ? "Databento-only fusion accepted. ATAS enrichment absent."
                : "Databento primary with ATAS semantic enrichment accepted."
        };

        FusionRuntimeWriter.WriteStatus(fusionStatusPath, acceptedStatus, options, tempSuffix);

        result.Accepted = true;
        result.RejectionReason = "NONE";
        result.FusionPacketId = fused.FusionPacketId;
        result.TraceId = fused.TraceId;
        result.SourceSymbol = fused.AcquisitionPayload.SourceSymbol;
        result.ExecutionSymbol = fused.AcquisitionPayload.ExecutionSymbol;
        result.LevelCandidateCount = fused.AcquisitionPayload.LevelBehaviorCandidates.Count;
        result.AtasEnrichmentPresent = atasPacket is not null;
        return result;
    }

    private static FusionDatabentoInputState ReadDatabentoInput(string path, JsonSerializerOptions options)
    {
        if (!File.Exists(path))
        {
            return new FusionDatabentoInputState
            {
                Present = false,
                PacketPath = path,
                ValidationState = "MISSING",
                ValidationReason = "DATABENTO_SOURCE_PACKET_MISSING"
            };
        }

        try
        {
            using var rawDoc = JsonFileReader.ReadDocument(path);
            var packet = JsonSerializer.Deserialize<DatabentoSourceEnvelope>(rawDoc.RootElement.GetRawText(), options);
            if (packet is null)
            {
                return new FusionDatabentoInputState
                {
                    Present = true,
                    PacketPath = path,
                    ValidationState = "REJECTED",
                    ValidationReason = "DATABENTO_SOURCE_PARSE_FAILED"
                };
            }

            var validation = DatabentoSourceValidator.Validate(packet, rawDoc);
            return new FusionDatabentoInputState
            {
                Present = true,
                PacketPath = path,
                ValidationState = validation.Accepted ? "ACCEPTED" : "REJECTED",
                ValidationReason = validation.Accepted ? "NONE" : validation.RejectionReason,
                Packet = packet
            };
        }
        catch
        {
            return new FusionDatabentoInputState
            {
                Present = true,
                PacketPath = path,
                ValidationState = "REJECTED",
                ValidationReason = "DATABENTO_SOURCE_MALFORMED_JSON"
            };
        }
    }

    private static FusionAtasInputState ReadAtasInput(string path, JsonSerializerOptions options)
    {
        if (!File.Exists(path))
        {
            return new FusionAtasInputState
            {
                Present = false,
                PacketPath = path,
                ValidationState = "MISSING",
                ValidationReason = "ATAS_SEMANTIC_PACKET_MISSING"
            };
        }

        try
        {
            using var rawDoc = JsonFileReader.ReadDocument(path);
            var packet = JsonSerializer.Deserialize<AtasSemanticSourceEnvelope>(rawDoc.RootElement.GetRawText(), options);
            if (packet is null)
            {
                return new FusionAtasInputState
                {
                    Present = true,
                    PacketPath = path,
                    ValidationState = "REJECTED",
                    ValidationReason = "ATAS_SEMANTIC_PARSE_FAILED"
                };
            }

            var validation = AtasSemanticSourceValidator.Validate(packet, rawDoc);
            return new FusionAtasInputState
            {
                Present = true,
                PacketPath = path,
                ValidationState = validation.Accepted ? "ACCEPTED" : "REJECTED",
                ValidationReason = validation.Accepted ? "NONE" : validation.RejectionReason,
                Packet = packet
            };
        }
        catch
        {
            return new FusionAtasInputState
            {
                Present = true,
                PacketPath = path,
                ValidationState = "REJECTED",
                ValidationReason = "ATAS_SEMANTIC_MALFORMED_JSON"
            };
        }
    }

    private static FusionConcordanceMetadata BuildConcordance(
        DatabentoSourceEnvelope databento,
        AtasSemanticSourceEnvelope? atas,
        string symbolAlignmentState,
        string freshnessAlignmentState)
    {
        if (atas is null)
        {
            return new FusionConcordanceMetadata
            {
                ConcordanceState = FusionConcordanceStates.NotAvailable,
                ConflictState = "NO_SECONDARY_BRANCH",
                SymbolAlignmentState = symbolAlignmentState,
                FreshnessAlignmentState = freshnessAlignmentState,
                Notes = "ATAS semantic branch absent. Databento-only fusion path."
            };
        }

        var dbBias = NormalizeDirection(databento.MarketState.BookPressureState);
        var atasBias = NormalizeDirection(
            $"{atas.MicrostructureInterpretation.DeltaBiasState}_{atas.MicrostructureInterpretation.ImbalanceState}");

        var concordanceState = FusionConcordanceStates.Neutral;
        var conflictState = "NONE";
        var notes = "Databento and ATAS are directionally neutral.";

        if (dbBias == "BUY" && atasBias == "BUY" || dbBias == "SELL" && atasBias == "SELL")
        {
            concordanceState = FusionConcordanceStates.Concordant;
            notes = "Databento primary and ATAS semantic cues are directionally aligned.";
        }
        else if ((dbBias == "BUY" && atasBias == "SELL") || (dbBias == "SELL" && atasBias == "BUY"))
        {
            concordanceState = FusionConcordanceStates.Conflict;
            conflictState = "PRIMARY_SECONDARY_DIRECTIONAL_CONFLICT";
            notes = "Databento primary and ATAS semantic cues disagree. Conflict is observable only.";
        }

        return new FusionConcordanceMetadata
        {
            ConcordanceState = concordanceState,
            ConflictState = conflictState,
            SymbolAlignmentState = symbolAlignmentState,
            FreshnessAlignmentState = freshnessAlignmentState,
            Notes = notes
        };
    }

    private static FusedAcquisitionPacketEnvelope BuildFusedEnvelope(
        DatabentoSourceEnvelope databento,
        AtasSemanticSourceEnvelope? atas,
        DateTimeOffset nowUtc,
        FusionConcordanceMetadata concordance)
    {
        var fusionPacketId = $"fusion_{nowUtc.ToUnixTimeMilliseconds()}";
        var traceId = $"HY3_FUSION_{nowUtc.ToUnixTimeSeconds()}_{Guid.NewGuid():N}"[..48];

        var created = nowUtc;
        var eventTime = ParseTimeOrFallback(databento.EventTime, nowUtc);
        if (eventTime > created)
            eventTime = created;
        var databentoFresh = ParseTimeOrFallback(databento.FreshUntil, nowUtc.AddSeconds(180));
        var atasFresh = atas is null ? databentoFresh : ParseTimeOrFallback(atas.FreshUntil, databentoFresh);
        var freshUntil = databentoFresh < atasFresh ? databentoFresh : atasFresh;
        if (freshUntil <= created)
            freshUntil = created.AddSeconds(60);

        var acquisition = new AcquisitionInputPayload
        {
            AcquisitionSchemaVersion = "ATAS_ACQUISITION_INPUT_V1",
            AcquisitionEventId = fusionPacketId,
            SourcePlatform = "HYBRID_FUSION",
            SourceMode = "LIVE",
            SourceSymbol = databento.SourceSymbol,
            ExecutionSymbol = databento.ExecutionSymbol,
            EventTime = eventTime.ToString("O"),
            CreatedTime = created.ToString("O"),
            FreshUntil = freshUntil.ToString("O"),
            SessionContext = string.IsNullOrWhiteSpace(databento.MarketState.SessionContext)
                ? "LONDON"
                : databento.MarketState.SessionContext.Trim(),
            QualityState = ComposeQuality(databento.DataQualityState, atas?.DataQualityState),
            ObservationConfidence = ComposeConfidence(databento.PacketConfidence, atas?.PacketConfidence),
            SignalStabilityWindowSec = ComposeStabilityWindow(created, freshUntil),
            MarketStateClass = ComposeMarketStateClass(databento.MarketState),
            OverlayWeightHint = atas is null ? 0.15 : 0.22,
            MicrostructureObservation = BuildMicrostructure(databento, atas),
            LevelBehaviorCandidates = BuildLevelCandidates(databento, atas, freshUntil)
        };

        return new FusedAcquisitionPacketEnvelope
        {
            FusionPacketId = fusionPacketId,
            TraceId = traceId,
            PrimarySource = FusionPrimarySources.Databento,
            AtasEnrichmentPresent = atas is not null,
            SourceHealthSummary = ComposeHealth(databento.SourceHealth, atas?.SourceHealth),
            Concordance = concordance,
            AcquisitionPayload = acquisition
        };
    }

    private static AcquisitionMicrostructureObservation BuildMicrostructure(
        DatabentoSourceEnvelope databento,
        AtasSemanticSourceEnvelope? atas)
    {
        if (atas is not null)
        {
            return new AcquisitionMicrostructureObservation
            {
                LiquiditySweepState = NormalizeText(atas.MicrostructureInterpretation.LiquiditySweepState, "NO_RECENT_SWEEP"),
                AbsorptionState = NormalizeText(atas.MicrostructureInterpretation.AbsorptionState, "NEUTRAL_ABSORPTION"),
                DeltaBiasState = NormalizeText(atas.MicrostructureInterpretation.DeltaBiasState, "NEUTRAL"),
                ImbalanceState = NormalizeText(atas.MicrostructureInterpretation.ImbalanceState, "BALANCED_IMBALANCE"),
                LiquidityStabilityState = NormalizeText(databento.MarketState.LiquidityState, "STABLE"),
                ContinuationExhaustionHint = NormalizeText(atas.MicrostructureInterpretation.ContinuationExhaustionHint, "NONE")
            };
        }

        var mappedBias = NormalizeDirection(databento.MarketState.BookPressureState) switch
        {
            "BUY" => "POSITIVE",
            "SELL" => "NEGATIVE",
            _ => "NEUTRAL"
        };

        return new AcquisitionMicrostructureObservation
        {
            LiquiditySweepState = "NO_RECENT_SWEEP",
            AbsorptionState = "NEUTRAL_ABSORPTION",
            DeltaBiasState = mappedBias,
            ImbalanceState = NormalizeText(databento.MarketState.BookPressureState, "BALANCED_IMBALANCE"),
            LiquidityStabilityState = NormalizeText(databento.MarketState.LiquidityState, "STABLE"),
            ContinuationExhaustionHint = "NONE"
        };
    }

    private static List<AcquisitionLevelBehaviorCandidate> BuildLevelCandidates(
        DatabentoSourceEnvelope databento,
        AtasSemanticSourceEnvelope? atas,
        DateTimeOffset fallbackFreshUntil)
    {
        if (atas is not null && atas.LevelBehaviorEvidence.Count > 0)
        {
            return atas.LevelBehaviorEvidence
                .Take(3)
                .Select(candidate => new AcquisitionLevelBehaviorCandidate
                {
                    LevelPrice = candidate.LevelPrice,
                    LevelSideCandidate = NormalizeText(candidate.LevelSideCandidate, "REFERENCE"),
                    LevelClass = NormalizeText(candidate.LevelClass, "INTRADAY"),
                    LevelOrigin = NormalizeText(candidate.LevelOrigin, "ATAS_SEMANTIC_BRANCH"),
                    SessionContext = NormalizeText(candidate.SessionContext, "LONDON"),
                    AbsorptionStrength = candidate.AbsorptionStrength,
                    SweepDetected = candidate.SweepDetected,
                    ReclaimConfirmed = candidate.ReclaimConfirmed,
                    ImbalanceRatio = candidate.ImbalanceRatio,
                    DeltaDivergenceState = NormalizeText(candidate.DeltaDivergenceState, "NONE"),
                    ExhaustionHint = NormalizeText(candidate.ExhaustionHint, "NONE"),
                    TouchCountLocal = candidate.TouchCountLocal,
                    ReactionStrength = candidate.ReactionStrength,
                    StabilityScore = candidate.StabilityScore,
                    FreshUntil = NormalizeTime(candidate.FreshUntil, fallbackFreshUntil),
                    InvalidationDistanceTicks = candidate.InvalidationDistanceTicks,
                    CandidateRole = NormalizeText(candidate.CandidateRole, "BEHAVIOR_EVIDENCE"),
                    MarketBehaviorTag = NormalizeText(candidate.MarketBehaviorTag, "NEUTRAL")
                })
                .ToList();
        }

        var referencePrice = databento.BookTradeState.LastTradePrice > 0.0
            ? databento.BookTradeState.LastTradePrice
            : databento.MarketState.MidPrice;

        return new List<AcquisitionLevelBehaviorCandidate>
        {
            new()
            {
                LevelPrice = referencePrice,
                LevelSideCandidate = "REFERENCE",
                LevelClass = "PRIMARY_MARKET_STATE_REFERENCE",
                LevelOrigin = "DATABENTO_PRIMARY_BRANCH",
                SessionContext = NormalizeText(databento.MarketState.SessionContext, "LONDON"),
                AbsorptionStrength = 0.0,
                SweepDetected = false,
                ReclaimConfirmed = false,
                ImbalanceRatio = 1.0,
                DeltaDivergenceState = "NONE",
                ExhaustionHint = "NONE",
                TouchCountLocal = 0,
                ReactionStrength = 0.0,
                StabilityScore = 0.5,
                FreshUntil = NormalizeTime(databento.FreshUntil, fallbackFreshUntil),
                InvalidationDistanceTicks = Math.Max(1.0, databento.MarketState.SpreadTicks),
                CandidateRole = "PRIMARY_REFERENCE_ONLY",
                MarketBehaviorTag = "DATABENTO_ONLY_BASELINE"
            }
        };
    }

    private static void WriteRejectedStatus(
        FusionRuntimeConfig fusionConfig,
        string fusionStatusPath,
        string fusionState,
        string rejectionReason,
        FusionExecutionResult result,
        JsonSerializerOptions options,
        string tempSuffix,
        string notes = "Fusion rejected. No acquisition packet admitted.")
    {
        var status = new FusionRuntimeStatus
        {
            FusionState = fusionState,
            LastAcceptanceState = "REJECTED",
            LastRejectionReason = rejectionReason,
            FusionPacketId = result.FusionPacketId,
            TraceId = result.TraceId,
            PrimarySource = FusionPrimarySources.Databento,
            DatabentoPresent = result.DatabentoPresent,
            AtasPresent = result.AtasPresent,
            AtasEnrichmentPresent = false,
            ConcordanceState = FusionConcordanceStates.NotAvailable,
            ConflictState = "NONE",
            SymbolAlignmentState = "NOT_EVALUATED",
            FreshnessAlignmentState = "NOT_EVALUATED",
            SourceSymbol = result.SourceSymbol,
            ExecutionSymbol = result.ExecutionSymbol,
            AcquisitionOutputPath = result.AcquisitionOutputPath,
            StatusTimestamp = DateTimeOffset.UtcNow.ToString("O"),
            SemanticAdapterMandatory = fusionConfig.SemanticAdapterMandatory,
            DirectMt5WriteAllowed = fusionConfig.DirectMt5WriteAllowed,
            ShadowOnly = true,
            Notes = notes
        };

        FusionRuntimeWriter.WriteStatus(fusionStatusPath, status, options, tempSuffix);
    }

    private static DateTimeOffset ParseTimeOrFallback(string value, DateTimeOffset fallback)
    {
        return DateTimeOffset.TryParse(value, out var parsed) ? parsed : fallback;
    }

    private static string NormalizeTime(string value, DateTimeOffset fallback)
    {
        return DateTimeOffset.TryParse(value, out var parsed) ? parsed.ToString("O") : fallback.ToString("O");
    }

    private static string ComposeQuality(string databentoQuality, string? atasQuality)
    {
        var db = NormalizeText(databentoQuality, "MEDIUM").ToUpperInvariant();
        var at = NormalizeText(atasQuality, db).ToUpperInvariant();
        if (db == "LOW" || at == "LOW") return "LOW";
        if (db == "HIGH" && at == "HIGH") return "HIGH";
        return "MEDIUM";
    }

    private static double ComposeConfidence(double databentoConfidence, double? atasConfidence)
    {
        var db = Clamp01(databentoConfidence);
        if (atasConfidence is null)
            return db;
        var at = Clamp01(atasConfidence.Value);
        return Math.Round((db + at) / 2.0, 4);
    }

    private static int ComposeStabilityWindow(DateTimeOffset created, DateTimeOffset freshUntil)
    {
        var seconds = (int)Math.Round((freshUntil - created).TotalSeconds);
        if (seconds < 30) return 30;
        if (seconds > 600) return 600;
        return seconds;
    }

    private static string ComposeMarketStateClass(DatabentoMarketState state)
    {
        var volatility = NormalizeText(state.VolatilityState, "NORMAL").ToUpperInvariant();
        var intensity = NormalizeText(state.TradeIntensityState, "NEUTRAL").ToUpperInvariant();
        if (volatility.Contains("HIGH") || intensity.Contains("ELEVATED"))
            return "EXPANSION_RISK";
        if (volatility.Contains("LOW") && intensity.Contains("LOW"))
            return "COMPRESSION";
        return "BALANCED";
    }

    private static string ComposeHealth(string databentoHealth, string? atasHealth)
    {
        var db = NormalizeText(databentoHealth, "UNKNOWN").ToUpperInvariant();
        var at = NormalizeText(atasHealth, "UNKNOWN").ToUpperInvariant();
        if (db == "HEALTHY" && (at == "HEALTHY" || at == "UNKNOWN")) return "HEALTHY";
        if (db == "DEGRADED" || at == "DEGRADED") return "DEGRADED";
        return "UNKNOWN";
    }

    private static string NormalizeDirection(string raw)
    {
        var text = NormalizeText(raw, "NEUTRAL").ToUpperInvariant();
        if (text.Contains("BUY") || text.Contains("POSITIVE")) return "BUY";
        if (text.Contains("SELL") || text.Contains("NEGATIVE")) return "SELL";
        return "NEUTRAL";
    }

    private static string NormalizeText(string? value, string fallback)
    {
        return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
    }

    private static double Clamp01(double value)
    {
        if (value < 0.0) return 0.0;
        if (value > 1.0) return 1.0;
        return value;
    }
}
