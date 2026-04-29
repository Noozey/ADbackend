namespace Backend.Application.Exceptions;

public class NotFoundException(string message) : Exception(message);
public class BadRequestException(string message) : Exception(message);
public class UnauthorizedException(string message) : Exception(message);
public class ForbiddenException(string message) : Exception(message);

public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(string field, string message) : base(message)
    {
        Errors = new Dictionary<string, string[]> { { field, new[] { message } } };
    }

    public ValidationException(IDictionary<string, string[]> errors) : base("Validation failed")
    {
        Errors = errors;
    }
}