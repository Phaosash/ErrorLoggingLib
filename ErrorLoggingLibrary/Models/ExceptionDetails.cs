namespace ErrorLoggingLibrary.Models;

public sealed class ExceptionDetails {
    public string Type { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? StackTrace { get; init; }
}