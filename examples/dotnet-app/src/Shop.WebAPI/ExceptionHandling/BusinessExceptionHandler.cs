using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Common;

namespace Shop.WebAPI.ExceptionHandling;

// The one place exceptions become ProblemDetails, and the one place they are logged: since .NET 10 the
// middleware no longer logs what a handler handled. The client gets a stable code, never the message.
public sealed partial class BusinessExceptionHandler(IProblemDetailsService problemDetails, ILogger<BusinessExceptionHandler> logger) : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails = problemDetails;

    private readonly ILogger<BusinessExceptionHandler> _logger = logger;

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            ValidationException validation => new HttpValidationProblemDetails(ToErrors(validation))
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "validation",
            },
            BusinessException business => new ProblemDetails { Status = ToStatus(business.Code), Type = business.Code },
            _ => null,
        };

        if (problem is null)
        {
            return false;
        }

        LogHandled(exception, problem.Type);

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;

        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    private static Dictionary<string, string[]> ToErrors(ValidationException source)
    {
        return source.Errors
            .GroupBy(error => error.PropertyName, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray(), StringComparer.Ordinal);
    }

    private static int ToStatus(string code)
    {
        return code switch
        {
            "payments.provider-unavailable" => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status409Conflict,
        };
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Request failed with {Code}")]
    private partial void LogHandled(Exception exception, string? code);
}
