using Microsoft.Extensions.Logging;


namespace ESavarApp.API.Logging
{
    public class FileLoggerProvider : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName)
            => new FileLogger(categoryName);

        public void Dispose() { }
    }
}
