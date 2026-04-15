namespace AtasRealExporter.Validation;

internal sealed class ExporterValidationResult
{
    public bool Accepted { get; init; }
    public string RejectionReason { get; init; } = "NONE";

    public static ExporterValidationResult Ok() => new() { Accepted = true };

    public static ExporterValidationResult Reject(string reason) =>
        new()
        {
            Accepted = false,
            RejectionReason = string.IsNullOrWhiteSpace(reason) ? "UNKNOWN_REJECTION" : reason.Trim()
        };
}
