using System;

namespace MiniFTP_Server
{
    public sealed record LogEntry(DateTime Time, string ClientIP, string Action, string Details);

    public static class ServerLog
    {
        // Event raised on background thread; subscribers must marshal to UI thread as needed.
        public static event Action<LogEntry>? LogReceived;

        public static void Log(string clientIP, string action, string details = "")
        {
            try
            {
                var entry = new LogEntry(DateTime.UtcNow, clientIP ?? "Unknown", action ?? string.Empty, details ?? string.Empty);
                LogReceived?.Invoke(entry);
            }
            catch
            {
            }
        }
    }
}
