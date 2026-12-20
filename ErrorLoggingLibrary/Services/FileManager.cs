using ErrorLoggingLibrary.Models;
using System.Collections.Concurrent;
using System.Text.Json;

namespace ErrorLoggingLibrary.Services;

internal sealed class FileManager {
    private static readonly ConcurrentDictionary<string, object> FileLocks = new();
    private static readonly JsonSerializerOptions JsonOptions = new(){ WriteIndented = false, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly string _logDirectory;
    private readonly int _retentionDays;

    public FileManager (string logDirectory, int retentionDays){
        ArgumentException.ThrowIfNullOrWhiteSpace(logDirectory);

        _logDirectory = logDirectory;
        _retentionDays = retentionDays;

        Directory.CreateDirectory(_logDirectory);

        CleanUpOldLogs();
    }

    public void WriteLog (LogEntry logEntry){
        string fileName = $"ApplicationLogs_{logEntry.Timestamp:yyyy-MM-dd}.jsonl";
        string filePath = Path.Combine(_logDirectory, fileName);
        string json = JsonSerializer.Serialize(logEntry, JsonOptions);

        object fileLock = FileLocks.GetOrAdd(filePath, _ => new object());

        lock(fileLock){ File.AppendAllText(filePath, json + Environment.NewLine); };
    }

    private void CleanUpOldLogs (){
        if (_retentionDays < 0) return;

        DateTime cutoffDate = DateTime.UtcNow.AddDays(-_retentionDays);

        foreach (string file in Directory.GetFiles(_logDirectory, "ApplicationLogs_*.jsonl")){
            string fileName = Path.GetFileName(file);
            string datePart = Path.GetFileNameWithoutExtension(file).Replace("ApplicationLogs_", "");
            
            if (DateTime.TryParseExact(datePart, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime fileDate)){
                if (fileDate.Date < cutoffDate){
                    File.Delete(file);
                }
            }
        }
    }
}