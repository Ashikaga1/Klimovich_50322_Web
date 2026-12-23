using Serilog;

namespace Klimovich.Middleware
{
    public class FileLogger
    {
        private readonly RequestDelegate _next;

        public FileLogger(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            await _next(httpContext);
            var code = httpContext.Response.StatusCode;
            var hundred = code / 100;
            if (hundred != 2)
            {
                Log.Information($"---> request {httpContext.Request.Path} returns {code}");
            }
        }
    }

    public static class FileLoggerExtensions
    {
        public static IApplicationBuilder UseFileLogger(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<FileLogger>();
        }
    }
}