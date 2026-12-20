using System.Text.Json;
using ErrorLoggingLibrary.Models;

namespace ErrorLoggingLibrary.Tests;

public class LoggingManagerTests: TestBase {
    private static readonly JsonSerializerOptions JsonOptions = new(){ PropertyNameCaseInsensitive = true };
    
    [Fact]
    public void LogInformation_CreatesLogFile (){
        const string message = "Application started";

        Logger.LogInformation(message);

        string[] files = Directory.GetFiles(TestDirectory, "*.jsonl");

        Assert.Single(files);

        string[] lines = GetLogLines();

        Assert.Single(lines);
        Assert.Contains(message, lines[0]);
    }

    [Fact]
    public void LogWarning_WritesWarningLevel (){
        const string message = "Configuration value missing";

        Logger.LogWarning(message);

        string line = GetLogLines().Single();

        LogEntry? entry = JsonSerializer.Deserialize<LogEntry>(line, JsonOptions);

        Assert.NotNull(entry);
        Assert.Equal("Warning", entry.Level);
        Assert.Equal(message, entry.Message);
    }

    [Fact]
    public void LogError_WritesErrorLevel (){
        var exception = new InvalidOperationException("Database unavailable");

        const string message = "Database connection failed";

        Logger.LogError(exception, message);

        string line = GetLogLines().Single();

        LogEntry? entry = JsonSerializer.Deserialize<LogEntry>(line, JsonOptions);

        Assert.NotNull(entry);
        Assert.Equal("Error", entry.Level);
        Assert.Equal(message, entry.Message);

        Assert.NotNull(entry.Exception);

        Assert.Equal("System.InvalidOperationException", entry.Exception.Type);

        Assert.Equal("Database unavailable", entry.Exception.Message);
    }

    [Fact]
    public void Logger_CreatesDirectoryAutomatically (){
        string newDirectory = Path.Combine(TestDirectory, "Nested", "Logs");

        Assert.False(Directory.Exists(newDirectory));

        var logger = new ErrorLoggingLibrary.Services.LoggingManager(new ErrorLoggingLibrary.Configuration.LoggerOptions {
            LogDirectory = newDirectory,
            RetentionDays = 7
        });

        logger.LogInformation("Testing directory creation");

        Assert.True(Directory.Exists(newDirectory));

        Assert.Single(Directory.GetFiles(newDirectory, "*.jsonl"));
    }

    [Fact]
    public void LogInformation_NullMessage_ThrowsArgumentNullException (){
        Assert.Throws<ArgumentNullException>(() => Logger.LogInformation(null!));
    }

    [Fact]
    public void LogError_NullException_ThrowsArgumentNullException (){
        Assert.Throws<ArgumentNullException>(() => Logger.LogError(null!, "Something went wrong"));
    }
}