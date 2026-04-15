using AtasSemanticAdapter.Models;
using AtasSemanticAdapter.Validation;

namespace AtasSemanticAdapter.Mapping;

public static class PacketMapper
{
    public static Mt5ShadowPacket ToMt5ShadowPacket(
        ProducerEvidencePacket producer,
        ValidationResult validation,
        AdapterConfig config)
    {
        var normalizedExecution = string.IsNullOrWhiteSpace(validation.NormalizedExecutionSymbol)
            ? producer.ExecutionSymbol.Trim().ToUpperInvariant()
            : validation.NormalizedExecutionSymbol;

        var normalizedSourceOriginal = string.IsNullOrWhiteSpace(validation.NormalizedSourceSymbol)
            ? producer.SourceSymbol.Trim().ToUpperInvariant()
            : validation.NormalizedSourceSymbol;

        var crossInstrument = !string.Equals(
            normalizedSourceOriginal,
            normalizedExecution,
            StringComparison.OrdinalIgnoreCase);

        var sourceReferencePrice = ToPositiveNullable(producer.SourceReferencePrice);
        var executionReferencePrice = ToPositiveNullable(producer.ExecutionReferencePrice);

        double? crossInstrumentBasis = ToFiniteNullable(producer.CrossInstrumentBasisValue);
        if (!crossInstrumentBasis.HasValue &&
            sourceReferencePrice.HasValue &&
            executionReferencePrice.HasValue)
        {
            crossInstrumentBasis = executionReferencePrice.Value - sourceReferencePrice.Value;
        }

        var translationApplied = false;
        var suppressPriceAnchors = false;
        var priceSpaceRelation = crossInstrument ? "CROSS_INSTRUMENT" : "SAME_INSTRUMENT";

        if (crossInstrument)
        {
            if (crossInstrumentBasis.HasValue)
            {
                translationApplied = true;
                if (!executionReferencePrice.HasValue && sourceReferencePrice.HasValue)
                    executionReferencePrice = sourceReferencePrice.Value + crossInstrumentBasis.Value;
            }
            else
            {
                suppressPriceAnchors = true;
            }
        }
        else
        {
            if (!sourceReferencePrice.HasValue)
                sourceReferencePrice = FirstPositiveLevelPrice(producer.LevelCandidates);

            if (!executionReferencePrice.HasValue)
                executionReferencePrice = sourceReferencePrice;

            if (!crossInstrumentBasis.HasValue &&
                sourceReferencePrice.HasValue &&
                executionReferencePrice.HasValue)
            {
                crossInstrumentBasis = executionReferencePrice.Value - sourceReferencePrice.Value;
            }
        }

        var packet = new Mt5ShadowPacket
        {
            PacketId = producer.PacketId.Trim(),
            SourcePlatform = producer.SourcePlatform.Trim(),
            SourceMode = producer.SourceMode.Trim().ToUpperInvariant(),
            SourceSymbol = normalizedExecution,
            SourceSymbolOriginal = normalizedSourceOriginal,
            ExecutionSymbol = normalizedExecution,
            SourceReferencePrice = sourceReferencePrice,
            ExecutionReferencePrice = executionReferencePrice,
            CrossInstrumentTranslationApplied = translationApplied,
            CrossInstrumentBasisValue = crossInstrumentBasis,
            PriceAnchorFieldsSuppressed = suppressPriceAnchors,
            PriceSpaceRelation = priceSpaceRelation,
            EventTime = producer.EventTime.Trim(),
            CreatedTime = producer.CreatedTime.Trim(),
            FreshUntil = producer.FreshUntil.Trim(),
            SessionContext = producer.SessionContext.Trim(),
            DataQualityState = producer.DataQualityState.Trim().ToUpperInvariant(),
            PacketConfidence = producer.PacketConfidence,
            SignalStabilityWindowSec = producer.SignalStabilityWindowSec,
            ReplayFlag = producer.ReplayFlag,
            MarketStateClass = producer.MarketStateClass.Trim(),
            IngestionStatus = string.IsNullOrWhiteSpace(producer.IngestionStatus) ? "READY" : producer.IngestionStatus.Trim(),
            ConsumptionMode = config.EnforceShadowOnly ? "SHADOW_ONLY" : "SHADOW_ONLY",
            OverlayEnabled = producer.OverlayEnabled,
            LiquiditySweepState = producer.Microstructure.LiquiditySweepState.Trim(),
            AbsorptionState = producer.Microstructure.AbsorptionState.Trim(),
            DeltaBiasState = producer.Microstructure.DeltaBiasState.Trim(),
            ImbalanceState = producer.Microstructure.ImbalanceState.Trim(),
            LiquidityStabilityState = producer.Microstructure.LiquidityStabilityState.Trim(),
            ContinuationExhaustionHint = producer.Microstructure.ContinuationExhaustionHint.Trim()
        };

        foreach (var candidate in producer.LevelCandidates.Take(validation.BoundedLevelCandidateCount))
        {
            var sourceLevelRaw = candidate.SourceLevelPriceRaw ?? candidate.LevelPrice;
            var translatedLevel = candidate.ExecutionLevelPriceTranslated ?? candidate.LevelPrice;

            if (crossInstrument)
            {
                if (translationApplied && crossInstrumentBasis.HasValue)
                {
                    translatedLevel = sourceLevelRaw + crossInstrumentBasis.Value;
                }
                else if (suppressPriceAnchors)
                {
                    continue;
                }
            }
            else
            {
                translatedLevel = sourceLevelRaw;
            }

            packet.LevelCandidates.Add(new Mt5LevelEvidenceCandidate
            {
                LevelPrice = translatedLevel,
                SourceLevelPriceRaw = sourceLevelRaw,
                ExecutionLevelPriceTranslated = translatedLevel,
                LevelSideCandidate = candidate.LevelSideCandidate.Trim(),
                LevelClass = candidate.LevelClass.Trim(),
                LevelOrigin = candidate.LevelOrigin.Trim(),
                SessionContext = candidate.SessionContext.Trim(),
                AbsorptionStrength = candidate.AbsorptionStrength,
                SweepDetected = candidate.SweepDetected,
                ReclaimConfirmed = candidate.ReclaimConfirmed,
                ImbalanceRatio = candidate.ImbalanceRatio,
                DeltaDivergenceState = candidate.DeltaDivergenceState.Trim(),
                ExhaustionHint = candidate.ExhaustionHint.Trim(),
                TouchCountLocal = candidate.TouchCountLocal,
                ReactionStrength = candidate.ReactionStrength,
                StabilityScore = candidate.StabilityScore,
                FreshUntil = candidate.FreshUntil.Trim(),
                InvalidationDistanceTicks = candidate.InvalidationDistanceTicks,
                CandidateRole = candidate.CandidateRole.Trim(),
                MarketBehaviorTag = candidate.MarketBehaviorTag.Trim()
            });
        }

        return packet;
    }

    private static double? ToPositiveNullable(double? value)
    {
        if (!value.HasValue || double.IsNaN(value.Value) || double.IsInfinity(value.Value))
            return null;
        return value.Value > 0.0 ? value.Value : null;
    }

    private static double? ToFiniteNullable(double? value)
    {
        if (!value.HasValue || double.IsNaN(value.Value) || double.IsInfinity(value.Value))
            return null;
        return value.Value;
    }

    private static double? FirstPositiveLevelPrice(List<ProducerLevelEvidenceCandidate> candidates)
    {
        foreach (var candidate in candidates)
        {
            if (candidate.LevelPrice > 0.0)
                return candidate.LevelPrice;
        }

        return null;
    }
}
