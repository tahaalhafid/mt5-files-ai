using AtasRealExporter.Models;

namespace AtasRealExporter.Generation;

internal static class ProducerEvidenceFactory
{
    public static ProducerEvidencePacket BuildPacket(
        string profile,
        string sourceSymbol,
        string executionSymbol,
        int freshnessSeconds,
        DateTimeOffset nowUtc,
        ExporterConfig config)
    {
        var normalizedProfile = profile.Trim().ToLowerInvariant();
        var template = normalizedProfile == "rich"
            ? config.ProfileDefaults.Rich
            : config.ProfileDefaults.Minimal;

        var eventTime = nowUtc.AddSeconds(-20);
        var createdTime = nowUtc.AddSeconds(-5);
        var freshUntil = nowUtc.AddSeconds(freshnessSeconds);

        var packet = new ProducerEvidencePacket
        {
            SchemaVersion = "ATAS_PRODUCER_EVIDENCE_V1",
            PacketId = $"atas_real_export_{normalizedProfile}_{nowUtc.ToUnixTimeSeconds()}_{Guid.NewGuid():N}"[..52],
            SourcePlatform = string.IsNullOrWhiteSpace(config.SourcePlatform) ? "ATAS" : config.SourcePlatform.Trim(),
            SourceMode = "LIVE",
            SourceSymbol = sourceSymbol.Trim().ToUpperInvariant(),
            ExecutionSymbol = executionSymbol.Trim().ToUpperInvariant(),
            EventTime = ToIsoUtc(eventTime),
            CreatedTime = ToIsoUtc(createdTime),
            FreshUntil = ToIsoUtc(freshUntil),
            SessionContext = string.IsNullOrWhiteSpace(template.SessionContext) ? "LONDON" : template.SessionContext.Trim(),
            DataQualityState = string.IsNullOrWhiteSpace(template.DataQualityState) ? "MEDIUM" : template.DataQualityState.Trim().ToUpperInvariant(),
            PacketConfidence = Math.Max(0.0, Math.Min(1.0, template.PacketConfidence)),
            SignalStabilityWindowSec = Math.Max(60, Math.Min(240, freshnessSeconds)),
            ReplayFlag = false,
            MarketStateClass = string.IsNullOrWhiteSpace(template.MarketStateClass) ? "BALANCED" : template.MarketStateClass.Trim().ToUpperInvariant(),
            IngestionStatus = "READY",
            OverlayEnabled = true,
            OverlayWeightHint = Math.Min(0.25, Math.Max(0.0, template.OverlayWeightHint))
        };

        if (normalizedProfile == "rich")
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
                LiquiditySweepState = "NO_RECENT_SWEEP",
                AbsorptionState = "NEUTRAL_ABSORPTION",
                DeltaBiasState = "NEUTRAL",
                ImbalanceState = "BALANCED_IMBALANCE",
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
                LevelPrice = 3230.50,
                LevelSideCandidate = "SUPPORT_CANDIDATE",
                LevelClass = "SESSION_NODE",
                LevelOrigin = "ATAS_REAL_EXPORTER",
                SessionContext = sessionContext,
                AbsorptionStrength = 0.55,
                SweepDetected = false,
                ReclaimConfirmed = true,
                ImbalanceRatio = 1.10,
                DeltaDivergenceState = "NEUTRAL",
                ExhaustionHint = "LOW",
                TouchCountLocal = 1,
                ReactionStrength = 0.48,
                StabilityScore = 0.60,
                FreshUntil = freshUntil,
                InvalidationDistanceTicks = 10.0,
                CandidateRole = "BEHAVIOR_EVIDENCE",
                MarketBehaviorTag = "SESSION_RETEST"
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
                LevelOrigin = "ATAS_REAL_EXPORTER",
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
                LevelOrigin = "ATAS_REAL_EXPORTER",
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
                LevelOrigin = "ATAS_REAL_EXPORTER",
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

    private static string ToIsoUtc(DateTimeOffset value)
    {
        return value.UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
    }
}
