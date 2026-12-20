using ErrorLoggingLibrary.Configuration;
using ErrorLoggingLibrary.Enums;
using ErrorLoggingLibrary.Interfaces;
using ErrorLoggingLibrary.Models;
using System.Runtime.CompilerServices;

namespace ErrorLoggingLibrary.Services;

public sealed class LoggingManager: IAppLogger {
    private readonly FileManager _fileManager;

    public LoggingManager (LoggerOptions options){
        ArgumentNullException.ThrowIfNull(options);
        
        _fileManager = new FileManager(options.LogDirectory, options.RetentionDays);
    }

    public void LogInformation (string message, [CallerMemberName] string memberName = "", [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0){
        WriteLog(LogLevel.Information, message, null, memberName, filePath, lineNumber);
    }

    public void LogWarning (string message, [CallerMemberName] string memberName = "", [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0){
        WriteLog(LogLevel.Warning, message, null, memberName, filePath, lineNumber);
    }

    public void LogError (Exception ex, string message, [CallerMemberName] string memberName = "", [CallerFilePath] string filePath = "", [CallerLineNumber] int lineNumber = 0){
        ArgumentNullException.ThrowIfNull(ex);

        WriteLog(LogLevel.Error, message, ex, memberName, filePath, lineNumber);
    }

    private void WriteLog (LogLevel level, string message, Exception? exception, string memberName, string filePath, int lineNumber){
        ArgumentNullException.ThrowIfNull(message);

        var entry = new LogEntry {
            Timestamp = DateTimeOffset.UtcNow,
            Level = level.ToString(),
            Message = message,
            Source = $"{Path.GetFileName(filePath)}.{memberName} (Line {lineNumber})",
            Exception = exception is null ? null : new ExceptionDetails {
                Type = exception.GetType().FullName ?? exception.GetType().Name,
                Message = exception.Message,
                StackTrace = exception.StackTrace
            }
        };

        _fileManager.WriteLog(entry);
    }
}