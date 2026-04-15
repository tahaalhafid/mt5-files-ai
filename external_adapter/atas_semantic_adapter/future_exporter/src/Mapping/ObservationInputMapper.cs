using AtasRealExporter.Models;

namespace AtasRealExporter.Mapping;

internal static class ObservationInputMapper
{
    public static ProducerEvidencePacket ToProducerEvidence(
        ObservationInputPayload observation,
        DateTimeOffset nowUtc)
    {
        var packetId = string.IsNullOrWhiteSpace(observation.ObservationSetId)
            ? $"atas_obs_{nowUtc.ToUnixTimeSeconds()}_{Guid.NewGuid():N}"[..44]
            : observation.ObservationSetId.Trim();

        var packet = new ProducerEvidencePacket
        {
            SchemaVersion = "ATAS_PRODUCER_EVIDENCE_V1",
            PacketId = packetId,
            SourcePacketId = string.IsNullOrWhiteSpace(observation.SourcePacketId)
                ? packetId
                : observation.SourcePacketId.Trim(),
            AcquisitionEventId = string.IsNullOrWhiteSpace(observation.AcquisitionEventId)
                ? packetId
                : observation.AcquisitionEventId.Trim(),
            SourceTraceId = string.IsNullOrWhiteSpace(observation.SourceTraceId)
                ? string.Empty
                : observation.SourceTraceId.Trim(),
            SourceStage = string.IsNullOrWhiteSpace(observation.SourceStage)
                ? "OBSERVATION_INPUT"
                : observation.SourceStage.Trim(),
            LineageContinuityState = string.IsNullOrWhiteSpace(observation.LineageContinuityState)
                ? "PROMOTED_TO_PRODUCER"
                : observation.LineageContinuityState.Trim(),
            SourcePlatform = string.IsNullOrWhiteSpace(observation.SourcePlatform) ? "ATAS" : observation.SourcePlatform.Trim(),
            SourceMode = "LIVE",
            SourceSymbol = observation.SourceSymbol.Trim().ToUpperInvariant(),
            ExecutionSymbol = observation.ExecutionSymbol.Trim().ToUpperInvariant(),
            SourceSymbolOriginal = string.IsNullOrWhiteSpace(observation.SourceSymbolOriginal)
                ? observation.SourceSymbol.Trim().ToUpperInvariant()
                : observation.SourceSymbolOriginal.Trim().ToUpperInvariant(),
            EventTime = observation.EventTime.Trim(),
            CreatedTime = observation.CreatedTime.Trim(),
            FreshUntil = observation.FreshUntil.Trim(),
            SessionContext = string.IsNullOrWhiteSpace(observation.SessionContext) ? "LONDON" : observation.SessionContext.Trim(),
            DataQualityState = string.IsNullOrWhiteSpace(observation.QualityState) ? "MEDIUM" : observation.QualityState.Trim().ToUpperInvariant(),
            PacketConfidence = Math.Max(0.0, Math.Min(1.0, observation.ObservationConfidence)),
            SignalStabilityWindowSec = Math.Max(30, observation.SignalStabilityWindowSec),
            ReplayFlag = false,
            MarketStateClass = string.IsNullOrWhiteSpace(observation.MarketStateClass) ? "BALANCED" : observation.MarketStateClass.Trim().ToUpperInvariant(),
            IngestionStatus = "READY",
            OverlayEnabled = true,
            OverlayWeightHint = Math.Min(0.25, Math.Max(0.0, observation.OverlayWeightHint)),
            SourceReferencePrice = observation.SourceReferencePrice,
            ExecutionReferencePrice = observation.ExecutionReferencePrice,
            CrossInstrumentBasisValue = observation.CrossInstrumentBasisValue,
            PriceSpaceRelation = string.IsNullOrWhiteSpace(observation.PriceSpaceRelation)
                ? string.Empty
                : observation.PriceSpaceRelation.Trim().ToUpperInvariant(),
            CrossInstrumentTranslationApplied = observation.CrossInstrumentTranslationApplied,
            PriceAnchorFieldsSuppressed = observation.PriceAnchorFieldsSuppressed,
            BasisCaptureState = string.IsNullOrWhiteSpace(observation.BasisCaptureState)
                ? "NOT_EVALUATED"
                : observation.BasisCaptureState.Trim().ToUpperInvariant(),
            Microstructure = new ProducerMicrostructureEvidence
            {
                LiquiditySweepState = observation.MicrostructureObservation.LiquiditySweepState.Trim(),
                AbsorptionState = observation.MicrostructureObservation.AbsorptionState.Trim(),
                DeltaBiasState = observation.MicrostructureObservation.DeltaBiasState.Trim(),
                ImbalanceState = observation.MicrostructureObservation.ImbalanceState.Trim(),
                LiquidityStabilityState = observation.MicrostructureObservation.LiquidityStabilityState.Trim(),
                ContinuationExhaustionHint = observation.MicrostructureObservation.ContinuationExhaustionHint.Trim()
            }
        };

        foreach (var candidate in observation.LevelBehaviorCandidates.Take(3))
        {
            packet.LevelCandidates.Add(new ProducerLevelEvidenceCandidate
            {
                LevelPrice = candidate.LevelPrice,
                SourceLevelPriceRaw = candidate.SourceLevelPriceRaw ?? candidate.LevelPrice,
                ExecutionLevelPriceTranslated = candidate.ExecutionLevelPriceTranslated,
                LevelSideCandidate = candidate.LevelSideCandidate.Trim(),
                LevelClass = candidate.LevelClass.Trim(),
                LevelOrigin = candidate.LevelOrigin.Trim(),
                SessionContext = string.IsNullOrWhiteSpace(candidate.SessionContext)
                    ? packet.SessionContext
                    : candidate.SessionContext.Trim(),
                AbsorptionStrength = candidate.AbsorptionStrength,
                SweepDetected = candidate.SweepDetected,
                ReclaimConfirmed = candidate.ReclaimConfirmed,
                ImbalanceRatio = candidate.ImbalanceRatio,
                DeltaDivergenceState = candidate.DeltaDivergenceState.Trim(),
                ExhaustionHint = candidate.ExhaustionHint.Trim(),
                TouchCountLocal = candidate.TouchCountLocal,
                ReactionStrength = candidate.ReactionStrength,
                StabilityScore = candidate.StabilityScore,
                FreshUntil = string.IsNullOrWhiteSpace(candidate.FreshUntil)
                    ? packet.FreshUntil
                    : candidate.FreshUntil.Trim(),
                InvalidationDistanceTicks = candidate.InvalidationDistanceTicks,
                CandidateRole = string.IsNullOrWhiteSpace(candidate.CandidateRole)
                    ? "BEHAVIOR_EVIDENCE"
                    : candidate.CandidateRole.Trim(),
                MarketBehaviorTag = candidate.MarketBehaviorTag.Trim()
            });
        }

        return packet;
    }
}
