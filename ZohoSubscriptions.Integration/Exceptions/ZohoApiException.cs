using System.Net;

namespace ZohoSubscriptions.Integration.Exceptions;

public class ZohoApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string ErrorCode { get; }

    public ZohoApiException(string message, HttpStatusCode statusCode = HttpStatusCode.InternalServerError, string errorCode = "")
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }

    public ZohoApiException(string message, Exception innerException, HttpStatusCode statusCode = HttpStatusCode.InternalServerError, string errorCode = "")
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}
