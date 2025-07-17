using System.Diagnostics;

namespace LAb.Middleware
{
    public class RequestTimingMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly ILogger<RequestTimingMiddleware> _logger;

        public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            await _next(context);

            stopwatch.Stop();

            var elapsedMs = stopwatch.ElapsedMilliseconds;
            var requestPath = context.Request.Path;

            if (elapsedMs > 2000)
            {
                // ⚠️ بطء كبير
                _logger.LogWarning("⏱️ بطيء: {Path} استغرق {ElapsedMilliseconds}ms", requestPath, elapsedMs);
            }
            else
            {
                _logger.LogInformation("✅ {Path} تم خلال {ElapsedMilliseconds}ms", requestPath, elapsedMs);
            }
        }
    }
}