using ErrorLoggingLibrary.Models;
using System.Text.Json;

namespace ErrorLoggingLibrary.Tests;

public class JsonOutputTests: TestBase {
    private static readonly JsonSerializerOptions JsonOptions = new(){ PropertyNameCaseInsensitive = true };
    
    [Fact]
    public void LogInformation_CreatesValidJson (){
        const string message = "Testing JSON output";

        Logger.LogInformation(message);

        string line = GetLogLines().Single();

        LogEntry? entry = JsonSerializer.Deserialize<LogEntry>(line, JsonOptions);

        Assert.NotNull(entry);

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal("Information", entry.Level);
        Assert.Equal(message, entry.Message);
        Assert.NotNull(entry.Source);
        Assert.Equal(TimeSpan.Zero, entry.Timestamp.Offset);
        Assert.Null(entry.Exception);
    }

    [Fact]
    public void LogError_SerialisesExceptionDetails (){
        var exception = new InvalidOperationException("Something went wrong");

        Logger.LogError(exception, "Operation failed");

        string line = GetLogLines().Single();

        LogEntry? entry = JsonSerializer.Deserialize<LogEntry>(line, JsonOptions);

        Assert.NotNull(entry);
        Assert.NotNull(entry.Exception);

        Assert.Equal("System.InvalidOperationException", entry.Exception.Type);

        Assert.Equal("Something went wrong", entry.Exception.Message);
    }

    [Fact]
    public void LogInformation_GeneratesUniqueIds (){
        Logger.LogInformation("First message");
        Logger.LogInformation("Second message");

        LogEntry[] entries = GetLogLines().Select(line => JsonSerializer.Deserialize<LogEntry>(line, JsonOptions)).OfType<LogEntry>().ToArray();

        Assert.Equal(2, entries.Length);

        Assert.NotEqual(entries[0].Id, entries[1].Id);
    }

    [Fact]
    public void MultipleLogEntries_EachLineIsValidJson (){
        Logger.LogInformation("First message");
        Logger.LogWarning("Second message");
        Logger.LogInformation("Third message");

        string[] lines = GetLogLines();

        Assert.Equal(3, lines.Length);

        foreach (string line in lines){
            using JsonDocument document = JsonDocument.Parse(line);

            Assert.Equal(JsonValueKind.Object, document.RootElement.ValueKind);
        }
    }
}