using ErrorLoggingLibrary.Configuration;
using ErrorLoggingLibrary.Interfaces;
using ErrorLoggingLibrary.Services;

namespace ErrorLoggingLibrary.Tests;

public abstract class TestBase : IDisposable {
    protected readonly string TestDirectory;

    protected readonly IAppLogger Logger;

    protected TestBase (){
        TestDirectory = Path.Combine(Path.GetTempPath(), "ErrorLoggingTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(TestDirectory);

        Logger = CreateLogger();
    }

    protected IAppLogger CreateLogger (int retentionDays = 7){
        return new LoggingManager(new LoggerOptions { LogDirectory = TestDirectory, RetentionDays = retentionDays });
    }

    protected string GetLogFile (){
        return Directory.GetFiles(TestDirectory, "*.jsonl").Single();
    }

    protected string[] GetLogLines (){
        return File.ReadAllLines(GetLogFile());
    }
    
    public void Dispose (){
        if (Directory.Exists(TestDirectory)){
            Directory.Delete(TestDirectory, true);
        }
    }
}