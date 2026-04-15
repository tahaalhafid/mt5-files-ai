using System.Text.Json;
using AtasRealExporter.IO;
using AtasRealExporter.Models;
using AtasRealExporter.Validation;

namespace AtasRealExporter.Sources.Databento;

internal static class DatabentoSourceBranchWriter
{
    public static ExporterValidationResult WriteValidatedEnvelope(
        DatabentoSourceEnvelope envelope,
        JsonDocument rawDocument,
        string runtimeDirectory,
        JsonSerializerOptions options,
        string tempSuffix)
    {
        var validation = DatabentoSourceValidator.Validate(envelope, rawDocument);
        if (!validation.Accepted)
        {
            WriteStatus(
                runtimeDirectory,
                BuildStatus(
                    envelope,
                    "REJECTED",
                    validation.RejectionReason,
                    "Databento source envelope rejected."),
                options,
                tempSuffix);
            return validation;
        }

        Directory.CreateDirectory(runtimeDirectory);
        var envelopePath = Path.Combine(runtimeDirectory, "databento_source_packet.json");
        AtomicJsonWriter.WriteAtomic(envelopePath, envelope, options, tempSuffix);

        WriteStatus(
            runtimeDirectory,
            BuildStatus(
                envelope,
                "ACCEPTED",
                "NONE",
                "Databento source envelope accepted in HY-1 bounded branch."),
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
        var status = new DatabentoSourceRuntimeStatus
        {
            BranchState = "REJECTED",
            SourceRuntimeMode = DatabentoSourceModes.FileOrPlaceholder,
            PrimaryBranch = true,
            AuthPresent = false,
            SymbolMapReady = false,
            SourceHealth = "DEGRADED",
            LastSourcePacketId = sourcePacketId ?? string.Empty,
            LastAcceptanceState = "REJECTED",
            LastRejectionReason = string.IsNullOrWhiteSpace(rejectionReason) ? "UNKNOWN_REJECTION" : rejectionReason,
            LastRunTimestamp = DateTimeOffset.UtcNow.ToString("O"),
            TraceId = traceId ?? string.Empty,
            ShadowOnly = true,
            SemanticAdapterMandatory = true,
            DirectMt5WriteAllowed = false,
            Notes = "Databento source status only update. No producer/shadow output path used."
        };

        WriteStatus(runtimeDirectory, status, options, tempSuffix);
    }

    private static DatabentoSourceRuntimeStatus BuildStatus(
        DatabentoSourceEnvelope envelope,
        string acceptanceState,
        string rejectionReason,
        string notes)
    {
        return new DatabentoSourceRuntimeStatus
        {
            BranchState = acceptanceState == "ACCEPTED" ? "READY" : "REJECTED",
            SourceRuntimeMode = string.IsNullOrWhiteSpace(envelope.SourceMode)
                ? DatabentoSourceModes.FileOrPlaceholder
                : envelope.SourceMode.Trim(),
            PrimaryBranch = true,
            AuthPresent = false,
            SymbolMapReady = true,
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
        DatabentoSourceRuntimeStatus status,
        JsonSerializerOptions options,
        string tempSuffix)
    {
        Directory.CreateDirectory(runtimeDirectory);
        var statusPath = Path.Combine(runtimeDirectory, "databento_source_status.json");
        AtomicJsonWriter.WriteAtomic(statusPath, status, options, tempSuffix);
    }
}
