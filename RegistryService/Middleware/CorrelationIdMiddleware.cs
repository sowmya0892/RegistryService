namespace RegistryService.Middleware
{
    /// <summary>
    /// Correlation Id Middleware
    /// </summary>
    public sealed class CorrelationIdMiddleware
    {
        /// <summary>
        /// The next
        /// </summary>
        private readonly RequestDelegate _next;

        /// <summary>
        /// The header
        /// </summary>
        private const string Header = "X-Correlation-Id";


        /// <summary>
        /// Initializes a new instance of the <see cref="CorrelationIdMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next.</param>
        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Invokes the asynchronous.
        /// </summary>
        /// <param name="context">The context.</param>
        public async Task InvokeAsync(HttpContext context)
        {
            var corr = context.Request.Headers.TryGetValue(Header, out var val) && !string.IsNullOrWhiteSpace(val) 
                            ? val.ToString() : Guid.NewGuid().ToString();

            context.Items[Header] = corr;
            context.Response.Headers[Header] = corr;

            using(Serilog.Context.LogContext.PushProperty("correlationId", corr))
            {
                await _next(context);
            }
        }

    }
}
