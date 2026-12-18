namespace Shop.Application.Common;

// A broken business rule, with a stable code the host turns into ProblemDetails.
public class BusinessException(string code) : Exception(code)
{
    public string Code { get; } = code;
}
