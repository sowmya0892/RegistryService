using FluentValidation;
using System.Net;
using System.Text.Json;

namespace RegistryService.Middleware
{
    /// <summary>
    /// Exception Middleware
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next.</param>
        /// <param name="logger">The logger.</param>
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Invokes the asynchronous.
        /// </summary>
        /// <param name="context">The context.</param>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, _logger);
            }
        }

        /// <summary>
        /// Handles the exception asynchronous.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="ex">The ex.</param>
        /// <param name="logger">The logger.</param>
        private static async Task HandleExceptionAsync(HttpContext context, Exception ex, ILogger logger)
        {
            var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();

            // Default 500
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var title = "An unexpected error occurred";

            // Map specific exceptions
            if (ex is KeyNotFoundException)
            {
                statusCode = (int)HttpStatusCode.NotFound;
                title = "Resource not found";
            }
            else if (ex is ArgumentException || ex is ValidationException)
            {
                statusCode = (int)HttpStatusCode.BadRequest;
                title = ex.Message;
            }

            // Log with correlation id
            logger.LogError(ex, "Error {Title} [CorrelationId: {CorrelationId}]", title, correlationId);

            // ProblemDetails response
            var problem = new
            {
                type = "https://httpstatuses.com/" + statusCode,
                title,
                status = statusCode,
                detail = ex.Message,
                correlationId
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
