using System.Text.Json;
using AtasRealExporter.IO;
using AtasRealExporter.Models;
using AtasRealExporter.Validation;

namespace AtasRealExporter.Sources.Atas;

internal static class AtasSemanticSourceBranchWriter
{
    public static ExporterValidationResult WriteValidatedEnvelope(
        AtasSemanticSourceEnvelope envelope,
        JsonDocument rawDocument,
        string runtimeDirectory,
        JsonSerializerOptions options,
        string tempSuffix)
    {
        var validation = AtasSemanticSourceValidator.Validate(envelope, rawDocument);
        if (!validation.Accepted)
        {
            WriteStatus(
                runtimeDirectory,
                BuildStatus(
                    envelope,
                    "REJECTED",
                    validation.RejectionReason,
                    "ATAS semantic source envelope rejected."),
                options,
                tempSuffix);
            return validation;
        }

        Directory.CreateDirectory(runtimeDirectory);
        var envelopePath = Path.Combine(runtimeDirectory, "atas_semantic_packet.json");
        AtomicJsonWriter.WriteAtomic(envelopePath, envelope, options, tempSuffix);

        WriteStatus(
            runtimeDirectory,
            BuildStatus(
                envelope,
                "ACCEPTED",
                "NONE",
                "ATAS semantic source envelope accepted in HY-2 bounded branch."),
            options,
            tempSuffix);

        return validation;
    }

    public static void WriteRejectedStatusOnly(
        string runtimeDirectory,
        string rejectionReason,
        string sourcePacketId,
        string traceId,
        JsonSerializerOptions options,
        string tempSuffix)
    {
        var status = new AtasSemanticSourceRuntimeStatus
        {
            BranchState = "REJECTED",
            SourceRuntimeMode = AtasSemanticSourceModes.FileOrPlaceholder,
            SecondaryBranch = true,
            RuntimePrerequisitesPresent = false,
            DeploymentPathKnown = false,
            AutoPromoteToPrimary = false,
            SourceHealth = "DEGRADED",
            LastSourcePacketId = sourcePacketId ?? string.Empty,
            LastAcceptanceState = "REJECTED",
            LastRejectionReason = string.IsNullOrWhiteSpace(rejectionReason) ? "UNKNOWN_REJECTION" : rejectionReason,
            LastRunTimestamp = DateTimeOffset.UtcNow.ToString("O"),
            TraceId = traceId ?? string.Empty,
            ShadowOnly = true,
            SemanticAdapterMandatory = true,
            DirectMt5WriteAllowed = false,
            Notes = "ATAS semantic source status-only update. No producer/shadow output path used."
        };

        WriteStatus(runtimeDirectory, status, options, tempSuffix);
    }

    private static AtasSemanticSourceRuntimeStatus BuildStatus(
        AtasSemanticSourceEnvelope envelope,
        string acceptanceState,
        string rejectionReason,
        string notes)
    {
        return new AtasSemanticSourceRuntimeStatus
        {
            BranchState = acceptanceState == "ACCEPTED" ? "READY" : "REJECTED",
            SourceRuntimeMode = string.IsNullOrWhiteSpace(envelope.SourceMode)
                ? AtasSemanticSourceModes.FileOrPlaceholder
                : envelope.SourceMode.Trim(),
            SecondaryBranch = true,
            RuntimePrerequisitesPresent = false,
            DeploymentPathKnown = false,
            AutoPromoteToPrimary = false,
            SourceHealth = string.IsNullOrWhiteSpace(envelope.SourceHealth) ? "UNKNOWN" : envelope.SourceHealth.Trim(),
            LastSourcePacketId = envelope.SourcePacketId ?? string.Empty,
            LastAcceptanceState = acceptanceState,
            LastRejectionReason = rejectionReason,
            LastRunTimestamp = DateTimeOffset.UtcNow.ToString("O"),
            TraceId = envelope.TraceId ?? string.Empty,
            ShadowOnly = true,
            SemanticAdapterMandatory = true,
            DirectMt5WriteAllowed = false,
            Notes = notes
        };
    }

    private static void WriteStatus(
        string runtimeDirectory,
        AtasSemanticSourceRuntimeStatus status,
        JsonSerializerOptions options,
        string tempSuffix)
    {
        Directory.CreateDirectory(runtimeDirectory);
        var statusPath = Path.Combine(runtimeDirectory, "atas_source_status.json");
        AtomicJsonWriter.WriteAtomic(statusPath, status, options, tempSuffix);
    }
}

