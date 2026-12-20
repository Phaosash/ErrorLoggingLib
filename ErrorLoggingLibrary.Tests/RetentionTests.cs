namespace ErrorLoggingLibrary.Tests;

public class RetentionTests: TestBase {
    [Fact]
    public void Logger_DeletesLogsOlderThanRetentionPeriod (){
        DateTime oldDate = DateTime.UtcNow.AddDays(-30);
        DateTime recentDate = DateTime.UtcNow.AddDays(-2);

        string oldFile = Path.Combine(TestDirectory, $"ApplicationLogs_{oldDate:yyyy-MM-dd}.jsonl");

        string recentFile = Path.Combine(TestDirectory, $"ApplicationLogs_{recentDate:yyyy-MM-dd}.jsonl");

        File.WriteAllText(oldFile, "{}");
        File.WriteAllText(recentFile, "{}");

        _ = CreateLogger(retentionDays: 7);

        Assert.False(File.Exists(oldFile));
        Assert.True(File.Exists(recentFile));
    }

    [Fact]
    public void Logger_NegativeRetentionDisablesCleanup (){
        string oldFile = Path.Combine(TestDirectory, $"ApplicationLogs_{DateTime.UtcNow.AddDays(-30):yyyy-MM-dd}.jsonl");

        File.WriteAllText(oldFile, "{}");

        _ = CreateLogger(retentionDays: -1);

        Assert.True(File.Exists(oldFile));
    }

    [Fact]
    public void Logger_ZeroRetentionDeletesPreviousDaysLogs (){
        string oldFile = Path.Combine(TestDirectory, $"ApplicationLogs_{DateTime.UtcNow.AddDays(-1):yyyy-MM-dd}.jsonl");

        File.WriteAllText(oldFile, "{}");

        _ = CreateLogger(retentionDays: 0);

        Assert.False(File.Exists(oldFile));
    }
}