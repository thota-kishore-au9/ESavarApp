namespace ESavarApp.API.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _logFilePath;

        public RequestLoggingMiddleware(RequestDelegate next,IConfiguration config)
        {
           _next = next;
            _logFilePath = config["Logging:RequestLogFile"] ?? "Logs/RequestsLog.text";

            var folder = Path.GetDirectoryName(_logFilePath);

            if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;
            var requestTime = DateTime.Now;

            await _next(context);

            var responseStatus = context.Response.StatusCode;

            string logText =
                $"[{requestTime}] {request.Method} {request.Path} => {responseStatus}{Environment.NewLine}";

            await File.AppendAllTextAsync(_logFilePath, logText);
        }
    }
}
