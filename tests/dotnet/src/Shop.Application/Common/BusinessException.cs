namespace Shop.Application.Common;

public class BusinessException(string code) : Exception(code)
{
    public string Code { get; } = code;
}
