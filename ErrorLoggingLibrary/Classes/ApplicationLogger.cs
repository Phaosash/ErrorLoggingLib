using Microsoft.Extensions.Logging;

namespace ErrorLoggingLibrary.Classes;

public class ApplicationLogger {
    private const int DefaultRetentionPeriod = 7;
    private readonly FileManager _fileManager;

    public ApplicationLogger (){
        _fileManager = new FileManager(DefaultRetentionPeriod);
    }

    public void LogDetails (LogLevel logLevel, string message, Exception? exception = null){
        if (exception != null){
            _fileManager.Log(logLevel, message, exception, (state, ex) => $"{state}: {ex?.Message}\nStackTrace: {ex?.StackTrace}");
        } else {
            _fileManager.Log(logLevel, message, null, (state, ex) => $"Message: {state}");
        }
    }
}