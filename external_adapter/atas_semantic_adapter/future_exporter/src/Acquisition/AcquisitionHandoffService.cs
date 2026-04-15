using System.Text.Json;
using AtasRealExporter.IO;
using AtasRealExporter.Models;

namespace AtasRealExporter.Acquisition;

internal static class AcquisitionHandoffService
{
    public static void WriteHandoff(
        AcquisitionInputPayload payload,
        string handoffPath,
        JsonSerializerOptions options,
        string tempSuffix)
    {
        AtomicJsonWriter.WriteAtomic(handoffPath, payload, options, tempSuffix);
    }
}
