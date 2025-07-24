using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.Exceptions
{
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
