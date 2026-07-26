using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TaskManager.Core.Common;

namespace TaskManager.Api.MiddleWare
{
    public class GlobalHandlerMiddleware
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalHandlerMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public GlobalHandlerMiddleware(RequestDelegate next, ILogger<GlobalHandlerMiddleware> logger, IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.EnableBuffering();
            try
            {
                var start = DateTime.UtcNow;

                await _next(context);


            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            int statusCode;
            string message;
            List<string> errors = new();

            switch (exception)
            {

                case DbUpdateException dbEx
                    when dbEx.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true
                      || dbEx.InnerException?.Message.Contains("unique constraint", StringComparison.OrdinalIgnoreCase) == true:
                    statusCode = StatusCodes.Status409Conflict;
                    message = "A record with the same value already exists.";
                    _logger.LogWarning(dbEx, "Duplicate key violation: {Message}", dbEx.InnerException?.Message);
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    message = "An internal server error occurred.";

                    var rootCause = GetInnermostException(exception);
                    var requestBody = await ReadRequestBodyAsync(context);

                    _logger.LogError(exception,
                        "Unhandled exception on: {Method} {Path}{QueryString} | " +
                        "ExceptionType: {ExceptionType} | Message: {ExceptionMessage} | " +
                        "InnerException: {InnerException} | RootCause: {RootCauseType}: {RootCauseMessage} | " +
                        "RequestBody: {RequestBody} | " +
                        "User: {UserId} | TraceId: {TraceId}",
                        context.Request.Method,
                        context.Request.Path,
                        Sanitize(context.Request.QueryString.ToString()),
                        exception.GetType().FullName,
                        Sanitize(exception.Message),
                        Sanitize(exception.InnerException?.Message ?? "N/A"),
                        rootCause.GetType().FullName,
                        Sanitize(rootCause.Message),
                        Sanitize(requestBody),
                        context.User?.FindFirst("sub")?.Value ?? "anonymous",
                        context.TraceIdentifier);
                    break;
            }

            if (_environment.IsDevelopment() && statusCode >= StatusCodes.Status500InternalServerError)
            {
                message = exception.Message;
                errors.Add(exception.StackTrace ?? string.Empty);
            }
            else
            {
                errors.Add(message);
            }

            var response = Result.Failure(errors, statusCode);

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
        }

        private static async Task<string> ReadRequestBodyAsync(HttpContext context)
        {
            try
            {
                context.Request.Body.Position = 0;
                using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                return string.IsNullOrWhiteSpace(body) ? "N/A" : body.Length > 4096 ? body[..4096] + "...(truncated)" : body;
            }
            catch
            {
                return "N/A";
            }
        }

        private static Exception GetInnermostException(Exception exception)
        {
            while (exception.InnerException != null)
                exception = exception.InnerException;
            return exception;
        }

        private static string Sanitize(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return value
                .Replace("\r", "", StringComparison.Ordinal)
                .Replace("\n", "", StringComparison.Ordinal)
                .Replace("\t", " ", StringComparison.Ordinal);
        }
    }
}
