namespace AppointmentApi.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
                string message;
                if(ex is KeyNotFoundException)
                {
                    context.Response.StatusCode = 404;
                    message = "Resource not found.";
                }
                else if(ex is ArgumentException)
                {
                    context.Response.StatusCode = 400;
                    message = ex.Message;
                }

                else
                {
                    context.Response.StatusCode = 500;
                    message = _env.IsDevelopment() ? ex.Message : "An error occurred while processing your request."    ;
                }
                await context.Response.WriteAsJsonAsync(new { message });
            }
        }
    }
}
