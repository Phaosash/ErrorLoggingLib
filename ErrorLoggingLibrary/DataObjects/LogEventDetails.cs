using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace ErrorLoggingLibrary.DataObjects;

public struct LogEventDetails {
    LogLevel LogLevel { get; set; }
    DateTime Timestamp { get; set; }
    StackTrace Source { get; set; }
    string Details { get; set; }
}