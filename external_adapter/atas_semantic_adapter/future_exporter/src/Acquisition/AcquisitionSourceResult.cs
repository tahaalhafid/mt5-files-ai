using System.Text.Json;
using AtasRealExporter.Models;

namespace AtasRealExporter.Acquisition;

internal sealed class AcquisitionSourceResult
{
    public bool Success { get; init; }
    public string RejectionReason { get; init; } = "NONE";
    public AcquisitionInputPayload? Payload { get; init; }
    public JsonDocument? RawDocument { get; init; }
    public string SourcePath { get; init; } = string.Empty;

    public static AcquisitionSourceResult Accept(
        AcquisitionInputPayload payload,
        JsonDocument rawDocument,
        string sourcePath)
    {
        return new AcquisitionSourceResult
        {
            Success = true,
            Payload = payload,
            RawDocument = rawDocument,
            SourcePath = sourcePath
        };
    }

    public static AcquisitionSourceResult Reject(string reason)
    {
        return new AcquisitionSourceResult
        {
            Success = false,
            RejectionReason = reason
        };
    }
}
