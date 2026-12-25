using System.Net;
using System.Text.Json;

namespace EmployeeManagement.WebAPI.Middleware
{
    public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try { await next(context); }
            catch (Exception exception)
            {
                logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", context.TraceIdentifier);
                if (context.Response.HasStarted) throw;
                context.Response.Clear();
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/problem+json";
                var problem = new
                {
                    type = "https://httpstatuses.com/500",
                    title = "An unexpected error occurred.",
                    status = 500,
                    traceId = context.TraceIdentifier
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
            }
        }
    }

}
