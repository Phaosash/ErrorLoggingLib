namespace ErrorLoggingLibrary.Models;

public sealed class LogEntry {
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset Timestamp { get; init; }
    public string Level { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? Source { get; init; }
    public ExceptionDetails? Exception { get; init; }
}