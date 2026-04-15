using System.Text.Json;
using AtasRealExporter.IO;
using AtasRealExporter.Models;

namespace AtasRealExporter.Acquisition;

internal sealed class FileDropAcquisitionSource : IAcquisitionSource
{
    public AcquisitionSourceResult TryAcquire(AcquisitionSourceContext context, JsonSerializerOptions options)
    {
        if (string.IsNullOrWhiteSpace(context.SourceInputPath))
            return AcquisitionSourceResult.Reject("ACQUISITION_SOURCE_PATH_MISSING");

        if (!File.Exists(context.SourceInputPath))
            return AcquisitionSourceResult.Reject("ACQUISITION_SOURCE_FILE_NOT_FOUND");

        JsonDocument rawDocument;
        try
        {
            rawDocument = JsonFileReader.ReadDocument(context.SourceInputPath);
        }
        catch
        {
            return AcquisitionSourceResult.Reject("ACQUISITION_SOURCE_MALFORMED_JSON");
        }

        try
        {
            var payload = JsonSerializer.Deserialize<AcquisitionInputPayload>(
                rawDocument.RootElement.GetRawText(),
                options);

            if (payload is null)
            {
                rawDocument.Dispose();
                return AcquisitionSourceResult.Reject("ACQUISITION_SOURCE_PARSE_FAILED");
            }

            return AcquisitionSourceResult.Accept(payload, rawDocument, context.SourceInputPath);
        }
        catch
        {
            rawDocument.Dispose();
            return AcquisitionSourceResult.Reject("ACQUISITION_SOURCE_PARSE_FAILED");
        }
    }
}
