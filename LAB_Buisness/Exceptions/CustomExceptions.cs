using Microsoft.AspNetCore.Http;

namespace LAB_Buisness.Exceptions
{
    public sealed class ApiEnvelope<T>
    {
        public bool Success { get; init; }
        public int StatusCode { get; init; }
        public string? Message { get; init; }
        public T? Data { get; init; }
        public string? Error { get; init; }
        public Dictionary<string, string[]>? Errors { get; init; }
        public string? Path { get; init; }
       
        public static ApiEnvelope<T> Ok(T? data, string? message = null, int statusCode = StatusCodes.Status200OK, HttpContext? ctx = null)
            => new()
            {
                Success = true,
                StatusCode = statusCode,
                Message = message ?? "تمت العملية بنجاح.",
                Data = data,
                Path = ctx?.Request.Path,
            };

        public static ApiEnvelope<T> Fail(string message, int statusCode, string? error = null, Dictionary<string, string[]>? errors = null, HttpContext? ctx = null)
            => new()
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Error = error,
                Errors = errors,
                Path = ctx?.Request.Path,
            };
    }

    public static class CustomExceptions
    {
        public class NotFoundException : Exception
        {
            public NotFoundException(string message) : base(message) { }

            public NotFoundException() : base()
            {
            }

            public NotFoundException(string? message, Exception? innerException) : base(message, innerException)
            {
            }
        }
        public class BadRequestException : Exception
        {
            public BadRequestException(string message) : base(message) { }

            public BadRequestException() : base()
            {
            }

            public BadRequestException(string? message, Exception? innerException) : base(message, innerException)
            {
            }
        }
        public class UnauthorizedException : Exception
        {
            public UnauthorizedException(string message) : base(message) { }

            public UnauthorizedException() : base()
            {
            }

            public UnauthorizedException(string? message, Exception? innerException) : base(message, innerException)
            {
            }
        }
        public class ConflictException : Exception
        {
            public ConflictException(string message) : base(message) { }

            public ConflictException() : base()
            {
            }

            public ConflictException(string? message, Exception? innerException) : base(message, innerException)
            {
            }
        }
        public class ForbiddenException : Exception
        {
            public ForbiddenException(string message) : base(message) { }

            public ForbiddenException() : base()
            {
            }

            public ForbiddenException(string? message, Exception? innerException) : base(message, innerException)
            {
            }
        }
        public class ExpectationFailedException : Exception
        {
            public ExpectationFailedException(string message) : base(message) { }

            public ExpectationFailedException() : base()
            {
            }

            public ExpectationFailedException(string? message, Exception? innerException) : base(message, innerException)
            {
            }
        }
        public class InternalServerErrorException : Exception
        {
            public InternalServerErrorException(string message) : base(message) { }

            public InternalServerErrorException() : base()
            {
            }

            public InternalServerErrorException(string? message, Exception? innerException) : base(message, innerException)
            {
            }
        }
        public class RequestTimeoutException : Exception
        {
            public RequestTimeoutException(string message) : base(message) { }

            public RequestTimeoutException() : base()
            {
            }

            public RequestTimeoutException(string? message, Exception? innerException) : base(message, innerException)
            {
            }
        }
    }
}
