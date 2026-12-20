using System.Text.Json;

namespace ErrorLoggingLibrary.Tests;

public class ConcurrencyTests: TestBase {
    [Fact]
    public async Task MultipleLoggerInstances_WriteWithoutCorruptingLogs (){
        const int loggerCount = 5;
        const int messagesPerLogger = 20;

        var loggers = Enumerable.Range(0, loggerCount).Select(_ => CreateLogger()).ToArray();

        var tasks = loggers.Select((logger, loggerIndex) => Task.Run(() => {
            for (int i = 0; i < messagesPerLogger; i++){
                logger.LogInformation($"Logger {loggerIndex}, Message {i}");
            }
        }));

        await Task.WhenAll(tasks);

        string[] lines = GetLogLines();

        Assert.Equal(loggerCount * messagesPerLogger, lines.Length);

        foreach (string line in lines){
            using JsonDocument document = JsonDocument.Parse(line);

            Assert.Equal(JsonValueKind.Object, document.RootElement.ValueKind);
        }
    }
}