namespace MsReportsWebsocket.Shared.Domain.Exceptions;

public class HttpException(int statusCode, object? body = null) : Exception
{
    public int StatusCode { get; } = statusCode;
    public object? Body { get; } = body;
}
