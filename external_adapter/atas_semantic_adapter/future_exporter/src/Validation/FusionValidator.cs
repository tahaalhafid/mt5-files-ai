using AtasRealExporter.Models;

namespace AtasRealExporter.Validation;

internal static class FusionValidator
{
    public static ExporterValidationResult ValidateConfig(FusionRuntimeConfig config)
    {
        if (config is null)
            return ExporterValidationResult.Reject("FUSION_CONFIG_NULL");

        if (config.DirectMt5WriteAllowed)
            return ExporterValidationResult.Reject("FUSION_DIRECT_MT5_WRITE_FORBIDDEN");

        if (!config.SemanticAdapterMandatory)
            return ExporterValidationResult.Reject("FUSION_SEMANTIC_ADAPTER_MANDATORY");

        if (!config.DatabentoRequiredForPrimaryMarketState)
            return ExporterValidationResult.Reject("FUSION_DATABENTO_PRIMARY_REQUIREMENT_MISSING");

        if (config.AtasAutoPromoteToPrimary)
            return ExporterValidationResult.Reject("FUSION_ATAS_AUTO_PROMOTION_FORBIDDEN");

        if (config.MaxBranchTimeSkewSec < 0)
            return ExporterValidationResult.Reject("FUSION_BRANCH_TIME_SKEW_INVALID");

        if (string.IsNullOrWhiteSpace(config.DatabentoSourcePacketPath) ||
            string.IsNullOrWhiteSpace(config.AtasSemanticPacketPath) ||
            string.IsNullOrWhiteSpace(config.AcquisitionOutputPath) ||
            string.IsNullOrWhiteSpace(config.FusionStatusOutputPath))
            return ExporterValidationResult.Reject("FUSION_CONFIG_PATH_INVALID");

        if (!string.Equals(config.WritePolicy.WriteMode, "ATOMIC_REPLACE", StringComparison.OrdinalIgnoreCase))
            return ExporterValidationResult.Reject("FUSION_WRITE_MODE_INVALID");

        return ExporterValidationResult.Ok();
    }

    public static ExporterValidationResult ValidateSymbolAlignment(
        DatabentoSourceEnvelope databento,
        AtasSemanticSourceEnvelope atas)
    {
        if (!string.Equals(databento.SourceSymbol, atas.SourceSymbol, StringComparison.OrdinalIgnoreCase))
            return ExporterValidationResult.Reject("FUSION_SYMBOL_ALIGNMENT_FAILED");

        if (!string.Equals(databento.ExecutionSymbol, atas.ExecutionSymbol, StringComparison.OrdinalIgnoreCase))
            return ExporterValidationResult.Reject("FUSION_EXECUTION_SYMBOL_ALIGNMENT_FAILED");

        return ExporterValidationResult.Ok();
    }

    public static ExporterValidationResult ValidateFreshnessAlignment(
        DatabentoSourceEnvelope databento,
        AtasSemanticSourceEnvelope atas,
        int maxBranchSkewSec)
    {
        if (!DateTimeOffset.TryParse(databento.CreatedTime, out var databentoCreated) ||
            !DateTimeOffset.TryParse(atas.CreatedTime, out var atasCreated))
            return ExporterValidationResult.Reject("FUSION_FRESHNESS_ALIGNMENT_TIMESTAMP_INVALID");

        var skewSeconds = Math.Abs((databentoCreated - atasCreated).TotalSeconds);
        return skewSeconds > maxBranchSkewSec
            ? ExporterValidationResult.Reject("FUSION_FRESHNESS_ALIGNMENT_FAILED")
            : ExporterValidationResult.Ok();
    }
}

