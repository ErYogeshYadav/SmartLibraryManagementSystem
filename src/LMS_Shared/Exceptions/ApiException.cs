namespace LMS_Shared.Exceptions;

/// <summary>
/// Custom API exception
/// </summary>
public class ApiException : Exception
{
    public int StatusCode { get; set; }
    public string? ErrorCode { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }

    public ApiException(string message, int statusCode = 400, string? errorCode = null, Dictionary<string, string[]>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        Errors = errors;
    }
}

/// <summary>
/// Entity not found exception
/// </summary>
public class EntityNotFoundException : ApiException
{
    public EntityNotFoundException(string entityName, object key)
        : base($"{entityName} with id {key} not found", 404, "ENTITY_NOT_FOUND")
    {
    }
}

/// <summary>
/// Validation failed exception
/// </summary>
public class ValidationFailedException : ApiException
{
    public ValidationFailedException(string message, Dictionary<string, string[]> errors)
        : base(message, 400, "VALIDATION_FAILED", errors)
    {
    }
}

/// <summary>
/// Unauthorized access exception
/// </summary>
public class UnauthorizedAccessException : ApiException
{
    public UnauthorizedAccessException(string message = "Unauthorized access")
        : base(message, 401, "UNAUTHORIZED")
    {
    }
}

/// <summary>
/// Forbidden access exception
/// </summary>
public class ForbiddenAccessException : ApiException
{
    public ForbiddenAccessException(string message = "Forbidden access")
        : base(message, 403, "FORBIDDEN")
    {
    }
}
