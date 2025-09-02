using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Common.Exceptions
{
    public class DomainException : Exception
    {
        public string Code { get; }
        public object Details { get; }

        public DomainException(string message, string code = null, object details = null)
            : base(message)
        {
            Code = code;
            Details = details;
        }
    }

    public class NotFoundException : DomainException
    {
        public NotFoundException(string entity, object key)
            : base($"{entity} with id '{key}' was not found.", "NOT_FOUND")
        {
        }
    }

    public class ValidationException : DomainException
    {
        public ValidationException(string message, object errors = null)
            : base(message, "VALIDATION_ERROR", errors)
        {
        }
    }

    public class UnauthorizedException : DomainException
    {
        public UnauthorizedException(string message = "Unauthorized access")
            : base(message, "UNAUTHORIZED")
        {
        }
    }

    public class ForbiddenException : DomainException
    {
        public ForbiddenException(string message = "Access forbidden")
            : base(message, "FORBIDDEN")
        {
        }
    }
}
