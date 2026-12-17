using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Shop.Application.Common;

namespace Shop.WebAPI.ExceptionHandling;

public sealed partial class BusinessExceptionHandler(IProblemDetailsService problemDetails, ILogger<BusinessExceptionHandler> logger) : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails = problemDetails;

    private readonly ILogger<BusinessExceptionHandler> _logger = logger;

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, code) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "validation"),
            BusinessException business => (StatusCodes.Status409Conflict, business.Code),
            _ => (0, string.Empty),
        };

        if (status == 0)
        {
            return false;
        }

        LogHandled(exception, code);

        httpContext.Response.StatusCode = status;

        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = { Status = status, Type = code },
            Exception = exception,
        });
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Request failed with {Code}")]
    private partial void LogHandled(Exception exception, string code);
}
