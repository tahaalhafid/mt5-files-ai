using AtasRealExporter.Models;

namespace AtasRealExporter.Mapping;

internal static class AcquisitionInputMapper
{
    public static ObservationInputPayload ToObservationInput(
        AcquisitionInputPayload acquisition,
        DateTimeOffset nowUtc)
    {
        var normalizedAcquisitionEventId = FirstNonEmpty(
            acquisition.AcquisitionEventId,
            acquisition.PacketId,
            acquisition.SourcePacketId,
            $"atas_acq_obs_{nowUtc.ToUnixTimeSeconds()}_{Guid.NewGuid():N}"[..44]);
        var sourcePacketId = FirstNonEmpty(
            acquisition.SourcePacketId,
            acquisition.PacketId,
            normalizedAcquisitionEventId);
        var sourceTraceId = FirstNonEmpty(
            acquisition.SourceTraceId,
            acquisition.TraceId,
            string.Empty);

        var observation = new ObservationInputPayload
        {
            ObservationSchemaVersion = "ATAS_OBSERVATION_BINDING_INPUT_V1",
            ObservationSetId = normalizedAcquisitionEventId,
            SourcePacketId = sourcePacketId,
            AcquisitionEventId = normalizedAcquisitionEventId,
            SourceTraceId = sourceTraceId,
            SourceStage = string.IsNullOrWhiteSpace(acquisition.SourceStage)
                ? "ACQUISITION_INPUT"
                : acquisition.SourceStage.Trim(),
            LineageContinuityState = string.IsNullOrWhiteSpace(acquisition.LineageContinuityState)
                ? "PROMOTED_FROM_ACQUISITION"
                : acquisition.LineageContinuityState.Trim(),
            SourcePlatform = string.IsNullOrWhiteSpace(acquisition.SourcePlatform) ? "ATAS" : acquisition.SourcePlatform.Trim(),
            SourceMode = "LIVE",
            SourceSymbol = acquisition.SourceSymbol.Trim().ToUpperInvariant(),
            ExecutionSymbol = acquisition.ExecutionSymbol.Trim().ToUpperInvariant(),
            SourceSymbolOriginal = string.IsNullOrWhiteSpace(acquisition.SourceSymbolOriginal)
                ? acquisition.SourceSymbol.Trim().ToUpperInvariant()
                : acquisition.SourceSymbolOriginal.Trim().ToUpperInvariant(),
            EventTime = acquisition.EventTime.Trim(),
            CreatedTime = acquisition.CreatedTime.Trim(),
            FreshUntil = acquisition.FreshUntil.Trim(),
            SessionContext = string.IsNullOrWhiteSpace(acquisition.SessionContext) ? "LONDON" : acquisition.SessionContext.Trim(),
            QualityState = string.IsNullOrWhiteSpace(acquisition.QualityState) ? "MEDIUM" : acquisition.QualityState.Trim().ToUpperInvariant(),
            ObservationConfidence = Math.Max(0.0, Math.Min(1.0, acquisition.ObservationConfidence)),
            SignalStabilityWindowSec = Math.Max(30, acquisition.SignalStabilityWindowSec),
            MarketStateClass = string.IsNullOrWhiteSpace(acquisition.MarketStateClass) ? "BALANCED" : acquisition.MarketStateClass.Trim().ToUpperInvariant(),
            OverlayWeightHint = Math.Min(0.25, Math.Max(0.0, acquisition.OverlayWeightHint)),
            SourceReferencePrice = acquisition.SourceReferencePrice,
            ExecutionReferencePrice = acquisition.ExecutionReferencePrice,
            CrossInstrumentBasisValue = acquisition.CrossInstrumentBasisValue,
            PriceSpaceRelation = string.IsNullOrWhiteSpace(acquisition.PriceSpaceRelation)
                ? string.Empty
                : acquisition.PriceSpaceRelation.Trim().ToUpperInvariant(),
            CrossInstrumentTranslationApplied = acquisition.CrossInstrumentTranslationApplied,
            PriceAnchorFieldsSuppressed = acquisition.PriceAnchorFieldsSuppressed,
            BasisCaptureState = string.IsNullOrWhiteSpace(acquisition.BasisCaptureState)
                ? "NOT_EVALUATED"
                : acquisition.BasisCaptureState.Trim().ToUpperInvariant(),
            MicrostructureObservation = new ObservationMicrostructureObservation
            {
                LiquiditySweepState = acquisition.MicrostructureObservation.LiquiditySweepState.Trim(),
                AbsorptionState = acquisition.MicrostructureObservation.AbsorptionState.Trim(),
                DeltaBiasState = acquisition.MicrostructureObservation.DeltaBiasState.Trim(),
                ImbalanceState = acquisition.MicrostructureObservation.ImbalanceState.Trim(),
                LiquidityStabilityState = acquisition.MicrostructureObservation.LiquidityStabilityState.Trim(),
                ContinuationExhaustionHint = acquisition.MicrostructureObservation.ContinuationExhaustionHint.Trim()
            }
        };

        foreach (var candidate in acquisition.LevelBehaviorCandidates.Take(3))
        {
            observation.LevelBehaviorCandidates.Add(new ObservationLevelBehaviorCandidate
            {
                LevelPrice = candidate.LevelPrice,
                SourceLevelPriceRaw = candidate.SourceLevelPriceRaw ?? candidate.LevelPrice,
                ExecutionLevelPriceTranslated = candidate.ExecutionLevelPriceTranslated,
                LevelSideCandidate = candidate.LevelSideCandidate.Trim(),
                LevelClass = candidate.LevelClass.Trim(),
                LevelOrigin = candidate.LevelOrigin.Trim(),
                SessionContext = string.IsNullOrWhiteSpace(candidate.SessionContext)
                    ? observation.SessionContext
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
                    ? observation.FreshUntil
                    : candidate.FreshUntil.Trim(),
                InvalidationDistanceTicks = candidate.InvalidationDistanceTicks,
                CandidateRole = string.IsNullOrWhiteSpace(candidate.CandidateRole)
                    ? "BEHAVIOR_EVIDENCE"
                    : candidate.CandidateRole.Trim(),
                MarketBehaviorTag = candidate.MarketBehaviorTag.Trim()
            });
        }

        return observation;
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
}
