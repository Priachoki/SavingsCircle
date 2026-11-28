using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SavingsCircle.API.Exceptions;

namespace SavingsCircle.API.Middleware
{
    public class AppExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;
        private readonly ILogger<AppExceptionHandler> _logger;

        public AppExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<AppExceptionHandler> logger)
        {
            _problemDetailsService = problemDetailsService;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int status;
            string title;
            string? detail;

            if (exception is AppExceptions appExceptions) 
            {
                status = appExceptions.StatusCode;
                title = appExceptions.Title;
                detail = appExceptions.Message;
            }
            else
            {
                _logger.LogError(exception, "Unhandled exception");
                status = StatusCodes.Status500InternalServerError;
                title = "Something went wrong";
                detail = null;
            }

            httpContext.Response.StatusCode = status;

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = status,
                    Title = title,
                    Detail = detail
                }
            });
        }
    }
}
