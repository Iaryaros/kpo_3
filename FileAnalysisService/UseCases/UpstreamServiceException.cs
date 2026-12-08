namespace FileAnalysisService.UseCases;

public sealed class UpstreamServiceException : Exception
{
    public int StatusCode { get; }
    public string Detail { get; }

    public UpstreamServiceException(int statusCode, string message, string detail) : base(message)
    {
        StatusCode = statusCode;
        Detail = detail;
    }
}