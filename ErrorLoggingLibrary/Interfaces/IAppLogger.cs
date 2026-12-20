using System.Runtime.CompilerServices;

namespace ErrorLoggingLibrary.Interfaces;

public interface IAppLogger {
    void LogInformation (string message, [CallerMemberName] string sourceName= "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0);
    void LogWarning(string message, [CallerMemberName] string sourceName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0);
    void LogError(Exception exception, string message, [CallerMemberName] string sourceName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0);
}