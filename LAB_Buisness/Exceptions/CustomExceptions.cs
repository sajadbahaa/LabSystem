using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.Exceptions
{
    public class CustomExceptions
    {
        public class NotFoundException : Exception
        {
            public NotFoundException(string message) : base(message) { }
        }
        public class BadRequestException : Exception
        {
            public BadRequestException(string message) : base(message) { }
        }
        public class UnauthorizedException : Exception
        {
            public UnauthorizedException(string message) : base(message) { }
        }
      
        public class ConflictException : Exception
        {
            public ConflictException(string message) : base(message) { }
        }
        
        public class ForbiddenException : Exception
        {
            public ForbiddenException(string message) : base(message) { }
        }
        public class ExpectationFailedException : Exception
        {
            public ExpectationFailedException(string message) : base(message) { }
        }
        public class InternalServerErrorException : Exception
        {
            public InternalServerErrorException(string message) : base(message) { }
        }
        public class RequestTimeoutException : Exception
        {
            public RequestTimeoutException(string message) : base(message) { }
        }


    }
}
