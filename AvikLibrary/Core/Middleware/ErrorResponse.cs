using System;

namespace AvikLibrary.Core.Middleware
{
    public class ErrorResponse
    {
        public bool Success { get; set; } = false;
        public ErrorDetail Error { get; set; } = new();
    }

    public class ErrorDetail
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Timestamp { get; set; } = DateTime.UtcNow.ToString("o");
        public string? TraceId { get; set; }
    }
}
