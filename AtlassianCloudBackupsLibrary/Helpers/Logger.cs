namespace AtlassianCloudBackupsLibrary.Helpers
{
    using System;
    using System.IO;

    /// <summary>
    /// Thread-safe logging helper using a singleton pattern with double-check locking.
    /// Writes log entries to both a file and the console.
    /// </summary>
    public class Logger
    {
        private string? _logLocation;
        private string? _logFile;

        private static Logger? _logger;
        private static readonly object _instanceLock = new();
        private static readonly object _writeLock = new();

        /// <summary>
        /// Gets the current logger instance (thread-safe singleton).
        /// </summary>
        public static Logger Current
        {
            get
            {
                if (_logger == null)
                {
                    lock (_instanceLock)
                    {
                        _logger ??= new Logger();
                    }
                }
                return _logger;
            }
        }

        /// <summary>
        /// Initializes the logger with the specified path and filename.
        /// </summary>
        /// <param name="logPath">Directory path for the log file</param>
        /// <param name="logFileName">Name of the log file</param>
        public void Init(string logPath, string logFileName)
        {
            lock (_writeLock)
            {
                _logLocation = logPath;
                _logFile = logFileName;
            }
        }

        /// <summary>
        /// Writes a log entry with timestamp and topic to both file and console (thread-safe).
        /// </summary>
        /// <param name="topic">Category or topic of the log entry</param>
        /// <param name="entry">The log message</param>
        public void Log(string topic, string entry)
        {
            var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{topic}] {entry}";

            lock (_writeLock)
            {
                if (!string.IsNullOrEmpty(_logLocation) && !string.IsNullOrEmpty(_logFile))
                {
                    try
                    {
                        File.AppendAllLines(Path.Combine(_logLocation, _logFile), new[] { logEntry });
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to write to log file: {ex.Message}");
                    }
                }
                Console.WriteLine(logEntry);
            }
        }
    }
}
