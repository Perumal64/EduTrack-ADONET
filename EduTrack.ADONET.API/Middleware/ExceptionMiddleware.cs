
using EduTrack.ADONET.API.Exceptions;
using Microsoft.Data.SqlClient;

namespace EduTrack.ADONET.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ExceptionMiddleware>
            _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }

                await HandleExceptionAsync(
                    context, ex);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            int statusCode;

            string message;

            switch (exception)
            {
                case BusinessValidationException
                    validationException:

                    statusCode =
                        StatusCodes.Status400BadRequest;

                    message =
                        validationException.Message;

                    _logger.LogWarning(
                        exception,
                        "Business validation failed.");

                    break;

                case SqlException:

                    statusCode =
                        StatusCodes
                            .Status500InternalServerError;

                    message =
                        "A database operation failed.";

                    _logger.LogError(
                        exception,
                        "SQL Server operation failed.");

                    break;

                default:

                    statusCode =
                        StatusCodes
                            .Status500InternalServerError;

                    message =
                        "An unexpected error occurred.";

                    _logger.LogError(
                        exception,
                        "Unhandled application exception.");

                    break;
            }

            context.Response.Clear();

            context.Response.StatusCode =
                statusCode;

            await context.Response.WriteAsJsonAsync(
                new
                {
                    statusCode = statusCode,

                    message = message,

                    traceId = context.TraceIdentifier
                });
        }
    }
}
