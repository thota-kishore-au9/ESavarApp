namespace ESavarApp.API.Logging
{
    public class FileLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly string _filePath;

        public FileLogger(string categoryName)
        {
           _categoryName = categoryName;
           _filePath = $"Logs/log-{DateTime.Now:yyyy-MM-dd}.txt";
        }

        public IDisposable BeginScope<TState>(TState state)
          => NullScope.Instance;
        //public IDisposable BeginScope<TState>(TState state) 
        //{
        //    return null;
        //}

        public bool IsEnabled(LogLevel logLevel)
            => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel,EventId eventId,TState state,
                                Exception exception,
                                Func<TState, Exception, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            var logMessage =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]" +
                $"[{logLevel}]" +
                $"[{_categoryName}]" +
                $"{formatter(state, exception)}";

            if (exception != null)
                logMessage += $" | Exception: {exception.Message}";

            Directory.CreateDirectory("Logs");
            File.AppendAllText(_filePath, logMessage + Environment.NewLine);
        }

        private class NullScope : IDisposable
        {
            public static NullScope Instance { get; } = new();

            public void Dispose() { }
        }
    }
}
