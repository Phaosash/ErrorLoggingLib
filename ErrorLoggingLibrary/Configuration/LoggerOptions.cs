namespace ErrorLoggingLibrary.Configuration;

public sealed class LoggerOptions {
    public required string LogDirectory { get; init; }
    public int RetentionDays { get; init; } = 30;
}