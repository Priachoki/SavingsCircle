using Microsoft.Identity.Client;

namespace SavingsCircle.API.Exceptions
{
    public abstract class AppExceptions : Exception
    {
        protected AppExceptions(string message) : base(message) 
        { 
        }

        public abstract int StatusCode { get; }
        public abstract string Title { get; }
    }

    //400 - the request itself is wrong
    public class BadRequestException : AppExceptions 
    {
        public BadRequestException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status400BadRequest;
        public override string Title => "Bad Request";

    }

    //401 - not logged in or wrong email or password
    public class UnauthorizedException : AppExceptions
    {
        public UnauthorizedException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status401Unauthorized;
        public override string Title => "Unauthorized";
    }

    //403 - logged in but not allowed to do this
    public class ForbiddenException : AppExceptions
    {
        public ForbiddenException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status403Forbidden;
        public override string Title => "Forbidden";
    }

    //404 - the thing asked for does not exist
    public class NotFoundException : AppExceptions
    {
        public NotFoundException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status404NotFound;
        public override string Title => "Not Found";
    }

    //409 - clashes with what already exists, e.g. trying to register with an email that is already in use
    public class ConflictException : AppExceptions
    {
        public ConflictException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status409Conflict;
        public override string Title => "Conflict";
    }

    //410 - existed once but can not be used any more, e.g. a deleted account
    public class GoneException : AppExceptions
    {
        public GoneException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status410Gone;
        public override string Title => "Gone";
    }   

}
