using System.Text.Json;
using AtasRealExporter.IO;
using AtasRealExporter.Models;

namespace AtasRealExporter.Fusion;

internal static class FusionRuntimeWriter
{
    public static void WriteAcquisitionPayload(
        string acquisitionOutputPath,
        AcquisitionInputPayload payload,
        JsonSerializerOptions options,
        string tempSuffix)
    {
        AtomicJsonWriter.WriteAtomic(acquisitionOutputPath, payload, options, tempSuffix);
    }

    public static void WriteStatus(
        string statusOutputPath,
        FusionRuntimeStatus status,
        JsonSerializerOptions options,
        string tempSuffix)
    {
        AtomicJsonWriter.WriteAtomic(statusOutputPath, status, options, tempSuffix);
    }
}

